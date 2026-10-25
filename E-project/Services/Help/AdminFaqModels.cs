using E_project.Helpers;

namespace E_project.Services.Help;

/// <summary>The status filter of the Admin FAQ list (DESIGN 8.10).</summary>
public enum AdminFaqStatusFilter
{
    /// <summary>Every FAQ, published or not.</summary>
    All,

    /// <summary>Only the FAQs the Help Centre shows.</summary>
    Published,

    /// <summary>Only the FAQs hidden from the Help Centre.</summary>
    Unpublished
}

/// <summary>The list query of the Admin FAQ page (DESIGN 8.3 and 8.10).</summary>
/// <param name="Search">The question search text, or <c>null</c>.</param>
/// <param name="Status">The resolved status filter.</param>
/// <param name="CategoryId">The chosen category, or <c>null</c> for every category.</param>
/// <param name="Page">The requested page, one-based.</param>
public sealed record AdminFaqQuery(
    string? Search,
    AdminFaqStatusFilter Status,
    int? CategoryId,
    int Page);

/// <summary>One row of the Admin FAQ list (DESIGN 8.10): question, category, Common flag, order, and status.</summary>
/// <param name="Id">The FAQ key.</param>
/// <param name="Question">The question text.</param>
/// <param name="CategoryName">The category that groups the question on the Help Centre.</param>
/// <param name="IsCommon">Whether the FAQ carries the Common Questions flag.</param>
/// <param name="DisplayOrder">The Admin's order inside its category.</param>
/// <param name="IsPublished">Whether the Help Centre shows the question.</param>
public sealed record AdminFaqRow(
    int Id,
    string Question,
    string CategoryName,
    bool IsCommon,
    int DisplayOrder,
    bool IsPublished);

/// <summary>The Admin FAQ list: the requested page and the filters it was produced from.</summary>
/// <param name="Page">The paged rows.</param>
/// <param name="Search">The search text that produced the page, or <c>null</c>.</param>
/// <param name="Status">The status filter that produced the page.</param>
/// <param name="CategoryId">The category filter that produced the page, or <c>null</c>.</param>
/// <param name="TotalItemCount">Every FAQ in the database, whatever the filters, so the page can tell
/// "none created yet" from "no matches".</param>
public sealed record AdminFaqListing(
    PagedResult<AdminFaqRow> Page,
    string? Search,
    AdminFaqStatusFilter Status,
    int? CategoryId,
    int TotalItemCount);

/// <summary>
/// One category as the Admin forms offer it (DESIGN 8.10). Every category is offered, published or not,
/// because an existing FAQ keeps its category while the category is hidden.
/// </summary>
/// <param name="Id">The category key.</param>
/// <param name="Name">The category name.</param>
/// <param name="IsPublished">Whether the Help Centre shows the category.</param>
public sealed record AdminFaqCategoryOption(int Id, string Name, bool IsPublished);

/// <summary>The choices the FAQ form needs, plus the next free display order (DESIGN 8.10).</summary>
/// <param name="Categories">Every category in display order then name.</param>
/// <param name="NextDisplayOrder">One past the highest stored FAQ order.</param>
public sealed record AdminFaqFormOptions(
    IReadOnlyList<AdminFaqCategoryOption> Categories,
    int NextDisplayOrder);

/// <summary>One FAQ as its editor needs it (DESIGN 8.10).</summary>
/// <param name="Id">The FAQ key.</param>
/// <param name="Question">The question text.</param>
/// <param name="Answer">The plain-text answer.</param>
/// <param name="FaqCategoryId">The category that groups the question.</param>
/// <param name="DisplayOrder">The Admin's order inside the category.</param>
/// <param name="IsPublished">Whether the Help Centre shows the question.</param>
/// <param name="IsCommon">Whether the FAQ carries the Common Questions flag.</param>
public sealed record AdminFaqEditor(
    int Id,
    string Question,
    string Answer,
    int FaqCategoryId,
    int DisplayOrder,
    bool IsPublished,
    bool IsCommon);

/// <summary>The values one FAQ form submission carries (DESIGN 8.10).</summary>
/// <param name="Question">The question text.</param>
/// <param name="Answer">The plain-text answer.</param>
/// <param name="FaqCategoryId">The chosen category.</param>
/// <param name="DisplayOrder">The display order.</param>
/// <param name="IsPublished">Whether the Help Centre shows it.</param>
/// <param name="IsCommon">Whether it joins the Common Questions set.</param>
public sealed record AdminFaqInput(
    string Question,
    string Answer,
    int FaqCategoryId,
    int DisplayOrder,
    bool IsPublished,
    bool IsCommon);

/// <summary>
/// The outcome of creating or updating one FAQ. A category that is not in the form's list is refused, so a
/// tampered value can never move a question to a row the Admin cannot see.
/// </summary>
/// <param name="Succeeded">Whether the record was saved.</param>
/// <param name="FaqId">The saved key, or 0 when nothing was saved.</param>
/// <param name="NotFound">True when the requested FAQ does not exist.</param>
/// <param name="UnknownCategory">True when the chosen category is not one the form offers.</param>
public sealed record AdminFaqSaveResult(
    bool Succeeded,
    int FaqId,
    bool NotFound,
    bool UnknownCategory)
{
    /// <summary>The record was saved.</summary>
    public static AdminFaqSaveResult Saved(int faqId) => new(true, faqId, false, false);

    /// <summary>The requested FAQ does not exist, so nothing was written.</summary>
    public static AdminFaqSaveResult Missing() => new(false, 0, true, false);

    /// <summary>A category that is not offered was chosen, so nothing was written.</summary>
    public static AdminFaqSaveResult RefusedCategory() => new(false, 0, false, true);
}

/// <summary>One row of the Admin FAQ category list (DESIGN 8.10).</summary>
/// <param name="Id">The category key.</param>
/// <param name="Name">The category name.</param>
/// <param name="DisplayOrder">The Admin's order among the categories.</param>
/// <param name="FaqCount">Every FAQ in the category, published or not.</param>
/// <param name="IsPublished">Whether the Help Centre shows the category.</param>
/// <param name="CanDelete">True only while the category has no FAQs (RULES Section 7).</param>
public sealed record AdminFaqCategoryRow(
    int Id,
    string Name,
    int DisplayOrder,
    int FaqCount,
    bool IsPublished,
    bool CanDelete);

/// <summary>The Admin FAQ category list, with the next free display order for the create form.</summary>
/// <param name="Rows">Every category in display order then name.</param>
/// <param name="NextDisplayOrder">One past the highest stored category order.</param>
public sealed record AdminFaqCategoryListing(
    IReadOnlyList<AdminFaqCategoryRow> Rows,
    int NextDisplayOrder);

/// <summary>One category as its editor needs it (DESIGN 8.10).</summary>
/// <param name="Id">The category key.</param>
/// <param name="Name">The category name.</param>
/// <param name="DisplayOrder">The Admin's order.</param>
/// <param name="IsPublished">Whether the Help Centre shows it.</param>
public sealed record AdminFaqCategoryEditor(
    int Id,
    string Name,
    int DisplayOrder,
    bool IsPublished);

/// <summary>The values one category form submission carries (DESIGN 8.10).</summary>
/// <param name="Name">The category name.</param>
/// <param name="DisplayOrder">The display order.</param>
/// <param name="IsPublished">Whether the Help Centre shows it.</param>
public sealed record AdminFaqCategoryInput(
    string Name,
    int DisplayOrder,
    bool IsPublished);

/// <summary>What happened when the Admin asked to delete a category (RULES Section 7).</summary>
public enum AdminFaqCategoryDeleteOutcome
{
    /// <summary>The empty category was removed.</summary>
    Deleted,

    /// <summary>No category has that key.</summary>
    NotFound,

    /// <summary>The category still holds FAQs, so it was kept and should be unpublished instead.</summary>
    NotEmpty
}
