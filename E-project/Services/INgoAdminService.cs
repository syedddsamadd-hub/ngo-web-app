using E_project.Services.Ngos;

namespace E_project.Services;

/// <summary>
/// The Admin NGO module (DESIGN 8.4; TASKS P5-02). It is the only place the Admin list reads and the
/// only place an NGO is written, so the list, the form, and the status actions agree. NGOs are never
/// deleted: deactivation is the soft delete RULES Section 7 requires, and the public pages already hide
/// an inactive NGO.
/// </summary>
public interface INgoAdminService
{
    /// <summary>The page size approved for the Admin lists (ARCHITECTURE Section 29).</summary>
    const int PageSize = 15;

    /// <summary>
    /// The requested page of NGOs for the search and status values in <paramref name="query"/>, newest
    /// names first. Both active and inactive NGOs are included, because the Admin manages all of them.
    /// </summary>
    Task<AdminNgoListing> GetListingAsync(AdminNgoQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// One NGO with every field the form edits, or <c>null</c> when the id does not exist (the page then
    /// answers 404).
    /// </summary>
    Task<AdminNgoEditor?> GetForEditAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates an NGO after validating and storing its images. An invalid upload writes nothing and
    /// reports the reason against that image field.
    /// </summary>
    Task<AdminNgoSaveResult> CreateAsync(AdminNgoInput input, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates one NGO. A replaced or removed image is deleted from disk only after the new path is
    /// stored, and only when the old file lives under <c>/uploads/</c> (RULES Section 14).
    /// </summary>
    Task<AdminNgoSaveResult> UpdateAsync(
        int id,
        AdminNgoInput input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Activates or deactivates one NGO. Deactivating is the approved soft delete (RULES Section 7), so
    /// the record and its causes, programmes, and gallery items are kept.
    /// </summary>
    /// <returns><c>false</c> when the id does not exist.</returns>
    Task<bool> SetActiveAsync(int id, bool isActive, CancellationToken cancellationToken = default);
}
