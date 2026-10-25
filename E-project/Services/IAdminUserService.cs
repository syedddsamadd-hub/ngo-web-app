using E_project.Services.Users;

namespace E_project.Services;

/// <summary>
/// The read-only Admin Users list (DESIGN 8.12; TASKS P5-14). It only reads: the page has no create, edit,
/// deactivate, or delete action, and it never returns a password hash, security stamp, or sign-in token.
/// </summary>
public interface IAdminUserService
{
    /// <summary>The page size approved for the Admin lists (ARCHITECTURE Section 29).</summary>
    const int PageSize = 15;

    /// <summary>
    /// The requested page of registered accounts, newest first. The search covers the full name, email, and
    /// phone; the date range is inclusive and compared on Pakistan-time dates.
    /// </summary>
    Task<AdminUserListing> GetListingAsync(
        AdminUserQuery query,
        CancellationToken cancellationToken = default);
}
