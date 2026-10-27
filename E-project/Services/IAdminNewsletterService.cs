using E_project.Services.Newsletter;

namespace E_project.Services;

/// <summary>
/// The Admin newsletter subscribers list (DESIGN 8.17; TASKS P5-18). It reads the list and flips the two
/// states; an address is never edited and never deleted (RULES Section 7), and no campaign is sent from
/// the Admin area.
/// </summary>
public interface IAdminNewsletterService
{
    /// <summary>The page size approved for the Admin lists (ARCHITECTURE Section 29).</summary>
    const int PageSize = 15;

    /// <summary>
    /// The requested page of subscribers, newest subscription first, with the active-subscriber count the
    /// page shows above the table.
    /// </summary>
    Task<AdminNewsletterListing> GetListingAsync(
        AdminNewsletterQuery query,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Deactivates or reactivates one address. Deactivating stamps <c>UnsubscribedAtUtc</c>, exactly like the
    /// public unsubscribe link, so the two paths agree; reactivating clears it again. The unsubscribe token
    /// is left untouched, so a link already in an inbox keeps working, and the row itself is kept.
    /// </summary>
    /// <returns><c>false</c> when the id does not exist.</returns>
    Task<bool> SetActiveAsync(int id, bool isActive, CancellationToken cancellationToken = default);
}
