namespace E_project.Services.Categories;

/// <summary>
/// Which category table an Admin page edits (DESIGN 8.5). The two kinds share the same page shape and
/// the same rules, so one service and one set of views serve both.
/// </summary>
public enum AdminCategoryKind
{
    /// <summary><c>CauseCategory</c>: the themes a cause belongs to, with an icon key.</summary>
    Cause,

    /// <summary><c>ProgramCategory</c>: the areas a programme belongs to, without an icon key.</summary>
    Program
}

/// <summary>
/// One row of the Admin category list (DESIGN 8.5): name, icon choice, order, the number of records that
/// use it, and status.
/// </summary>
/// <param name="Id">The category key.</param>
/// <param name="Name">The category name.</param>
/// <param name="IconKey">The cause category's stored icon key, or <c>null</c> for a programme category.</param>
/// <param name="DisplayOrder">The Admin's display order.</param>
/// <param name="UsageCount">The causes (or programmes) that reference the category.</param>
/// <param name="IsActive">Whether the category is offered on the public pages.</param>
public sealed record AdminCategoryRow(
    int Id,
    string Name,
    string? IconKey,
    int DisplayOrder,
    int UsageCount,
    bool IsActive);

/// <summary>
/// The Admin category list: every category in display order, plus the next free display order for the
/// create form.
/// </summary>
/// <param name="Rows">The categories.</param>
/// <param name="NextDisplayOrder">One past the highest stored order, used as the create form's default.</param>
public sealed record AdminCategoryList(IReadOnlyList<AdminCategoryRow> Rows, int NextDisplayOrder);

/// <summary>One category as the Admin form needs it.</summary>
/// <param name="Id">The category key.</param>
/// <param name="Name">The category name.</param>
/// <param name="IconKey">The icon key, or <c>null</c> for a programme category.</param>
/// <param name="DisplayOrder">The display order.</param>
/// <param name="IsActive">Whether the category is Active or Inactive.</param>
public sealed record AdminCategoryEditor(int Id, string Name, string? IconKey, int DisplayOrder, bool IsActive);

/// <summary>The values one Admin category form submission carries.</summary>
/// <param name="Name">The category name.</param>
/// <param name="IconKey">The cause category's icon key; ignored for a programme category.</param>
/// <param name="DisplayOrder">The display order.</param>
/// <param name="IsActive">Whether the category is Active or Inactive.</param>
public sealed record AdminCategoryInput(string Name, string? IconKey, int DisplayOrder, bool IsActive);

/// <summary>
/// The outcome of creating or updating one category. A duplicate name is a normal form error because the
/// database has a unique index on the name, so the page shows it under the field instead of failing.
/// </summary>
/// <param name="Succeeded">Whether the record was saved.</param>
/// <param name="Id">The saved key, or 0 when nothing was saved.</param>
/// <param name="NotFound">True when the requested category does not exist.</param>
/// <param name="DuplicateName">True when another category already uses the name.</param>
public sealed record AdminCategorySaveResult(bool Succeeded, int Id, bool NotFound, bool DuplicateName)
{
    /// <summary>The record was saved.</summary>
    public static AdminCategorySaveResult Saved(int id) => new(true, id, false, false);

    /// <summary>The requested category does not exist, so nothing was written.</summary>
    public static AdminCategorySaveResult Missing() => new(false, 0, true, false);

    /// <summary>Another category already uses the name, so nothing was written.</summary>
    public static AdminCategorySaveResult Duplicate() => new(false, 0, false, true);
}
