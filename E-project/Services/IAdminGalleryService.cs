using E_project.Services.Gallery;

namespace E_project.Services;

/// <summary>
/// The Admin Gallery module (DESIGN 8.8; TASKS P5-08). It is the only place the Admin list reads and the
/// only place a gallery story is written. Gallery stories are entered by the Admin only, and DESIGN 8.8
/// allows them to be deleted permanently, with confirmation (RULES Section 7).
/// </summary>
public interface IAdminGalleryService
{
    /// <summary>The page size approved for the Admin lists (ARCHITECTURE Section 29).</summary>
    const int PageSize = 15;

    /// <summary>
    /// The requested page of gallery stories for the values in <paramref name="query"/>, newest first - the
    /// same order the public Gallery uses, so the Admin sees the order visitors get.
    /// </summary>
    Task<AdminGalleryListing> GetListingAsync(
        AdminGalleryQuery query,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// The NGO and programme choices the form needs. Both lists include inactive records, because a story
    /// that already points at one must stay editable (DESIGN 8.8).
    /// </summary>
    Task<AdminGalleryOptions> GetFormOptionsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// One story with every field the form edits, or <c>null</c> when the id does not exist (the page then
    /// answers 404).
    /// </summary>
    Task<AdminGalleryEditor?> GetForEditAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a story after validating its choices and storing its image. An invalid upload or an unknown
    /// select value writes nothing and reports the reason against that field. The image may be left empty,
    /// which is how the owner's permanent content is stored until the photos are added.
    /// </summary>
    Task<AdminGallerySaveResult> CreateAsync(
        AdminGalleryInput input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates one story. A replaced or removed image is deleted from disk only after the new path is
    /// stored, and only when the old file lives under <c>/uploads/</c> (RULES Section 14).
    /// </summary>
    Task<AdminGallerySaveResult> UpdateAsync(
        int id,
        AdminGalleryInput input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes one story permanently (DESIGN 8.8 allows it, with confirmation) and removes its stored image.
    /// </summary>
    /// <returns><c>false</c> when the id does not exist.</returns>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
