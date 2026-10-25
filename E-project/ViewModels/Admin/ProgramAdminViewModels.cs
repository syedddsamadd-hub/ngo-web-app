using System.ComponentModel.DataAnnotations;
using E_project.Helpers;
using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Admin;

/// <summary>
/// One row of the Admin Programmes list (DESIGN 8.6): image, name, category, NGO, the start and end
/// dates, the location, the number of interested users, and status, plus the two row actions.
/// </summary>
/// <param name="Id">The programme key.</param>
/// <param name="Name">The programme name.</param>
/// <param name="CategoryName">The programme's category.</param>
/// <param name="NgoName">The programme's NGO.</param>
/// <param name="DateRangeText">\"25 Oct 2026\" or \"25 Oct 2026 - 28 Nov 2026\".</param>
/// <param name="Location">The place shown on the public pages.</param>
/// <param name="InterestCount">The number of users currently interested (Active interests only).</param>
/// <param name="ImagePath">The stored image path, or <c>null</c> for the placeholder.</param>
/// <param name="IsActive">Whether the programme appears on the public site.</param>
/// <param name="Status">The Active or Inactive badge (DESIGN 9.4).</param>
/// <param name="EditUrl">The edit form destination.</param>
/// <param name="StatusActionUrl">The POST destination that flips the status.</param>
public sealed record ProgramListRowModel(
    int Id,
    string Name,
    string CategoryName,
    string NgoName,
    string DateRangeText,
    string Location,
    int InterestCount,
    string? ImagePath,
    bool IsActive,
    StatusBadgeModel Status,
    string EditUrl,
    string StatusActionUrl);

/// <summary>
/// The Admin Programmes list page (DESIGN 8.3 and 8.6): the filter bar, the paged rows, the result count,
/// and the pagination, all built by the controller from one service read.
/// </summary>
public sealed class ProgramListViewModel
{
    /// <summary>The toolbar filters (search, status, programme category, and NGO).</summary>
    public required FilterBarModel FilterBar { get; init; }

    /// <summary>The requested page of programmes.</summary>
    public required PagedResult<ProgramListRowModel> Page { get; init; }

    /// <summary>The pagination links, built from the current filters.</summary>
    public required PaginationModel Pagination { get; init; }

    /// <summary>The result count line, in the listing pages' shared wording.</summary>
    public required string ResultCountLabel { get; init; }

    /// <summary>The Clear filters destination; the bar shows the link only while a filter is active.</summary>
    public string? ClearFiltersUrl { get; init; }

    /// <summary>True when at least one programme exists, so the page can tell "none yet" from "no matches".</summary>
    public bool HasAnyProgram { get; init; }
}

/// <summary>One option of the form's programme-category or NGO select.</summary>
/// <param name="Id">The record key.</param>
/// <param name="Name">The name shown in the list.</param>
/// <param name="IsActive">False for a deactivated record, which stays selectable while a programme uses it.</param>
public sealed record ProgramOptionModel(int Id, string Name, bool IsActive)
{
    /// <summary>The label, with the inactive state spelled out so the choice is never ambiguous.</summary>
    public string Label => IsActive ? Name : $"{Name} (inactive)";
}

/// <summary>
/// The Admin programme create/edit form (DESIGN 8.6). Server-side rules follow the stored column lengths
/// (ARCHITECTURE Section 28.3). The form never binds the entity (RULES Section 5).
/// </summary>
public sealed class ProgramFormViewModel : IValidatableObject
{
    /// <summary>The programme key; 0 on the create form.</summary>
    public int Id { get; set; }

    /// <summary>Required; up to 150 characters (ARCHITECTURE Section 28.3).</summary>
    [Required(ErrorMessage = "Enter the programme name.")]
    [StringLength(150, ErrorMessage = "The name cannot be longer than 150 characters.")]
    [Display(Name = "Name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>Required; the programme must belong to one of the categories in the list.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "Choose a programme category.")]
    [Display(Name = "Programme category")]
    public int ProgramCategoryId { get; set; }

    /// <summary>Required; the programme must belong to one of the NGOs in the list.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "Choose an NGO.")]
    [Display(Name = "NGO")]
    public int NgoId { get; set; }

    /// <summary>Required; the overview shown as "About this programme"; up to 4,000 characters.</summary>
    [Required(ErrorMessage = "Enter an overview.")]
    [StringLength(4000, ErrorMessage = "The overview cannot be longer than 4,000 characters.")]
    [Display(Name = "Overview")]
    public string Overview { get; set; } = string.Empty;

    /// <summary>Required; one goal per line, up to 2,000 characters.</summary>
    [Required(ErrorMessage = "Enter at least one goal.")]
    [StringLength(2000, ErrorMessage = "The goals cannot be longer than 2,000 characters.")]
    [Display(Name = "Goals")]
    public string? Goals { get; set; }

    /// <summary>Required; the people the programme helps; up to 1,000 characters.</summary>
    [Required(ErrorMessage = "Enter who the programme helps.")]
    [StringLength(1000, ErrorMessage = "The \"who it helps\" text cannot be longer than 1,000 characters.")]
    [Display(Name = "Who it helps")]
    public string WhoItHelps { get; set; } = string.Empty;

    /// <summary>Required; one activity per line, up to 2,000 characters.</summary>
    [Required(ErrorMessage = "Enter at least one activity.")]
    [StringLength(2000, ErrorMessage = "The activities cannot be longer than 2,000 characters.")]
    [Display(Name = "Activities")]
    public string? Activities { get; set; }

    /// <summary>Required; the first day. It also decides Upcoming against Completed on the public pages.</summary>
    [Required(ErrorMessage = "Enter the start date.")]
    [DataType(DataType.Date)]
    [Display(Name = "Start date")]
    public DateOnly? StartDate { get; set; }

    /// <summary>Optional; the last day, which must not be before the start date.</summary>
    [DataType(DataType.Date)]
    [Display(Name = "End date")]
    public DateOnly? EndDate { get; set; }

    /// <summary>Required; the place shown with the dates; up to 200 characters.</summary>
    [Required(ErrorMessage = "Enter the location.")]
    [StringLength(200, ErrorMessage = "The location cannot be longer than 200 characters.")]
    [Display(Name = "Location")]
    public string Location { get; set; } = string.Empty;

    /// <summary>The Active/Inactive status (RULES Section 7: an inactive programme is not public).</summary>
    [Display(Name = "Status")]
    public bool IsActive { get; set; } = true;

    /// <summary>The stored image path, shown as the preview; <c>null</c> when none is stored.</summary>
    public string? ImagePath { get; set; }

    /// <summary>The image chosen in this submission, or <c>null</c> to keep the stored one.</summary>
    [Display(Name = "Image")]
    public IFormFile? Image { get; set; }

    /// <summary>True when the Admin asked to clear the stored image.</summary>
    public bool RemoveImage { get; set; }

    /// <summary>The programme-category choices from the service.</summary>
    public IReadOnlyList<ProgramOptionModel> CategoryOptions { get; set; } = Array.Empty<ProgramOptionModel>();

    /// <summary>The NGO choices from the service.</summary>
    public IReadOnlyList<ProgramOptionModel> NgoOptions { get; set; } = Array.Empty<ProgramOptionModel>();

    /// <summary>True on the edit form; the page uses it for the title and the action bar.</summary>
    public bool IsEdit => Id > 0;

    /// <summary>
    /// Enforces the rule the design implies but a single annotation cannot express: a programme cannot
    /// end before it starts (the public page compares the dates to decide Upcoming or Completed).
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartDate is DateOnly startDate
            && EndDate is DateOnly endDate
            && endDate < startDate)
        {
            yield return new ValidationResult(
                "The end date cannot be before the start date.",
                new[] { nameof(EndDate) });
        }
    }
}
