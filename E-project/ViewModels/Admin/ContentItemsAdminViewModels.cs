using System.ComponentModel.DataAnnotations;
using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Admin;

/// <summary>
/// The Admin team-members list (DESIGN 8.9; TASKS P5-10): every member, active or not, in the order Our
/// Team follows, with the two row actions and the permanent delete.
/// </summary>
public sealed class TeamMembersListViewModel
{
    /// <summary>The stored members in display order then name.</summary>
    public required IReadOnlyList<TeamMemberRowModel> Members { get; init; }
}

/// <summary>One row of the Admin team-members list (DESIGN 8.9).</summary>
/// <param name="Id">The team member key.</param>
/// <param name="Name">The member's name.</param>
/// <param name="Role">The member's role.</param>
/// <param name="GroupName">Leadership or Team; Our Team groups by it.</param>
/// <param name="PhotoPath">The stored photo path, or <c>null</c> for the initials.</param>
/// <param name="Initials">The two-letter stand-in shown while no photo is stored.</param>
/// <param name="DisplayOrder">The Admin's order.</param>
/// <param name="Status">The Active or Inactive badge (DESIGN 9.4).</param>
/// <param name="EditUrl">The edit form destination.</param>
/// <param name="DeleteUrl">The POST destination of the permanent delete.</param>
public sealed record TeamMemberRowModel(
    int Id,
    string Name,
    string Role,
    string GroupName,
    string? PhotoPath,
    string Initials,
    int DisplayOrder,
    StatusBadgeModel Status,
    string EditUrl,
    string DeleteUrl);

/// <summary>
/// The Admin team-member create/edit form (DESIGN 8.9). Rules follow the stored column lengths
/// (ARCHITECTURE Section 28.4), and the form never binds the entity (RULES Section 5).
/// </summary>
public sealed class TeamMemberFormViewModel
{
    /// <summary>The team member key; 0 on the create form.</summary>
    public int Id { get; set; }

    /// <summary>Required; up to 100 characters.</summary>
    [Required(ErrorMessage = "Enter the member's name.")]
    [StringLength(100, ErrorMessage = "The name cannot be longer than 100 characters.")]
    [Display(Name = "Name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>Required; up to 100 characters.</summary>
    [Required(ErrorMessage = "Enter the member's role.")]
    [StringLength(100, ErrorMessage = "The role cannot be longer than 100 characters.")]
    [Display(Name = "Role")]
    public string Role { get; set; } = string.Empty;

    /// <summary>Required; up to 300 characters (the short biography on the card).</summary>
    [Required(ErrorMessage = "Enter a short biography.")]
    [StringLength(300, ErrorMessage = "The biography cannot be longer than 300 characters.")]
    [Display(Name = "Short biography")]
    public string Bio { get; set; } = string.Empty;

    /// <summary>Required; the heading Our Team groups the member under, up to 60 characters.</summary>
    [Required(ErrorMessage = "Enter the group.")]
    [StringLength(60, ErrorMessage = "The group cannot be longer than 60 characters.")]
    [Display(Name = "Group")]
    public string GroupName { get; set; } = string.Empty;

    /// <summary>Required; 0 to 999, where a lower number appears first.</summary>
    [Range(0, 999, ErrorMessage = "Enter a display order between 0 and 999.")]
    [Display(Name = "Display order")]
    public int DisplayOrder { get; set; }

    /// <summary>The Active/Inactive status (an inactive member never reaches Our Team).</summary>
    [Display(Name = "Status")]
    public bool IsActive { get; set; } = true;

    /// <summary>The stored photo path, shown as the preview; <c>null</c> when none is stored.</summary>
    public string? PhotoPath { get; set; }

    /// <summary>The photo chosen in this submission, or <c>null</c> to keep the stored one.</summary>
    [Display(Name = "Photo")]
    public IFormFile? Photo { get; set; }

    /// <summary>True when the Admin asked to clear the stored photo.</summary>
    public bool RemovePhoto { get; set; }

    /// <summary>True on the edit form; the page uses it for the title and the POST destination.</summary>
    public bool IsEdit => Id > 0;

    /// <summary>The two-letter stand-in shown while no photo is stored, built from the entered name.</summary>
    public string Initials => AdminInitials.From(Name, "T");
}

/// <summary>The Admin open-positions list (DESIGN 8.9; TASKS P5-10).</summary>
public sealed class PositionsListViewModel
{
    /// <summary>The stored positions in display order then title.</summary>
    public required IReadOnlyList<PositionRowModel> Positions { get; init; }
}

/// <summary>One row of the Admin open-positions list (DESIGN 8.9).</summary>
/// <param name="Id">The position key.</param>
/// <param name="Title">The position title.</param>
/// <param name="EmploymentType">Full-time, part-time, volunteer, internship, and so on.</param>
/// <param name="Location">Where the role is based.</param>
/// <param name="DisplayOrder">The Admin's order.</param>
/// <param name="Status">The Active or Inactive badge (DESIGN 9.4).</param>
/// <param name="EditUrl">The edit form destination.</param>
/// <param name="DeleteUrl">The POST destination of the permanent delete.</param>
public sealed record PositionRowModel(
    int Id,
    string Title,
    string EmploymentType,
    string Location,
    int DisplayOrder,
    StatusBadgeModel Status,
    string EditUrl,
    string DeleteUrl);

/// <summary>
/// The Admin open-position create/edit form (DESIGN 8.9). Rules follow the stored column lengths
/// (ARCHITECTURE Section 28.4), and the form never binds the entity (RULES Section 5).
/// </summary>
public sealed class PositionFormViewModel
{
    /// <summary>The position key; 0 on the create form.</summary>
    public int Id { get; set; }

    /// <summary>Required; up to 120 characters.</summary>
    [Required(ErrorMessage = "Enter the position title.")]
    [StringLength(120, ErrorMessage = "The title cannot be longer than 120 characters.")]
    [Display(Name = "Title")]
    public string Title { get; set; } = string.Empty;

    /// <summary>Required; up to 40 characters (Full-time, Part-time, Volunteer, Internship).</summary>
    [Required(ErrorMessage = "Enter the employment type.")]
    [StringLength(40, ErrorMessage = "The employment type cannot be longer than 40 characters.")]
    [Display(Name = "Type")]
    public string EmploymentType { get; set; } = string.Empty;

    /// <summary>Required; up to 100 characters (a city or "Remote").</summary>
    [Required(ErrorMessage = "Enter the location.")]
    [StringLength(100, ErrorMessage = "The location cannot be longer than 100 characters.")]
    [Display(Name = "Location")]
    public string Location { get; set; } = string.Empty;

    /// <summary>Required; the short description, up to 500 characters.</summary>
    [Required(ErrorMessage = "Enter the short description.")]
    [StringLength(500, ErrorMessage = "The description cannot be longer than 500 characters.")]
    [Display(Name = "Short description")]
    public string Summary { get; set; } = string.Empty;

    /// <summary>Required; 0 to 999, where a lower number appears first.</summary>
    [Range(0, 999, ErrorMessage = "Enter a display order between 0 and 999.")]
    [Display(Name = "Display order")]
    public int DisplayOrder { get; set; }

    /// <summary>The Active/Inactive status (an inactive position never reaches Career With Us).</summary>
    [Display(Name = "Status")]
    public bool IsActive { get; set; } = true;

    /// <summary>True on the edit form; the page uses it for the title and the POST destination.</summary>
    public bool IsEdit => Id > 0;
}

/// <summary>The Admin milestones list (DESIGN 8.9; TASKS P5-10).</summary>
public sealed class MilestonesListViewModel
{
    /// <summary>The stored milestones in display order then year.</summary>
    public required IReadOnlyList<MilestoneRowModel> Milestones { get; init; }
}

/// <summary>One row of the Admin milestones list (DESIGN 8.9).</summary>
/// <param name="Id">The milestone key.</param>
/// <param name="Year">The year the milestone belongs to.</param>
/// <param name="Title">The milestone title.</param>
/// <param name="Description">The one line under the title.</param>
/// <param name="DisplayOrder">The Admin's order.</param>
/// <param name="Status">The Active or Inactive badge (DESIGN 9.4).</param>
/// <param name="EditUrl">The edit form destination.</param>
/// <param name="DeleteUrl">The POST destination of the permanent delete.</param>
public sealed record MilestoneRowModel(
    int Id,
    int Year,
    string Title,
    string Description,
    int DisplayOrder,
    StatusBadgeModel Status,
    string EditUrl,
    string DeleteUrl);

/// <summary>
/// The Admin milestone create/edit form (DESIGN 8.9). Rules follow the stored column lengths
/// (ARCHITECTURE Section 28.4), and the form never binds the entity (RULES Section 5).
/// </summary>
public sealed class MilestoneFormViewModel
{
    /// <summary>The earliest year the story can claim; the platform was planned in 2025.</summary>
    public const int EarliestYear = 2000;

    /// <summary>The latest year an Admin may enter, so a typo cannot create a far-future entry.</summary>
    public const int LatestYear = 2100;

    /// <summary>The milestone key; 0 on the create form.</summary>
    public int Id { get; set; }

    /// <summary>Required; a four-digit year between 2000 and 2100.</summary>
    [Range(EarliestYear, LatestYear, ErrorMessage = "Enter a year between 2000 and 2100.")]
    [Display(Name = "Year")]
    public int Year { get; set; }

    /// <summary>Required; up to 120 characters.</summary>
    [Required(ErrorMessage = "Enter the milestone title.")]
    [StringLength(120, ErrorMessage = "The title cannot be longer than 120 characters.")]
    [Display(Name = "Title")]
    public string Title { get; set; } = string.Empty;

    /// <summary>Required; the one line under the title, up to 300 characters.</summary>
    [Required(ErrorMessage = "Enter the one-line description.")]
    [StringLength(300, ErrorMessage = "The description cannot be longer than 300 characters.")]
    [Display(Name = "One line")]
    public string Description { get; set; } = string.Empty;

    /// <summary>Required; 0 to 999, where a lower number appears first.</summary>
    [Range(0, 999, ErrorMessage = "Enter a display order between 0 and 999.")]
    [Display(Name = "Display order")]
    public int DisplayOrder { get; set; }

    /// <summary>The Active/Inactive status (an inactive milestone never reaches Our Achievements).</summary>
    [Display(Name = "Status")]
    public bool IsActive { get; set; } = true;

    /// <summary>True on the edit form; the page uses it for the title and the POST destination.</summary>
    public bool IsEdit => Id > 0;
}

/// <summary>
/// The two-letter stand-in the Admin lists show while a member has no photo (DESIGN 8.9), built the same way
/// the public team cards build theirs.
/// </summary>
public static class AdminInitials
{
    /// <summary>Returns the first letters of the first two words, or <paramref name="fallback"/> for a blank name.</summary>
    public static string From(string? name, string fallback)
    {
        var words = (name ?? string.Empty)
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (words.Length == 0)
        {
            return fallback;
        }

        if (words.Length == 1)
        {
            return words[0].Length >= 2
                ? words[0][..2].ToUpperInvariant()
                : words[0].ToUpperInvariant();
        }

        return string.Concat(words[0][..1], words[1][..1]).ToUpperInvariant();
    }
}
