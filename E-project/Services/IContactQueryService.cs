using E_project.Services.Contact;

namespace E_project.Services;

/// <summary>
/// The one query pipeline used by every Raise a Query form and by the Contact Us message form
/// (ARCHITECTURE Sections 24.5 and 24.6; PRD Sections 12.3 and 12.4). It validates and trims the
/// submission, applies the honeypot and the per-IP and per-email limits, stores a <c>ContactQuery</c>,
/// links it to the signed-in user, and sends the acknowledgment email.
/// </summary>
public interface IContactQueryService
{
    /// <summary>
    /// Processes one submission. A successful result means the row was stored (or the submission was
    /// discarded as spam) and the caller may redirect; an invalid or blocked result carries the trimmed
    /// values and the messages to show on the form.
    /// </summary>
    Task<ContactQueryOutcome> SubmitAsync(
        ContactQuerySubmission submission,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// The signed-in user's own queries, newest first, paged 10 at a time (DESIGN 7.6; ARCHITECTURE
    /// Section 29). Guest queries have no owner and can never appear here.
    /// </summary>
    Task<MyQueryListing> GetMyQueriesAsync(
        string userId,
        int page,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// One query with its reply, or <c>null</c> when it does not exist or belongs to someone else, so the
    /// caller can answer 404 (RULES Section 9.2).
    /// </summary>
    Task<MyQueryThread?> GetMyQueryAsync(
        int queryId,
        string userId,
        CancellationToken cancellationToken = default);
}
