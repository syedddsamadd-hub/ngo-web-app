using E_project.Services.Causes;

namespace E_project.Services;

/// <summary>
/// Read-only cause queries for the public site (ARCHITECTURE Sections 27 and 28.2). Only active causes of
/// active NGOs are ever returned, the raised amount is the sum of successful donations, and the page size
/// is the approved 9 (ARCHITECTURE Section 29).
/// </summary>
public interface ICauseService
{
    /// <summary>
    /// Builds one Causes page: category tiles with counts, the NGO filter options, the resolved selection,
    /// and the paged causes for the query (DESIGN 6.10).
    /// </summary>
    Task<CauseListing> GetListingAsync(CauseQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// Loads one active cause of an active NGO with its progress, NGO, donation settings presets, and
    /// related causes (DESIGN 6.11; ARCHITECTURE Section 27). Returns <c>null</c> for a missing, inactive,
    /// or soft-deleted cause, and for a cause whose NGO is inactive, so the page can show its state.
    /// </summary>
    Task<CauseDetails?> GetDetailsAsync(int causeId, CancellationToken cancellationToken = default);
}
