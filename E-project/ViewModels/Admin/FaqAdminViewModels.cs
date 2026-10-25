using System.ComponentModel.DataAnnotations;
using E_project.Helpers;
using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Admin;

/// <summary>
/// The Admin FAQ list (DESIGN 8.10; TASKS P5-11): the shared filter bar, the paged questions, and the two
/// row actions plus the permanent delete.
/// </summary>
public sealed class FaqListViewModel
{
    /// <summary>The search, status, and category controls (DESIGN 9.2).</summary>
    public required FilterBarModel FilterBar { get; init; }

    /// <summary>The FAQs on this page.</summary>
    public required PagedResult<FaqListRowModel> Page { get; init; }

    /// <summary>The pager built from the current filters.</summary>
    public required PaginationModel Pagination { get; init; }

    /// <summary>The "Showing X of Y FAQs" line.</summary>
    public required string ResultCountLabel { get; init; }

    /// <summary>The destination of the Clear filters link, or <c>null</c>.</summary>
    public string? ClearFiltersUrl { get; init; }

    /// <summary>True when any FAQ exists, so the empty state can tell "none yet" from "no matches".</summary>
    public bool HasAnyItem { get; init; }
}

/// <summary>One row of the Admin FAQ list (DESIGN 8.10).</summary>
/// <param name="Id">The FAQ key.</param>
/// <param name="Question">The question text.</param>
/// <param name="CategoryName">The category that groups it on the Help Centre.</param>
/// <param name="IsCommon">Whether it carries the Common Questions flag.</param>
/// <param name="DisplayOrder">The Admin's order inside its category.</param>
/// <param name="IsPublished">Whether the Help Centre shows it.</param>
/// <param name="Status">The Published or Unpublished badge (DESIGN 9.4).</param>
/// <param name="EditUrl">The edit form destination.</param>
/// <param name="DeleteUrl">The POST destination of the permanent delete.</param>
/// <param name="ToggleUrl">The POST destination that flips the published state.</param>
public sealed record FaqListRowModel(
    int Id,
    string Question,
    string CategoryName,
    bool IsCommon,
    int DisplayOrder,
    bool IsPublished,
    StatusBadgeModel Status,
    string EditUrl,
    string DeleteUrl,
    string ToggleUrl);

/// <summary>
/// The Admin FAQ create/edit form (DESIGN 8.10). The answer is plain text, the category is required, and
/// the Common Questions flag is the one switch the Help Centre's top section reads.
/// </summary>
public sealed class FaqFormViewModel
{
    /// <summary>The FAQ key; 0 on the create form.</summary>
    public int Id { get; set; }

    /// <summary>Required; up to 200 characters (ARCHITECTURE Section 28.4).</summary>
    [Required(ErrorMessage = "Enter the question.")]
    [StringLength(200, ErrorMessage = "The question cannot be longer than 200 characters.")]
    [Display(Name = "Question")]
    public string Question { get; set; } = string.Empty;

    /// <summary>Required plain text; up to 2,000 characters (ARCHITECTURE Section 28.4).</summary>
    [Required(ErrorMessage = "Enter the answer.")]
    [StringLength(2000, ErrorMessage = "The answer cannot be longer than 2,000 characters.")]
    [Display(Name = "Answer")]
    public string Answer { get; set; } = string.Empty;

    /// <summary>Required; the category whose group the Help Centre shows the question in.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "Choose a category.")]
    [Display(Name = "Category")]
    public int FaqCategoryId { get; set; }

    /// <summary>Required; 0 to 999, where a lower number appears first inside the category.</summary>
    [Range(0, 999, ErrorMessage = "Enter a display order between 0 and 999.")]
    [Display(Name = "Display order")]
    public int DisplayOrder { get; set; }

    /// <summary>The published state; only published FAQs in a published category are public.</summary>
    [Display(Name = "Status")]
    public bool IsPublished { get; set; } = true;

    /// <summary>Whether the question joins the Common Questions set at the top of the Help Centre.</summary>
    [Display(Name = "Common question")]
    public bool IsCommon { get; set; }

    /// <summary>The categories the select offers, every one published or not.</summary>
    public IReadOnlyList<FaqCategoryChoiceModel> Categories { get; set; } =
        Array.Empty<FaqCategoryChoiceModel>();

    /// <summary>True on the edit form; the page uses it for the title and the POST destination.</summary>
    public bool IsEdit => Id > 0;
}

/// <summary>
/// One category choice of the FAQ form (DESIGN 8.10). An unpublished category stays selectable, so an
/// existing question never silently loses its group when the category is hidden.
/// </summary>
/// <param name="Id">The category key.</param>
/// <param name="Name">The category name.</param>
/// <param name="IsPublished">Whether the Help Centre shows the category.</param>
public sealed record FaqCategoryChoiceModel(int Id, string Name, bool IsPublished);

/// <summary>The Admin FAQ category list (DESIGN 8.10).</summary>
public sealed class FaqCategoryListViewModel
{
    /// <summary>The categories in display order then name.</summary>
    public required IReadOnlyList<FaqCategoryListRowModel> Rows { get; init; }

    /// <summary>The Add category destination.</summary>
    public required string CreateUrl { get; init; }
}

/// <summary>One row of the Admin FAQ category list (DESIGN 8.10).</summary>
/// <param name="Id">The category key.</param>
/// <param name="Name">The category name.</param>
/// <param name="DisplayOrder">The Admin's order.</param>
/// <param name="FaqCount">Every FAQ in the category, published or not.</param>
/// <param name="IsPublished">Whether the Help Centre shows the category.</param>
/// <param name="Status">The Published or Unpublished badge (DESIGN 9.4).</param>
/// <param name="EditUrl">The edit form destination.</param>
/// <param name="DeleteUrl">The POST destination of the permanent delete; used only when empty.</param>
/// <param name="ToggleUrl">The POST destination that flips the published state.</param>
/// <param name="CanDelete">True only while the category has no FAQs (RULES Section 7).</param>
public sealed record FaqCategoryListRowModel(
    int Id,
    string Name,
    int DisplayOrder,
    int FaqCount,
    bool IsPublished,
    StatusBadgeModel Status,
    string EditUrl,
    string DeleteUrl,
    string ToggleUrl,
    bool CanDelete);

/// <summary>
/// The Admin FAQ category create/edit form (DESIGN 8.10). A category is unpublished rather than deleted
/// while it holds questions; the rule is explained on the form.
/// </summary>
public sealed class FaqCategoryFormViewModel
{
    /// <summary>The category key; 0 on the create form.</summary>
    public int Id { get; set; }

    /// <summary>Required; up to 100 characters (ARCHITECTURE Section 28.4).</summary>
    [Required(ErrorMessage = "Enter the category name.")]
    [StringLength(100, ErrorMessage = "The name cannot be longer than 100 characters.")]
    [Display(Name = "Name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>Required; 0 to 999, where a lower number appears first.</summary>
    [Range(0, 999, ErrorMessage = "Enter a display order between 0 and 999.")]
    [Display(Name = "Display order")]
    public int DisplayOrder { get; set; }

    /// <summary>The published state; a hidden category's questions leave the Help Centre.</summary>
    [Display(Name = "Status")]
    public bool IsPublished { get; set; } = true;

    /// <summary>True on the edit form; the page uses it for the title and the POST destination.</summary>
    public bool IsEdit => Id > 0;
}
