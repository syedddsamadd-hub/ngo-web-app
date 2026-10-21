using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using E_project.Data;
using E_project.Models;
using E_project.Options;
using E_project.Services.Contact;
using E_project.Services.Email;
using E_project.Services.RateLimiting;
using Microsoft.Extensions.Options;

namespace E_project.Services;

/// <summary>
/// The query pipeline (ARCHITECTURE Sections 24.5 and 24.6; PRD Sections 12.3 and 12.4).
/// <para>
/// The order of the checks is deliberate: the honeypot is read first (so a bot neither spends the
/// visitor's limits nor fills the table), then the values are trimmed and validated, and only a valid
/// submission is counted against the per-IP and per-email limits. A typo therefore never uses up one of
/// the five hourly attempts, and a submission that reaches a limit sends nothing and stores nothing.
/// </para>
/// <para>
/// The message body is never logged, and the acknowledgment email failure never blocks the submission
/// (ARCHITECTURE Sections 24.5 and 30).
/// </para>
/// </summary>
public sealed class ContactQueryService : IContactQueryService
{
    /// <summary>Name length (ARCHITECTURE Section 24.5).</summary>
    private const int MaxNameLength = 100;

    /// <summary>Email length (ARCHITECTURE Section 24.5).</summary>
    private const int MaxEmailLength = 254;

    /// <summary>Subject length, matching the stored column.</summary>
    private const int MaxSubjectLength = 150;

    /// <summary>Message bounds (ARCHITECTURE Section 24.5).</summary>
    private const int MinMessageLength = 10;

    private const int MaxMessageLength = 2000;

    /// <summary>Phone length, matching the stored column (DESIGN 6.3).</summary>
    private const int MaxPhoneLength = 20;

    private const int MinPhoneDigits = 7;

    private const int MaxPhoneDigits = 15;

    /// <summary>An optional leading <c>+</c>, then digits, spaces, and dashes, starting and ending with a digit.</summary>
    private static readonly Regex PhonePattern = new(
        @"^\+?[0-9](?:[0-9 \-]*[0-9])?$",
        RegexOptions.CultureInvariant);

    private static readonly EmailAddressAttribute EmailValidator = new();

    private readonly AppDbContext _context;
    private readonly IRateLimitService _rateLimitService;
    private readonly IEmailService _emailService;
    private readonly SupportOptions _supportOptions;
    private readonly ILogger<ContactQueryService> _logger;

    public ContactQueryService(
        AppDbContext context,
        IRateLimitService rateLimitService,
        IEmailService emailService,
        IOptions<SupportOptions> supportOptions,
        ILogger<ContactQueryService> logger)
    {
        _context = context;
        _rateLimitService = rateLimitService;
        _emailService = emailService;
        _supportOptions = supportOptions.Value;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<ContactQueryOutcome> SubmitAsync(
        ContactQuerySubmission submission,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(submission);

        var formKey = ContactFormKeys.Normalize(submission.FormKey);
        var values = new ContactQueryValues(
            Trim(submission.Name),
            Trim(submission.Email),
            Trim(submission.Phone),
            Trim(submission.Subject),
            Trim(submission.Message));

        // A filled honeypot is treated as spam: the page shows the normal confirmation so the sender
        // learns nothing, but nothing is stored, counted, or emailed (DESIGN 6.3).
        if (!string.IsNullOrWhiteSpace(submission.Honeypot))
        {
            _logger.LogInformation(
                "A query submission was discarded because the honeypot field was filled.");

            return ContactQueryOutcome.Accepted(values);
        }

        var errors = Validate(values, formKey);
        if (errors.Count > 0)
        {
            return ContactQueryOutcome.Invalid(values, errors);
        }

        // Per IP and per email together (PRD 12.3; ARCHITECTURE Section 29). A refused attempt does not
        // spend either counter, so a blocked visitor is not pushed further out.
        var limit = _rateLimitService.TryConsume(new[]
        {
            new RateLimitRequest(RateLimitPolicy.QueryPerIpAddress, submission.IpAddress),
            new RateLimitRequest(RateLimitPolicy.QueryPerEmailAddress, values.Email)
        });

        if (!limit.Allowed)
        {
            // The policy name only; never the address, the message, or the IP (ARCHITECTURE Section 30).
            _logger.LogInformation(
                "A query submission was not stored because the {Policy} limit was reached.",
                limit.PolicyName);

            return ContactQueryOutcome.Blocked(values);
        }

        var query = new ContactQuery
        {
            UserId = string.IsNullOrWhiteSpace(submission.UserId) ? null : submission.UserId,
            Name = values.Name,
            Email = values.Email,
            Phone = values.Phone.Length == 0 ? null : values.Phone,
            Subject = values.Subject,
            Message = values.Message,
            Status = ContactQueryStatus.New,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        _context.ContactQueries.Add(query);
        await _context.SaveChangesAsync(cancellationToken);

        await SendAcknowledgementAsync(values, cancellationToken);

        return ContactQueryOutcome.Accepted(values);
    }

    /// <summary>
    /// The server-side rules of ARCHITECTURE Sections 24.5 and 24.6 and DESIGN 6.3. The wording of the
    /// messages is a placeholder (TASKS Section 4); the rules themselves are approved.
    /// </summary>
    private static Dictionary<string, string> Validate(ContactQueryValues values, string formKey)
    {
        var errors = new Dictionary<string, string>();

        if (values.Name.Length == 0)
        {
            errors["name"] = "Enter your name.";
        }
        else if (values.Name.Length > MaxNameLength)
        {
            errors["name"] = $"Your name must be {MaxNameLength} characters or fewer.";
        }

        if (values.Email.Length == 0)
        {
            errors["email"] = "Enter your email address.";
        }
        else if (values.Email.Length > MaxEmailLength || !EmailValidator.IsValid(values.Email))
        {
            errors["email"] = "Enter a valid email address.";
        }

        // The phone is optional and only the Contact Us message form sends one (DESIGN 6.3).
        if (values.Phone.Length > 0 && !IsValidPhone(values.Phone))
        {
            errors["phone"] = $"Enter a phone number with {MinPhoneDigits} to {MaxPhoneDigits} digits.";
        }

        if (values.Subject.Length == 0)
        {
            errors["subject"] = "Enter a subject.";
        }
        else if (values.Subject.Length > MaxSubjectLength)
        {
            errors["subject"] = $"The subject must be {MaxSubjectLength} characters or fewer.";
        }
        else if (string.Equals(formKey, ContactFormKeys.Contact, StringComparison.Ordinal)
            && !ContactSubjectOptions.IsApproved(values.Subject))
        {
            // The message form is a fixed list, so a value outside it is rejected rather than stored.
            errors["subject"] = "Choose a subject from the list.";
        }

        if (values.Message.Length == 0)
        {
            errors["message"] = "Enter your message.";
        }
        else if (values.Message.Length < MinMessageLength)
        {
            errors["message"] = $"Enter at least {MinMessageLength} characters.";
        }
        else if (values.Message.Length > MaxMessageLength)
        {
            errors["message"] = $"Your message must be {MaxMessageLength} characters or fewer.";
        }

        return errors;
    }

    /// <summary>
    /// 7 to 15 digits with an optional leading <c>+</c>, spaces, and dashes, at most 20 characters
    /// (DESIGN 6.3).
    /// </summary>
    private static bool IsValidPhone(string phone)
    {
        if (phone.Length > MaxPhoneLength || !PhonePattern.IsMatch(phone))
        {
            return false;
        }

        var digits = phone.Count(char.IsAsciiDigit);

        return digits >= MinPhoneDigits && digits <= MaxPhoneDigits;
    }

    /// <summary>
    /// Sends the acknowledgment email (PRD 12.3). The wording is not approved copy, so it is kept to the
    /// reply promise and the subject the visitor sent (TASKS Section 4). A delivery failure is logged and
    /// never blocks the stored query.
    /// </summary>
    private async Task SendAcknowledgementAsync(ContactQueryValues values, CancellationToken cancellationToken)
    {
        var hours = _supportOptions.ReplyTargetHours;
        var reply = hours == 1 ? "within 1 hour" : $"within {hours} hours";

        var message = new EmailMessage
        {
            ToEmail = values.Email,
            ToName = values.Name,
            Subject = "We received your query",
            Heading = "We received your query",
            Paragraphs = new[]
            {
                $"Thank you for contacting Give-AID. We have received your query and our team will reply {reply}.",
                $"Your subject: {values.Subject}"
            }
        };

        if (!await _emailService.SendAsync(message, cancellationToken))
        {
            // No address, subject, or message in the log (ARCHITECTURE Section 30).
            _logger.LogWarning("The query acknowledgment email was not sent.");
        }
    }

    private static string Trim(string? value) =>
        value is null ? string.Empty : value.Trim();
}
