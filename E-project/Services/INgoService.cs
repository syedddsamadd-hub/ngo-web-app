using E_project.Services.Ngos;

namespace E_project.Services;

/// <summary>
/// The public NGO listing query (DESIGN 6.6; ARCHITECTURE Section 27). Only active NGOs are listed, and
/// the card figures are computed from active causes and successful donations; nothing is stored.
/// </summary>
public interface INgoService
{
    /// <summary>The page size approved for the NGO listing (ARCHITECTURE Section 29).</summary>
    const int PageSize = 12;

    /// <summary>
    /// Returns the filter options and the requested page of active NGOs for the search, category, city,
    /// sort, and page values in <paramref name="query"/>.
    /// </summary>
    Task<NgoListing> GetListingAsync(NgoQuery query, CancellationToken cancellationToken = default);
}
