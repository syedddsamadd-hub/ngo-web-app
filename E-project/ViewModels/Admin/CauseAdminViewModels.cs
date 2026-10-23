using System.ComponentModel.DataAnnotations;
using E_project.Helpers;
using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Admin;

/// <summary>
/// One row of the Admin Causes list (DESIGN 8.5): image, name, category, NGO, target, raised, a small
/// progress bar, and status, plus the two row actions.
/// </summary>
/// <param name="Id">The cause key.</param>
/// <param name="Name">The cause name.</param>
/// <param name="CategoryName">The cause's category.</param>
/// <param name="NgoName">The cause's NGO.</param>
/// <param name="TargetLabel">The target as "Rs. 500,000".</param>
/// <param name="RaisedLabel">The raised amount as "Rs. 185,000".</param>
/// <param name="ProgressPercent">The rounded, clamped raised-versus-target percentage.</param>
/// <param name="ImagePath">The stored image path, or <c>null</c> for the placeholder.</param>
/// <param name="IsActive">Whether the cause appears on the public site.</param>
/// <param name="Status">The Active or Inactive badge (DESIGN 9.4).</param>
/// <param name="EditUrl">The edit form destination.</param>
/// <param name="StatusActionUrl">The POST destination that flips the status.</param>
public sealed record CauseListRowModel(
    int Id,
    string Name,
    string CategoryName,
    string NgoName,
    string TargetLabel,
    string RaisedLabel,
    int ProgressPercent,
    string? ImagePath,
    bool IsActive,
    StatusBadgeModel Status,
    string EditUrl,
    string StatusActionUrl);

/// <summary>
/// The Admin Causes list page (DESIGN 8.3 and 8.5): the filter bar, the paged rows, the result count, and
/// the pagination, all built by the controller from one service read.
/// </summary>
public sealed class CauseListViewModel
{
    /// <summary>The toolbar filters (search, status, cause category, and NGO).</summary>
    public required FilterBarModel FilterBar { get; init; }

    /// <summary>The requested page of causes.</summary>
    public required PagedResult<CauseListRowModel> Page { get; init; }

    /// <summary>The pagination links, built from the current filters.</summary>
    public required PaginationModel Pagination { get; init; }

    /// <summary>The result count line, in the listing pages' shared wording.</summary>
    public required string ResultCountLabel { get; init; }

    /// <summary>The Clear filters destination; the bar shows the link only while a filter is active.</summary>
    public string? ClearFiltersUrl { get; init; }

    /// <summary>True when at least one cause exists, so the page can tell "none yet" from "no matches".</summary>
    public bool HasAnyCause { get; init; }
}

/// <summary>One option of the form's cause-category or NGO select.</summary>
/// <param name="Id">The record key.</param>
/// <param name="Name">The name shown in the list.</param>
/// <param name="IsActive">False for a deactivated record, which stays selectable while a cause uses it.</param>
public sealed record CauseOptionModel(int Id, string Name, bool IsActive)
{
    /// <summary>The label, with the inactive state spelled out so the choice is never ambiguous.</summary>
    public string Label => IsActive ? Name : $"{Name} (inactive)";
}

/// <summary>
/// The Admin cause create/edit form (DESIGN 8.5). Server-side rules follow the stored column lengths
/// (ARCHITECTURE Section 28.2). The form never binds the entity (RULES Section 5).
/// </summary>
public sealed class CauseFormViewModel : IValidatableObject
{
    private const decimal MaxTargetAmount = 1_000_000_000m;

    /// <summary>The cause key; 0 on the create form.</summary>
    public int Id { get; set; }

    /// <summary>Required; up to 150 characters (ARCHITECTURE Section 28.2).</summary>
    [Required(ErrorMessage = "Enter the cause name.")]
    [StringLength(150, ErrorMessage = "The name cannot be longer than 150 characters.")]
    [Display(Name = "Name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>Required; the cause must belong to one of the categories in the list.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "Choose a cause category.")]
    [Display(Name = "Cause category")]
    public int CauseCategoryId { get; set; }

    /// <summary>Required; the cause must belong to one of the NGOs in the list.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "Choose an NGO.")]
    [Display(Name = "NGO")]
    public int NgoId { get; set; }

    /// <summary>Required; up to 4,000 characters (ARCHITECTURE Section 28.2).</summary>
    [Required(ErrorMessage = "Enter a description.")]
    [StringLength(4000, ErrorMessage = "The description cannot be longer than 4,000 characters.")]
    [Display(Name = "Description")]
    public string Description { get; set; } = string.Empty;

    /// <summary>Optional; one point per line, up to 2,000 characters (ARCHITECTURE Section 28.2).</summary>
    [StringLength(2000, ErrorMessage = "The donation notes cannot be longer than 2,000 characters.")]
    [Display(Name = "How your donation helps")]
    public string? HowItHelps { get; set; }

    /// <summary>Required; a positive target, rounded to two decimals when saved.</summary>
    [Range(typeof(decimal), "1", "1000000000", ErrorMessage = "Enter a target amount of at least Rs. 1.")]
    [Display(Name = "Target amount (Rs.)")]
    public decimal TargetAmount { get; set; }

    /// <summary>The Featured flag (DESIGN 8.5), which the public lists and Home prefer.</summary>
    [Display(Name = "Featured")]
    public bool IsFeatured { get; set; }

    /// <summary>The Active/Inactive status (RULES Section 7: an inactive cause is not public).</summary>
    [Display(Name = "Status")]
    public bool IsActive { get; set; } = true;

    /// <summary>The stored image path, shown as the preview; <c>null</c> when none is stored.</summary>
    public string? ImagePath { get; set; }

    /// <summary>The image chosen in this submission, or <c>null</c> to keep the stored one.</summary>
    [Display(Name = "Image")]
    public IFormFile? Image { get; set; }

    /// <summary>True when the Admin asked to clear the stored image.</summary>
    public bool RemoveImage { get; set; }

    /// <summary>The cause-category choices from the service.</summary>
    public IReadOnlyList<CauseOptionModel> CategoryOptions { get; set; } = Array.Empty<CauseOptionModel>();

    /// <summary>The NGO choices from the service.</summary>
    public IReadOnlyList<CauseOptionModel> NgoOptions { get; set; } = Array.Empty<CauseOptionModel>();

    /// <summary>True on the edit form; the page uses it for the title and the action bar.</summary>
    public bool IsEdit => Id > 0;

    /// <summary>The ceiling the form advertises next to the target field.</summary>
    public string TargetAmountLimitLabel => Money.Format(MaxTargetAmount);

    /// <summary>
    /// Enforces the rule a single data annotation cannot express: the target must not only be positive,
    /// it must also fit the stored `decimal(18,2)` column the site's figures are computed from.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (TargetAmount > MaxTargetAmount)
        {
            yield return new ValidationResult(
                $"Enter a target amount of {Money.Format(MaxTargetAmount)} or less.",
                new[] { nameof(TargetAmount) });
        }
    }
}
