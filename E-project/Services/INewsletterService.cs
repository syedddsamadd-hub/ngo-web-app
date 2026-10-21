using E_project.Services.Newsletter;

namespace E_project.Services;

/// <summary>
/// Newsletter signup and unsubscribe (PRD 12.5; DESIGN 2.5; ARCHITECTURE Sections 24.6 and 28.4).
/// The controller only passes the posted values in and renders the result; validation, the honeypot, the
/// per-IP limit, storage, and the welcome email live here.
/// </summary>
public interface INewsletterService
{
    /// <summary>
    /// Validates and stores one signup, then sends the welcome email with its unsubscribe link. A duplicate
    /// address reports the same success as a new one, and an email failure never undoes the subscription.
    /// </summary>
    Task<NewsletterOutcome> SubscribeAsync(
        NewsletterSubmission submission,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Deactivates the subscriber that owns <paramref name="token"/>. Returns <c>true</c> when the token
    /// matches a subscriber (including one that is already unsubscribed, so a second click is harmless),
    /// and <c>false</c> for a missing or unknown token (DESIGN 6.15).
    /// </summary>
    Task<bool> UnsubscribeAsync(string? token, CancellationToken cancellationToken = default);
}
