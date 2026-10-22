using System.ComponentModel.DataAnnotations;
using E_project.Services.Categories;
using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Admin;

/// <summary>
/// One row of an Admin category list (DESIGN 8.5): name, icon choice, order, how many records use it,
/// and status, plus the two row actions.
/// </summary>
/// <param name="Id">The category key.</param>
/// <param name="Name">The category name.</param>
/// <param name="IconKey">The cause category's icon key, or <c>null</c> for a programme category.</param>
/// <param name="DisplayOrder">The Admin's display order.</param>
/// <param name="UsageCount">The causes (or programmes) that use the category.</param>
/// <param name="IsActive">Whether the category is offered on the public pages.</param>
/// <param name="Status">The Active or Inactive badge (DESIGN 9.4).</param>
/// <param name="EditUrl">The edit form destination.</param>
/// <param name="StatusActionUrl">The POST destination that flips the status.</param>
public sealed record CategoryRowModel(
    int Id,
    string Name,
    string? IconKey,
    int DisplayOrder,
    int UsageCount,
    bool IsActive,
    StatusBadgeModel Status,
    string EditUrl,
    string StatusActionUrl);

/// <summary>
/// An Admin category list page (DESIGN 8.5). DESIGN calls the two category lists "a simple list", so the
/// page shows every category in display order without paging.
/// </summary>
public sealed class CategoryListViewModel
{
    /// <summary>Which category table the page edits.</summary>
    public required AdminCategoryKind Kind { get; init; }

    /// <summary>The page heading ("Cause categories" or "Programme categories").</summary>
    public required string Title { get; init; }

    /// <summary>The one-line description under the heading.</summary>
    public required string Description { get; init; }

    /// <summary>The Add action destination.</summary>
    public required string CreateUrl { get; init; }

    /// <summary>The tab that is current in the shared Causes tab strip.</summary>
    public required string TabsCurrent { get; init; }

    /// <summary>The usage column header ("Causes" or "Programmes").</summary>
    public required string UsageHeader { get; init; }

    /// <summary>True for the cause categories page, which has the icon column and field.</summary>
    public required bool HasIcon { get; init; }

    /// <summary>The categories in display order.</summary>
    public required IReadOnlyList<CategoryRowModel> Rows { get; init; }
}

/// <summary>
/// The Admin category create/edit form (DESIGN 8.5). Both kinds share it; the icon key appears only for a
/// cause category, because <c>ProgramCategory</c> has no icon column (ARCHITECTURE Section 28.3).
/// </summary>
public sealed class CategoryFormViewModel : IValidatableObject
{
    /// <summary>The category key; 0 on the create form.</summary>
    public int Id { get; set; }

    /// <summary>Which category table is being edited; carried as a hidden field.</summary>
    public AdminCategoryKind Kind { get; set; }

    /// <summary>Required; up to 80 characters and unique (ARCHITECTURE Section 28.2 and 28.3).</summary>
    [Required(ErrorMessage = "Enter the category name.")]
    [StringLength(80, ErrorMessage = "The name cannot be longer than 80 characters.")]
    [Display(Name = "Name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The icon key, required for a cause category and unused for a programme category. The form stores
    /// the identifier the public category tiles read; no icon set is approved yet (P3-01).
    /// </summary>
    [StringLength(40, ErrorMessage = "The icon key cannot be longer than 40 characters.")]
    [Display(Name = "Icon key")]
    public string? IconKey { get; set; }

    /// <summary>Required; 0 to 999, where a lower number appears first.</summary>
    [Range(0, 999, ErrorMessage = "Enter a display order between 0 and 999.")]
    [Display(Name = "Display order")]
    public int DisplayOrder { get; set; }

    /// <summary>The Active/Inactive status (RULES Section 7: an inactive category is not public).</summary>
    [Display(Name = "Status")]
    public bool IsActive { get; set; } = true;

    /// <summary>True on the edit form.</summary>
    public bool IsEdit => Id > 0;

    /// <summary>True for a cause category, which stores an icon key.</summary>
    public bool IsCauseCategory => Kind == AdminCategoryKind.Cause;

    /// <summary>Requires the icon key on a cause category; the column is required in the database.</summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (IsCauseCategory && string.IsNullOrWhiteSpace(IconKey))
        {
            yield return new ValidationResult(
                "Enter an icon key, for example children or education.",
                new[] { nameof(IconKey) });
        }
    }
}
