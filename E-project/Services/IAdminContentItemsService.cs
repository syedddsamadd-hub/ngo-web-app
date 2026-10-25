using E_project.Services.Content;

namespace E_project.Services;

/// <summary>
/// The structured items under the About pages (DESIGN 8.9; TASKS P5-10): team members for Our Team, open
/// positions for Career With Us, and milestones for Our Achievements. It is the only place these rows are
/// read for editing and the only place they are written.
/// <para>
/// All three types may be deleted permanently, with the shared confirmation dialog (RULES Section 7), and
/// the public pages read only the active rows in display order, so a save here changes the matching page on
/// its next request. Team photos are stored through <c>IFileService</c>; positions and milestones carry text
/// only.
/// </para>
/// </summary>
public interface IAdminContentItemsService
{
    /// <summary>Every team member, active or not, in display order then name.</summary>
    Task<IReadOnlyList<AdminTeamMemberRow>> GetTeamAsync(CancellationToken cancellationToken = default);

    /// <summary>One team member with every field the form edits, or <c>null</c> when the id does not exist.</summary>
    Task<AdminTeamMemberEditor?> GetTeamMemberAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Creates a team member after validating and storing the optional photo.</summary>
    Task<AdminTeamSaveResult> CreateTeamMemberAsync(
        AdminTeamMemberInput input,
        CancellationToken cancellationToken = default);

    /// <summary>Updates one team member; a replaced or removed photo is deleted only after the save.</summary>
    Task<AdminTeamSaveResult> UpdateTeamMemberAsync(
        int id,
        AdminTeamMemberInput input,
        CancellationToken cancellationToken = default);

    /// <summary>Deletes one team member permanently and removes the stored photo.</summary>
    /// <returns><c>false</c> when the id does not exist.</returns>
    Task<bool> DeleteTeamMemberAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Every open position, active or not, in display order then title.</summary>
    Task<IReadOnlyList<AdminPositionRow>> GetPositionsAsync(CancellationToken cancellationToken = default);

    /// <summary>One position with every field the form edits, or <c>null</c> when the id does not exist.</summary>
    Task<AdminPositionEditor?> GetPositionAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Creates an open position and returns its key.</summary>
    Task<int> CreatePositionAsync(AdminPositionInput input, CancellationToken cancellationToken = default);

    /// <summary>Updates one open position.</summary>
    /// <returns><c>false</c> when the id does not exist.</returns>
    Task<bool> UpdatePositionAsync(
        int id,
        AdminPositionInput input,
        CancellationToken cancellationToken = default);

    /// <summary>Deletes one open position permanently.</summary>
    /// <returns><c>false</c> when the id does not exist.</returns>
    Task<bool> DeletePositionAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Every milestone, active or not, in display order then year (newest first).</summary>
    Task<IReadOnlyList<AdminMilestoneRow>> GetMilestonesAsync(CancellationToken cancellationToken = default);

    /// <summary>One milestone with every field the form edits, or <c>null</c> when the id does not exist.</summary>
    Task<AdminMilestoneEditor?> GetMilestoneAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Creates a milestone and returns its key.</summary>
    Task<int> CreateMilestoneAsync(AdminMilestoneInput input, CancellationToken cancellationToken = default);

    /// <summary>Updates one milestone.</summary>
    /// <returns><c>false</c> when the id does not exist.</returns>
    Task<bool> UpdateMilestoneAsync(
        int id,
        AdminMilestoneInput input,
        CancellationToken cancellationToken = default);

    /// <summary>Deletes one milestone permanently.</summary>
    /// <returns><c>false</c> when the id does not exist.</returns>
    Task<bool> DeleteMilestoneAsync(int id, CancellationToken cancellationToken = default);
}
