using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using E_project.Data;
using E_project.Helpers;
using E_project.Models;
using E_project.Options;
using E_project.Services.Email;
using E_project.Services.Newsletter;
using E_project.Services.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace E_project.Services;

/// <summary>
/// The newsletter pipeline (PRD 12.5; DESIGN 2.5; ARCHITECTURE Sections 24.6 and 28.4).
/// <para>
/// The order of the checks is deliberate: the honeypot is read first (so a bot neither spends the
/// visitor's limit nor fills the table), then the per-IP attempt limit, then the address is trimmed and
/// validated, and only a valid address is stored. PRD Section 12.5 names the limit as "5 attempts per
/// hour per IP address", so a typo spends one attempt here, unlike the query form.
/// </para>
/// <para>
/// The address is never logged, and an email failure never undoes the subscription
/// (ARCHITECTURE Sections 24.5 and 30).
/// </para>
/// </summary>
public sealed class NewsletterService : INewsletterService
{
    /// <summary>Email length, matching the stored column (ARCHITECTURE Section 28.4).</summary>
    private const int MaxEmailLength = 254;

    /// <summary>Token length, matching the unique index (ARCHITECTURE Section 28.5).</summary>
    private const int TokenLength = 64;

    /// <summary>The approved inline messages (DESIGN 2.5).</summary>
    private const string InvalidEmailMessage = "Enter a valid email address.";

    private const string LimitReachedMessage = "Too many attempts. Please try again later.";

    private static readonly EmailAddressAttribute EmailValidator = new();

    private readonly AppDbContext _context;
    private readonly IRateLimitService _rateLimitService;
    private readonly IEmailService _emailService;
    private readonly AppOptions _appOptions;
    private readonly ILogger<NewsletterService> _logger;

    public NewsletterService(
        AppDbContext context,
        IRateLimitService rateLimitService,
        IEmailService emailService,
        IOptions<AppOptions> appOptions,
        ILogger<NewsletterService> logger)
    {
        _context = context;
        _rateLimitService = rateLimitService;
        _emailService = emailService;
        _appOptions = appOptions.Value;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<NewsletterOutcome> SubscribeAsync(
        NewsletterSubmission submission,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(submission);

        var email = NormalizeEmail(submission.Email);

        // A filled honeypot is treated as spam: the band shows the normal confirmation so the sender
        // learns nothing, but nothing is stored, counted, or emailed (DESIGN 2.5).
        if (!string.IsNullOrWhiteSpace(submission.Honeypot))
        {
            _logger.LogInformation(
                "A newsletter signup was discarded because the honeypot field was filled.");

            return NewsletterOutcome.Accepted(email);
        }

        // At most 5 attempts per hour per IP address (PRD 12.5; ARCHITECTURE Section 29). A refused
        // attempt does not spend the counter, so a blocked visitor is not pushed further out.
        var limit = _rateLimitService.TryConsume(
            RateLimitPolicy.NewsletterPerIpAddress,
            submission.IpAddress);

        if (!limit.Allowed)
        {
            // The policy name only; never the address or the IP (ARCHITECTURE Section 30).
            _logger.LogInformation(
                "A newsletter signup was not stored because the {Policy} limit was reached.",
                limit.PolicyName);

            return NewsletterOutcome.Rejected(email, LimitReachedMessage);
        }

        if (!IsValidEmail(email))
        {
            return NewsletterOutcome.Rejected(email, InvalidEmailMessage);
        }

        var subscriber = await _context.NewsletterSubscribers
            .FirstOrDefaultAsync(s => s.Email == email, cancellationToken);

        if (subscriber is null)
        {
            subscriber = new NewsletterSubscriber
            {
                Email = email,
                IsActive = true,
                SubscribedAtUtc = DateTimeOffset.UtcNow,
                UnsubscribeToken = NewToken()
            };

            _context.NewsletterSubscribers.Add(subscriber);

            if (!await TrySaveAsync(cancellationToken))
            {
                // A concurrent request stored the same address first; report the same success as any
                // other duplicate, and let that request own the welcome email.
                return NewsletterOutcome.Accepted(email);
            }
        }
        else if (subscriber.IsActive)
        {
            // Already subscribed: the same success message is shown and no second email is sent, so the
            // form cannot be used to repeat mail to an address (DESIGN 2.5).
            return NewsletterOutcome.Accepted(email);
        }
        else
        {
            // A returning subscriber opts in again: reactivate, rotate the token so the old unsubscribe
            // link stops working, and send a fresh welcome email with the new link.
            subscriber.IsActive = true;
            subscriber.SubscribedAtUtc = DateTimeOffset.UtcNow;
            subscriber.UnsubscribedAtUtc = null;
            subscriber.UnsubscribeToken = NewToken();

            if (!await TrySaveAsync(cancellationToken))
            {
                return NewsletterOutcome.Accepted(email);
            }
        }

        await SendWelcomeEmailAsync(
            email,
            subscriber.UnsubscribeToken,
            subscriber.SubscribedAtUtc,
            cancellationToken);

        return NewsletterOutcome.Accepted(email);
    }

    /// <inheritdoc />
    public async Task<bool> UnsubscribeAsync(
        string? token,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return false;
        }

        var value = token.Trim();
        if (value.Length != TokenLength)
        {
            return false;
        }

        var subscriber = await _context.NewsletterSubscribers
            .FirstOrDefaultAsync(s => s.UnsubscribeToken == value, cancellationToken);

        if (subscriber is null)
        {
            return false;
        }

        // Subscribers are never deleted, only deactivated (ARCHITECTURE Section 28.4). A second click on
        // the same link still shows the confirmation, so the page is safe to reload or share.
        if (subscriber.IsActive)
        {
            subscriber.IsActive = false;
            subscriber.UnsubscribedAtUtc = DateTimeOffset.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);
        }

        return true;
    }

    /// <summary>
    /// Sends the welcome email (PRD 12.5; DESIGN 2.5): a short message with the unsubscribe link built from
    /// the configured public base URL, never from the request host (ARCHITECTURE Section 30). A delivery
    /// failure is logged without the address or the token and never undoes the subscription.
    /// </summary>
    private async Task SendWelcomeEmailAsync(
        string email,
        string token,
        DateTimeOffset subscribedAtUtc,
        CancellationToken cancellationToken)
    {
        var baseUrl = _appOptions.PublicBaseUrl.TrimEnd('/');
        if (baseUrl.Length == 0)
        {
            _logger.LogWarning(
                "The newsletter welcome email was not sent because App:PublicBaseUrl is not set.");
            return;
        }

        var unsubscribeLink = $"{baseUrl}/Newsletter/Unsubscribe"
            + $"?token={Uri.EscapeDataString(token)}";

        var subscribedOn = PakistanTime.FormatDateTime(subscribedAtUtc);

        // The owner adapted the acknowledgment style to the newsletter on 22 Oct 2026: greeting,
        // confirmation, a details block, what we will send, and the signature. The form asks only for an
        // address, so the greeting is generic and the details block repeats that address and the signup
        // time in Pakistan time.
        var message = new EmailMessage
        {
            ToEmail = email,
            Subject = "Welcome to the Give-AID newsletter",
            Heading = "You're subscribed",
            Paragraphs = new[]
            {
                "Hello there,",
                "Thank you for subscribing to Give-AID. We've received your subscription, and your address "
                    + "is now on our newsletter list.",
                "Subscription details:\n"
                    + $"Email: {email}\n"
                    + $"Subscribed on: {subscribedOn}",
                "We'll only email this address about the newsletter, with occasional updates about our "
                    + "partner NGOs, the causes they support, and the programmes they run. There's nothing "
                    + "else you need to do.",
                "Thank you for your support.",
                "Kind regards,\nThe Give-AID Team"
            },
            Action = new EmailAction("Unsubscribe", unsubscribeLink),
            Note = "If you did not subscribe, please ignore this email or use the Unsubscribe button above."
        };

        if (!await _emailService.SendAsync(message, cancellationToken))
        {
            // No address or token in the log (ARCHITECTURE Section 30).
            _logger.LogWarning("The newsletter welcome email was not sent.");
        }
    }

    /// <summary>
    /// Saves the new or reactivated subscriber, reporting a concurrent duplicate as an ordinary result
    /// instead of a 500 (the unique email index is the final guard).
    /// </summary>
    private async Task<bool> TrySaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException)
        {
            _context.ChangeTracker.Clear();
            _logger.LogInformation(
                "A newsletter signup was not stored because the address is already subscribed.");

            return false;
        }
    }

    /// <summary>Trimmed and lower-cased, because the unique index expects the stored form (ARCHITECTURE 28.4).</summary>
    private static string NormalizeEmail(string? value) =>
        (value ?? string.Empty).Trim().ToLowerInvariant();

    private static bool IsValidEmail(string email) =>
        email.Length is > 0 and <= MaxEmailLength && EmailValidator.IsValid(email);

    /// <summary>A random 64-character hex token for the unsubscribe link; no personal data is encoded.</summary>
    private static string NewToken() =>
        Convert.ToHexString(RandomNumberGenerator.GetBytes(TokenLength / 2));
}
