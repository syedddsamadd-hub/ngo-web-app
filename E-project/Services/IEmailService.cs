using E_project.Services.Email;

namespace E_project.Services;

/// <summary>
/// The only way the application sends email (RULES Section 11; ARCHITECTURE Section 11).
/// Controllers and other services call this interface; SMTP code exists nowhere else.
/// </summary>
public interface IEmailService
{
    /// <summary>
    /// Sends one branded message through the configured SMTP account.
    /// <para>
    /// This method never throws for a failed delivery: a failure is logged safely (no credentials,
    /// no tokens, no message bodies, no full email addresses) and reported as <c>false</c>, so a mail
    /// problem can never break a registration, a query, or a donation (ARCHITECTURE Sections 24.5 and 25.3).
    /// </para>
    /// </summary>
    /// <returns><c>true</c> when the server accepted the message; otherwise <c>false</c>.</returns>
    Task<bool> SendAsync(EmailMessage message, CancellationToken cancellationToken = default);
}
