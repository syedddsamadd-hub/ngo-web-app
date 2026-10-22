using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using E_project.Data;
using E_project.Helpers;
using E_project.Models;
using E_project.Options;
using E_project.Services.Contact;
using E_project.Services.Email;
using E_project.Services.RateLimiting;
using Microsoft.EntityFrameworkCore;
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
/// <para>
/// The same service owns the signed-in user's side of the conversation (DESIGN 7.6): the paged list of
/// their own queries and one query with its reply. Both reads are scoped by the owner's id, so a guest
/// query or another user's query is never returned (RULES Section 9.2).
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

    /// <summary>The approved My Queries page size (ARCHITECTURE Section 29).</summary>
    private const int MyQueriesPageSize = 10;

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

        await SendAcknowledgementAsync(values, query.CreatedAtUtc, cancellationToken);

        return ContactQueryOutcome.Accepted(values);
    }

    /// <inheritdoc />
    public async Task<MyQueryListing> GetMyQueriesAsync(
        string userId,
        int page,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        // The owner id is the only identity this read may use (RULES Section 9.2), so a guest query
        // (UserId NULL) and another user's query never match.
        var queries = _context.ContactQueries
            .AsNoTracking()
            .Where(query => query.UserId == userId);

        var totalCount = await queries.CountAsync(cancellationToken);
        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)MyQueriesPageSize);
        var currentPage = totalPages == 0 ? 1 : Math.Clamp(page, 1, totalPages);

        var items = await queries
            .OrderByDescending(query => query.CreatedAtUtc)
            .ThenByDescending(query => query.Id)
            .Skip((currentPage - 1) * MyQueriesPageSize)
            .Take(MyQueriesPageSize)
            .Select(query => new MyQueryListItem(
                query.Id,
                query.Subject,
                query.Status,
                query.CreatedAtUtc,
                // Answered is read from the reply itself: a query can be Closed without one.
                query.ReplyText != null && query.ReplyText != string.Empty))
            .ToListAsync(cancellationToken);

        return new MyQueryListing(
            new PagedResult<MyQueryListItem>(items, currentPage, MyQueriesPageSize, totalCount));
    }

    /// <inheritdoc />
    public async Task<MyQueryThread?> GetMyQueryAsync(
        int queryId,
        string userId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        return await _context.ContactQueries
            .AsNoTracking()
            .Where(query => query.Id == queryId && query.UserId == userId)
            .Select(query => new MyQueryThread(
                query.Id,
                query.Subject,
                query.Status,
                query.Name,
                query.Message,
                query.CreatedAtUtc,
                query.ReplyText,
                query.RepliedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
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
            errors["name"] = "Please enter your name.";
        }
        else if (values.Name.Length > MaxNameLength)
        {
            errors["name"] = $"Please keep your name to {MaxNameLength} characters or fewer.";
        }

        // The approved email message covers an empty value too (DESIGN 6.2).
        if (values.Email.Length == 0
            || values.Email.Length > MaxEmailLength
            || !EmailValidator.IsValid(values.Email))
        {
            errors["email"] = "Please enter a valid email address.";
        }

        // The phone is optional and only the Contact Us message form sends one (DESIGN 6.3).
        if (values.Phone.Length > 0 && !IsValidPhone(values.Phone))
        {
            errors["phone"] = $"Please enter a phone number with {MinPhoneDigits} to {MaxPhoneDigits} digits.";
        }

        if (values.Subject.Length == 0)
        {
            errors["subject"] = "Please enter a subject.";
        }
        else if (values.Subject.Length > MaxSubjectLength)
        {
            errors["subject"] = $"Please keep the subject to {MaxSubjectLength} characters or fewer.";
        }
        else if (string.Equals(formKey, ContactFormKeys.Contact, StringComparison.Ordinal)
            && !ContactSubjectOptions.IsApproved(values.Subject))
        {
            // The message form is a fixed list, so a value outside it is rejected rather than stored.
            errors["subject"] = "Please choose a subject from the list.";
        }

        // The approved message covers both an empty value and one that is too short (DESIGN 6.2).
        if (values.Message.Length < MinMessageLength)
        {
            errors["message"] = $"Please enter a message of at least {MinMessageLength} characters.";
        }
        else if (values.Message.Length > MaxMessageLength)
        {
            errors["message"] = $"Please keep your message to {MaxMessageLength} characters or fewer.";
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
    /// Sends the acknowledgment email (PRD 12.3) with the owner-approved wording (22 Oct 2026): the
    /// visitor's name, the subject they chose, and when they submitted it in Pakistan time, so the email
    /// confirms the query without repeating its message body. A delivery failure is logged and never
    /// blocks the stored query.
    /// </summary>
    private async Task SendAcknowledgementAsync(
        ContactQueryValues values,
        DateTimeOffset submittedAtUtc,
        CancellationToken cancellationToken)
    {
        var submittedOn = PakistanTime.FormatDateTime(submittedAtUtc);

        var message = new EmailMessage
        {
            ToEmail = values.Email,
            ToName = values.Name,
            Subject = "We received your query",
            Heading = "We received your query",
            Paragraphs = new[]
            {
                $"Hello {values.Name},",
                "Thank you for contacting Give-AID. We've received your query, and our team will review it.",
                "Query details:\n"
                    + $"Subject: {values.Subject}\n"
                    + $"Submitted on: {submittedOn}",
                "We'll respond to the email address you provided. There's no need to submit the same query again.",
                "Thank you for your patience.",
                "Kind regards,\nThe Give-AID Team"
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
