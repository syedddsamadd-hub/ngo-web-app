using E_project.Options;
using E_project.Services.Email;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace E_project.Services;

/// <summary>
/// Gmail SMTP email sender built on MailKit and MimeKit (RULES Section 11; PRD Section 14).
/// Host and port are normal configuration; the account name and app password are secrets and are
/// never written to logs (ARCHITECTURE Section 30).
/// </summary>
public sealed class EmailService : IEmailService
{
    /// <summary>
    /// Client-side guard so a slow or unreachable SMTP server cannot hold a request open for
    /// MailKit's two-minute default. This is a transport guard, not a documented product limit.
    /// </summary>
    private static readonly TimeSpan SendTimeout = TimeSpan.FromSeconds(30);

    private readonly EmailOptions _options;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<EmailOptions> options, ILogger<EmailService> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<bool> SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(message);

        if (string.IsNullOrWhiteSpace(message.ToEmail) ||
            string.IsNullOrWhiteSpace(message.Subject) ||
            string.IsNullOrWhiteSpace(message.Heading))
        {
            _logger.LogWarning("Email not sent: the recipient, subject, and heading are all required.");
            return false;
        }

        // The application must start and keep serving requests when the optional SMTP secret is absent
        // (TASKS P0-02), so a missing credential is a logged skip, not an error.
        if (!TryGetCredentials(out var smtpUser, out var smtpPassword))
        {
            _logger.LogWarning(
                "Email not sent to {MaskedRecipient}: SMTP credentials are not configured.",
                MaskAddress(message.ToEmail));
            return false;
        }

        try
        {
            using var client = new SmtpClient { Timeout = (int)SendTimeout.TotalMilliseconds };

            // Gmail over port 587 with STARTTLS (RULES Section 11).
            await client.ConnectAsync(_options.SmtpHost, _options.SmtpPort, SecureSocketOptions.StartTls, cancellationToken);
            await client.AuthenticateAsync(smtpUser, smtpPassword, cancellationToken);
            await client.SendAsync(BuildMimeMessage(message, smtpUser), cancellationToken);
            await client.DisconnectAsync(quit: true, cancellationToken);

            // Never log the full address, the subject, or the body (ARCHITECTURE Section 30).
            _logger.LogInformation("Email sent to {MaskedRecipient}.", MaskAddress(message.ToEmail));
            return true;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            _logger.LogInformation("Email send to {MaskedRecipient} was cancelled.", MaskAddress(message.ToEmail));
            return false;
        }
        catch (Exception exception)
        {
            // Safe failure logging: masked recipient, non-secret configuration, exception type, and a
            // detail string with any configured credential removed.
            _logger.LogWarning(
                "Email send to {MaskedRecipient} failed via {SmtpHost}:{SmtpPort}: {ErrorType}: {ErrorDetail}",
                MaskAddress(message.ToEmail),
                _options.SmtpHost,
                _options.SmtpPort,
                exception.GetType().Name,
                Sanitize(exception.Message, smtpUser, smtpPassword));
            return false;
        }
    }

    /// <summary>
    /// Masks an email address for logging: the first character of the local part plus the domain
    /// (ARCHITECTURE Section 30: never log full email addresses).
    /// </summary>
    internal static string MaskAddress(string? address)
    {
        if (string.IsNullOrWhiteSpace(address))
        {
            return "(none)";
        }

        var trimmed = address.Trim();
        var atIndex = trimmed.IndexOf('@');
        if (atIndex <= 0)
        {
            return "***";
        }

        return $"{trimmed[0]}***{trimmed[atIndex..]}";
    }

    /// <summary>
    /// Removes any configured credential text from a log detail before it is written
    /// (RULES Section 10: never log SMTP credentials).
    /// </summary>
    internal static string Sanitize(string? detail, string? smtpUser, string? smtpPassword)
    {
        if (string.IsNullOrWhiteSpace(detail))
        {
            return "(no detail)";
        }

        var sanitized = detail;
        if (!string.IsNullOrWhiteSpace(smtpPassword))
        {
            sanitized = sanitized.Replace(smtpPassword, "***", StringComparison.Ordinal);
        }

        if (!string.IsNullOrWhiteSpace(smtpUser))
        {
            sanitized = sanitized.Replace(smtpUser, "***", StringComparison.OrdinalIgnoreCase);
        }

        return sanitized;
    }

    /// <summary>
    /// Reads the SMTP secrets only when both are set. Callers use the returned values, so no code
    /// path has to silence nullability warnings to reach the SMTP client.
    /// </summary>
    private bool TryGetCredentials(out string smtpUser, out string smtpPassword)
    {
        smtpUser = _options.SmtpUser ?? string.Empty;
        smtpPassword = _options.SmtpPassword ?? string.Empty;
        return !string.IsNullOrWhiteSpace(smtpUser) && !string.IsNullOrWhiteSpace(smtpPassword);
    }

    private MimeMessage BuildMimeMessage(EmailMessage message, string smtpUser)
    {
        // The envelope sender is always the authenticated account, because Gmail only sends as that
        // account; the configured sender name supplies the display name.
        var senderName = string.IsNullOrWhiteSpace(_options.SenderName) ? smtpUser : _options.SenderName;

        var mime = new MimeMessage();
        mime.From.Add(new MailboxAddress(senderName, smtpUser));
        mime.To.Add(new MailboxAddress(message.ToName ?? string.Empty, message.ToEmail));

        if (!string.IsNullOrWhiteSpace(message.ReplyToEmail))
        {
            mime.ReplyTo.Add(new MailboxAddress(string.Empty, message.ReplyToEmail));
        }

        mime.Subject = message.Subject;

        var body = new BodyBuilder
        {
            HtmlBody = EmailTemplates.BuildHtml(message, senderName),
            TextBody = EmailTemplates.BuildText(message, senderName),
        };

        mime.Body = body.ToMessageBody();
        return mime;
    }
}
