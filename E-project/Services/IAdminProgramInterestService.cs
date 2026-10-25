using E_project.Services.Interests;

namespace E_project.Services;

/// <summary>
/// The read-only Admin programme-interests list (DESIGN 8.14; TASKS P5-16). It only reads: there is no
/// approval workflow and no edit or delete action.
/// </summary>
public interface IAdminProgramInterestService
{
    /// <summary>The page size approved for the Admin lists (ARCHITECTURE Section 29).</summary>
    const int PageSize = 15;

    /// <summary>
    /// The requested page of active interests, newest first, with the programme summary count and the
    /// programme select options.
    /// </summary>
    Task<AdminInterestListing> GetListingAsync(
        AdminInterestQuery query,
        CancellationToken cancellationToken = default);
}
