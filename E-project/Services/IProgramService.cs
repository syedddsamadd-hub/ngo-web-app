using E_project.Services.Programs;

namespace E_project.Services;

/// <summary>
/// The public Programmes listing query (DESIGN 6.8; ARCHITECTURE Sections 22.3 and 27). Only active
/// programmes of active NGOs are listed, and the status, category, NGO, search, sort, and page values
/// are applied on the server.
/// </summary>
public interface IProgramService
{
    /// <summary>The page size approved for the Programmes listing (DESIGN 6.8; ARCHITECTURE Section 22.3).</summary>
    const int PageSize = 8;

    /// <summary>
    /// Returns the filter options, the three area counts, the resolved selection, and the requested page
    /// of programmes for <paramref name="query"/>.
    /// </summary>
    Task<ProgramListing> GetListingAsync(ProgramQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// One active programme of an active NGO with its goals, activities, photos, and the other
    /// programmes of the same NGO, or <c>null</c> when it does not exist publicly (DESIGN 6.9;
    /// ARCHITECTURE Section 27).
    /// </summary>
    Task<ProgramDetails?> GetDetailsAsync(int id, CancellationToken cancellationToken = default);
}
