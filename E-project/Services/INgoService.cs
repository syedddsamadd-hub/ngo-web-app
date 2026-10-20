using E_project.Services.Ngos;

namespace E_project.Services;

/// <summary>
/// The public NGO queries (DESIGN 6.6 and 6.7; ARCHITECTURE Section 27). Only active NGOs are listed or
/// shown, and every figure is computed from active causes and successful donations; nothing is stored.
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

    /// <summary>
    /// One active NGO with its figures, active causes, active programmes, gallery photos, and three other
    /// active NGOs. A missing or inactive NGO returns <c>null</c>, so the page can answer 404.
    /// </summary>
    Task<NgoDetails?> GetDetailsAsync(int id, CancellationToken cancellationToken = default);
}
