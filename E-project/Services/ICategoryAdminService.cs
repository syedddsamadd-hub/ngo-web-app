using E_project.Services.Categories;

namespace E_project.Services;

/// <summary>
/// The Admin category module (DESIGN 8.5; TASKS P5-03). Cause categories and programme categories share
/// these rules: an Admin adds, edits, and deactivates them, and a category is never deleted (RULES
/// Section 7). The database's unique name index is reported as a form error rather than an exception.
/// </summary>
public interface ICategoryAdminService
{
    /// <summary>
    /// Every category of one kind in display order, with the number of causes (or programmes) that use it
    /// and the next free display order for the create form.
    /// </summary>
    Task<AdminCategoryList> GetListAsync(AdminCategoryKind kind, CancellationToken cancellationToken = default);

    /// <summary>One category with the fields the form edits, or <c>null</c> when the id does not exist.</summary>
    Task<AdminCategoryEditor?> GetForEditAsync(
        AdminCategoryKind kind,
        int id,
        CancellationToken cancellationToken = default);

    /// <summary>Creates a category, refusing a name another category already uses.</summary>
    Task<AdminCategorySaveResult> CreateAsync(
        AdminCategoryKind kind,
        AdminCategoryInput input,
        CancellationToken cancellationToken = default);

    /// <summary>Updates one category, refusing a name another category already uses.</summary>
    Task<AdminCategorySaveResult> UpdateAsync(
        AdminCategoryKind kind,
        int id,
        AdminCategoryInput input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Activates or deactivates one category. Deactivating is the approved soft delete (RULES Section 7),
    /// so the record and the causes or programmes that reference it are kept.
    /// </summary>
    /// <returns><c>false</c> when the id does not exist.</returns>
    Task<bool> SetActiveAsync(
        AdminCategoryKind kind,
        int id,
        bool isActive,
        CancellationToken cancellationToken = default);
}
