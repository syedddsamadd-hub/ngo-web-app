using E_project.Services.Programs;

namespace E_project.Services;

/// <summary>
/// The Admin Programmes module (DESIGN 8.6; TASKS P5-06). It is the only place the Admin list reads and
/// the only place a programme is written, so the list, the form, and the status actions agree.
/// Programmes are never deleted: deactivation is the soft delete RULES Section 7 requires, and the public
/// pages already hide an inactive programme.
/// </summary>
public interface IAdminProgramService
{
    /// <summary>The page size approved for the Admin lists (ARCHITECTURE Section 29).</summary>
    const int PageSize = 15;

    /// <summary>
    /// The requested page of programmes for the values in <paramref name="query"/>, most recent start
    /// date first. Both active and inactive programmes are included, because the Admin manages all of
    /// them.
    /// </summary>
    Task<AdminProgramListing> GetListingAsync(
        AdminProgramQuery query,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// The choices of the form's category and NGO selects. A deactivated record the programme already
    /// uses is included, so an edit keeps it instead of silently choosing another.
    /// </summary>
    Task<AdminProgramFormOptions> GetFormOptionsAsync(
        int? includeCategoryId = null,
        int? includeNgoId = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// One programme with every field the form edits, or <c>null</c> when the id does not exist (the page
    /// then answers 404).
    /// </summary>
    Task<AdminProgramEditor?> GetForEditAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a programme after validating and storing its image. An invalid upload writes nothing and
    /// reports the reason against the image field.
    /// </summary>
    Task<AdminProgramSaveResult> CreateAsync(
        AdminProgramInput input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates one programme. A replaced or removed image is deleted from disk only after the new path is
    /// stored, and only when the old file lives under <c>/uploads/</c> (RULES Section 14).
    /// </summary>
    Task<AdminProgramSaveResult> UpdateAsync(
        int id,
        AdminProgramInput input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Activates or deactivates one programme. Deactivating is the approved soft delete (RULES Section 7),
    /// so the record and its interest rows are kept.
    /// </summary>
    /// <returns><c>false</c> when the id does not exist.</returns>
    Task<bool> SetActiveAsync(int id, bool isActive, CancellationToken cancellationToken = default);
}
