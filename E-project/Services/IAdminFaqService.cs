using E_project.Services.Help;

namespace E_project.Services;

/// <summary>
/// The Admin side of the Help Centre (DESIGN 8.10; TASKS P5-11): the FAQ list with its filters, the FAQ
/// create and edit forms, the category list, and the publish and delete actions.
/// <para>
/// Only this service reads or writes the two FAQ tables for the Admin. A category may be permanently
/// deleted only while it holds no FAQs (RULES Section 7); an FAQ is deleted permanently. Every state change
/// is reflected on the public Help Centre on its next request, because that page reads the same rows.
/// </para>
/// </summary>
public interface IAdminFaqService
{
    /// <summary>The FAQ list: the search, status, and category filters, 15 rows per page.</summary>
    Task<AdminFaqListing> GetFaqsAsync(
        AdminFaqQuery query,
        CancellationToken cancellationToken = default);

    /// <summary>One FAQ with every field the form edits, or <c>null</c> when the id does not exist.</summary>
    Task<AdminFaqEditor?> GetFaqAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>The categories the FAQ form offers, plus the next free display order.</summary>
    Task<AdminFaqFormOptions> GetFormOptionsAsync(CancellationToken cancellationToken = default);

    /// <summary>Creates an FAQ after checking the category is one the form offers.</summary>
    Task<AdminFaqSaveResult> CreateFaqAsync(
        AdminFaqInput input,
        CancellationToken cancellationToken = default);

    /// <summary>Updates one FAQ; the category must be one the form offers.</summary>
    Task<AdminFaqSaveResult> UpdateFaqAsync(
        int id,
        AdminFaqInput input,
        CancellationToken cancellationToken = default);

    /// <summary>Deletes one FAQ permanently (RULES Section 7).</summary>
    /// <returns><c>false</c> when the id does not exist.</returns>
    Task<bool> DeleteFaqAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Publishes or unpublishes one FAQ, which changes whether the Help Centre shows it.</summary>
    /// <returns><c>false</c> when the id does not exist.</returns>
    Task<bool> SetFaqPublishedAsync(
        int id,
        bool isPublished,
        CancellationToken cancellationToken = default);

    /// <summary>Every category, published or not, in display order then name.</summary>
    Task<AdminFaqCategoryListing> GetCategoriesAsync(CancellationToken cancellationToken = default);

    /// <summary>One category as its form needs it, or <c>null</c> when the id does not exist.</summary>
    Task<AdminFaqCategoryEditor?> GetCategoryAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Creates a category and returns its key.</summary>
    Task<int> CreateCategoryAsync(
        AdminFaqCategoryInput input,
        CancellationToken cancellationToken = default);

    /// <summary>Updates one category.</summary>
    /// <returns><c>false</c> when the id does not exist.</returns>
    Task<bool> UpdateCategoryAsync(
        int id,
        AdminFaqCategoryInput input,
        CancellationToken cancellationToken = default);

    /// <summary>Publishes or unpublishes one category.</summary>
    /// <returns><c>false</c> when the id does not exist.</returns>
    Task<bool> SetCategoryPublishedAsync(
        int id,
        bool isPublished,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a category permanently, but only while it has no FAQs (RULES Section 7); otherwise it is
    /// kept and should be unpublished.
    /// </summary>
    Task<AdminFaqCategoryDeleteOutcome> DeleteCategoryAsync(
        int id,
        CancellationToken cancellationToken = default);
}
