using E_project.Services.Invitations;

namespace E_project.Services;

/// <summary>
/// The read-only Admin invitations list (DESIGN 8.14; TASKS P5-17). It only reads: an invitation record is
/// never edited or deleted, and no invitation is sent from the Admin area.
/// </summary>
public interface IAdminInvitationService
{
    /// <summary>The page size approved for the Admin lists (ARCHITECTURE Section 29).</summary>
    const int PageSize = 15;

    /// <summary>The requested page of invitations, newest first.</summary>
    Task<AdminInvitationListing> GetListingAsync(
        AdminInvitationQuery query,
        CancellationToken cancellationToken = default);
}
