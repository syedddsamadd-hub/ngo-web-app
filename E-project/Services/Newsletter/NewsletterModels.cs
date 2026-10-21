namespace E_project.Services.Newsletter;

/// <summary>
/// One raw newsletter signup exactly as it arrived from the footer form, before trimming or validation.
/// Nothing here is trusted (PRD 12.5; ARCHITECTURE Sections 24.6 and 29).
/// </summary>
/// <param name="Email">The entered email address, or <c>null</c>.</param>
/// <param name="Honeypot">The hidden honeypot field; a filled value marks the submission as spam.</param>
/// <param name="IpAddress">The request's remote address, used only for the in-memory per-IP limit.</param>
public sealed record NewsletterSubmission(string? Email, string? Honeypot, string? IpAddress);

/// <summary>
/// The outcome of one newsletter signup. An invalid address and a reached limit are normal results, not
/// errors, so the footer band can show the approved message and keep the entered value.
/// </summary>
/// <param name="Succeeded">True when the address is subscribed (or already was), so the band shows success.</param>
/// <param name="Email">The trimmed address to show again when the band has to be re-rendered.</param>
/// <param name="ErrorMessage">The approved inline message, or <c>null</c> on success.</param>
public sealed record NewsletterOutcome(string Email, bool Succeeded, string? ErrorMessage = null)
{
    /// <summary>
    /// The approved success state. The same result is returned for an address that is already subscribed,
    /// so the page never reveals whether an address was known (PRD 12.5; DESIGN 2.5).
    /// </summary>
    public static NewsletterOutcome Accepted(string email) => new(email, true);

    /// <summary>A rejected address or a reached limit; the entered address is kept for the retry.</summary>
    public static NewsletterOutcome Rejected(string email, string message) => new(email, false, message);
}
