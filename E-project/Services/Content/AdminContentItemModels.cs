using Microsoft.AspNetCore.Http;

namespace E_project.Services.Content;

/// <summary>
/// One row of the Admin team list (DESIGN 8.9): photo, name, role, group, order, and status.
/// </summary>
/// <param name="Id">The team member key.</param>
/// <param name="Name">The member's name.</param>
/// <param name="Role">The member's role.</param>
/// <param name="GroupName">Leadership or Team; the public page groups by it.</param>
/// <param name="PhotoPath">The stored photo path, or <c>null</c> for the initials.</param>
/// <param name="DisplayOrder">The Admin's order.</param>
/// <param name="IsActive">Whether the member appears on Our Team.</param>
public sealed record AdminTeamMemberRow(
    int Id,
    string Name,
    string Role,
    string GroupName,
    string? PhotoPath,
    int DisplayOrder,
    bool IsActive);

/// <summary>One team member as its editor needs it (DESIGN 8.9).</summary>
/// <param name="Id">The team member key.</param>
/// <param name="Name">The member's name.</param>
/// <param name="Role">The member's role.</param>
/// <param name="Bio">The two-line biography.</param>
/// <param name="GroupName">Leadership or Team.</param>
/// <param name="PhotoPath">The stored photo path, or <c>null</c>.</param>
/// <param name="DisplayOrder">The Admin's order.</param>
/// <param name="IsActive">Whether the member is shown.</param>
public sealed record AdminTeamMemberEditor(
    int Id,
    string Name,
    string Role,
    string Bio,
    string GroupName,
    string? PhotoPath,
    int DisplayOrder,
    bool IsActive);

/// <summary>The values one team-member submission carries (DESIGN 8.9).</summary>
/// <param name="Name">The member's name.</param>
/// <param name="Role">The member's role.</param>
/// <param name="Bio">The biography.</param>
/// <param name="GroupName">Leadership or Team.</param>
/// <param name="DisplayOrder">The Admin's order.</param>
/// <param name="IsActive">Whether the member is shown.</param>
/// <param name="Photo">The uploaded photo, or <c>null</c> to keep the current one.</param>
/// <param name="RemovePhoto">True to clear the stored photo.</param>
public sealed record AdminTeamMemberInput(
    string Name,
    string Role,
    string Bio,
    string GroupName,
    int DisplayOrder,
    bool IsActive,
    IFormFile? Photo,
    bool RemovePhoto);

/// <summary>
/// The outcome of creating or updating one team member. A refused upload reports the reason so the form can
/// show it under the photo field and write nothing.
/// </summary>
/// <param name="Succeeded">Whether the record was saved.</param>
/// <param name="TeamMemberId">The saved key, or 0 when nothing was saved.</param>
/// <param name="NotFound">True when the requested member does not exist.</param>
/// <param name="PhotoError">The photo rejection message, or <c>null</c>.</param>
public sealed record AdminTeamSaveResult(
    bool Succeeded,
    int TeamMemberId,
    bool NotFound,
    string? PhotoError)
{
    /// <summary>The record was saved.</summary>
    public static AdminTeamSaveResult Saved(int teamMemberId) => new(true, teamMemberId, false, null);

    /// <summary>The requested member does not exist, so nothing was written.</summary>
    public static AdminTeamSaveResult Missing() => new(false, 0, true, null);

    /// <summary>An upload was refused, so nothing was written.</summary>
    public static AdminTeamSaveResult RefusedPhoto(string photoError) => new(false, 0, false, photoError);
}

/// <summary>One row of the Admin open-positions list (DESIGN 8.9).</summary>
/// <param name="Id">The position key.</param>
/// <param name="Title">The position title.</param>
/// <param name="EmploymentType">Full-time, part-time, volunteer, internship, and so on.</param>
/// <param name="Location">Where the role is based.</param>
/// <param name="DisplayOrder">The Admin's order.</param>
/// <param name="IsActive">Whether the position appears on Career With Us.</param>
public sealed record AdminPositionRow(
    int Id,
    string Title,
    string EmploymentType,
    string Location,
    int DisplayOrder,
    bool IsActive);

/// <summary>One open position as its editor needs it (DESIGN 8.9).</summary>
/// <param name="Id">The position key.</param>
/// <param name="Title">The position title.</param>
/// <param name="EmploymentType">The employment type.</param>
/// <param name="Location">Where the role is based.</param>
/// <param name="Summary">The short description.</param>
/// <param name="DisplayOrder">The Admin's order.</param>
/// <param name="IsActive">Whether the position is shown.</param>
public sealed record AdminPositionEditor(
    int Id,
    string Title,
    string EmploymentType,
    string Location,
    string Summary,
    int DisplayOrder,
    bool IsActive);

/// <summary>The values one open-position submission carries (DESIGN 8.9).</summary>
/// <param name="Title">The position title.</param>
/// <param name="EmploymentType">The employment type.</param>
/// <param name="Location">Where the role is based.</param>
/// <param name="Summary">The short description.</param>
/// <param name="DisplayOrder">The Admin's order.</param>
/// <param name="IsActive">Whether the position is shown.</param>
public sealed record AdminPositionInput(
    string Title,
    string EmploymentType,
    string Location,
    string Summary,
    int DisplayOrder,
    bool IsActive);

/// <summary>One row of the Admin milestones list (DESIGN 8.9).</summary>
/// <param name="Id">The milestone key.</param>
/// <param name="Year">The year the milestone belongs to.</param>
/// <param name="Title">The milestone title.</param>
/// <param name="Description">The one line shown under the title.</param>
/// <param name="DisplayOrder">The Admin's order.</param>
/// <param name="IsActive">Whether the milestone appears on Our Achievements.</param>
public sealed record AdminMilestoneRow(
    int Id,
    int Year,
    string Title,
    string Description,
    int DisplayOrder,
    bool IsActive);

/// <summary>One milestone as its editor needs it (DESIGN 8.9).</summary>
/// <param name="Id">The milestone key.</param>
/// <param name="Year">The year.</param>
/// <param name="Title">The title.</param>
/// <param name="Description">The one line under the title.</param>
/// <param name="DisplayOrder">The Admin's order.</param>
/// <param name="IsActive">Whether the milestone is shown.</param>
public sealed record AdminMilestoneEditor(
    int Id,
    int Year,
    string Title,
    string Description,
    int DisplayOrder,
    bool IsActive);

/// <summary>The values one milestone submission carries (DESIGN 8.9).</summary>
/// <param name="Year">The year.</param>
/// <param name="Title">The title.</param>
/// <param name="Description">The one line under the title.</param>
/// <param name="DisplayOrder">The Admin's order.</param>
/// <param name="IsActive">Whether the milestone is shown.</param>
public sealed record AdminMilestoneInput(
    int Year,
    string Title,
    string Description,
    int DisplayOrder,
    bool IsActive);
