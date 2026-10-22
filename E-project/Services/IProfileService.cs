using E_project.Models;
using E_project.Services.Profiles;

namespace E_project.Services;

/// <summary>
/// The signed-in user's own profile (ARCHITECTURE Section 26.2; DESIGN 7.2; RULES 9.2). Reads never
/// leave the user's id, and the update never changes the email or the role.
/// </summary>
public interface IProfileService
{
    /// <summary>
    /// Reads the profile card values and the three overview figures (total donated, donations made, and
    /// programmes of interest) for the signed-in user.
    /// </summary>
    Task<ProfileOverview> GetAsync(ApplicationUser user, CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves the editable fields and marks the profile complete when it was not already. The caller has
    /// already validated the values; this method trims them and reports Identity's error codes.
    /// </summary>
    Task<ProfileUpdateResult> UpdateAsync(ApplicationUser user, ProfileUpdateRequest request);
}
