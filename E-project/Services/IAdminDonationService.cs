using E_project.Services.Donations;

namespace E_project.Services;

/// <summary>
/// The read-only Admin donations list (DESIGN 8.13; TASKS P5-15). It only reads: donations are never
/// edited or deleted, there is no CSV export, and no card data exists to return.
/// </summary>
public interface IAdminDonationService
{
    /// <summary>The page size approved for the Admin lists (ARCHITECTURE Section 29).</summary>
    const int PageSize = 15;

    /// <summary>
    /// The requested page of donations, newest first, with the successful count and amount for the same
    /// filters. The date range is inclusive and compared on Pakistan-time dates.
    /// </summary>
    Task<AdminDonationListing> GetListingAsync(
        AdminDonationQuery query,
        CancellationToken cancellationToken = default);
}
