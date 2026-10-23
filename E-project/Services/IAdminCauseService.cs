using E_project.Services.Causes;

namespace E_project.Services;

/// <summary>
/// The Admin Causes module (DESIGN 8.5; TASKS P5-04). It is the only place the Admin list reads and the
/// only place a cause is written, so the list, the form, and the status actions agree. Causes are never
/// deleted: deactivation is the soft delete RULES Section 7 requires, and the public pages already hide
/// an inactive cause.
/// </summary>
public interface IAdminCauseService
{
    /// <summary>The page size approved for the Admin lists (ARCHITECTURE Section 29).</summary>
    const int PageSize = 15;

    /// <summary>
    /// The requested page of causes for the values in <paramref name="query"/>, name A to Z. Both active
    /// and inactive causes are included, because the Admin manages all of them.
    /// </summary>
    Task<AdminCauseListing> GetListingAsync(AdminCauseQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// The choices of the form's category and NGO selects. A deactivated record the cause already uses is
    /// included, so an edit keeps it instead of silently choosing another.
    /// </summary>
    Task<AdminCauseFormOptions> GetFormOptionsAsync(
        int? includeCategoryId = null,
        int? includeNgoId = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// One cause with every field the form edits, or <c>null</c> when the id does not exist (the page
    /// then answers 404).
    /// </summary>
    Task<AdminCauseEditor?> GetForEditAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a cause after validating and storing its image. An invalid upload writes nothing and
    /// reports the reason against the image field.
    /// </summary>
    Task<AdminCauseSaveResult> CreateAsync(AdminCauseInput input, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates one cause. A replaced or removed image is deleted from disk only after the new path is
    /// stored, and only when the old file lives under <c>/uploads/</c> (RULES Section 14).
    /// </summary>
    Task<AdminCauseSaveResult> UpdateAsync(
        int id,
        AdminCauseInput input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Activates or deactivates one cause. Deactivating is the approved soft delete (RULES Section 7), so
    /// the record and its donations are kept.
    /// </summary>
    /// <returns><c>false</c> when the id does not exist.</returns>
    Task<bool> SetActiveAsync(int id, bool isActive, CancellationToken cancellationToken = default);
}
