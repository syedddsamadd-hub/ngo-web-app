using E_project.Services.Content;

namespace E_project.Services;

/// <summary>
/// The Admin Content module (DESIGN 8.9; TASKS P5-09): the seven About pages and the single contact record
/// the navbar, footer, and Contact Us page share. It is the only place these rows are read for editing and
/// the only place they are written.
/// <para>
/// The page list is fixed: the seven slugs are seeded, every About page already links to them, and DESIGN
/// 8.9 asks for a list of editable pages rather than a create/delete workflow. Plain text only; the public
/// views encode every value. Team members, positions, and milestones are P5-10 and are not touched here.
/// </para>
/// </summary>
public interface IAdminContentService
{
    /// <summary>
    /// The seven editable pages in the About navigation order (DESIGN 8.9), with the stored title and the
    /// time each was last saved.
    /// </summary>
    Task<IReadOnlyList<AdminContentPageRow>> GetPagesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// One page with every field its editor edits, or <c>null</c> when the slug is not one of the seven or
    /// has no stored row (the page then answers 404).
    /// </summary>
    Task<AdminContentPageEditor?> GetPageForEditAsync(
        string slug,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves one page's title, summary, and body as plain text and stamps <c>UpdatedAtUtc</c>. The slug is
    /// never changed.
    /// </summary>
    /// <returns><c>false</c> when the slug is not one of the seven stored pages.</returns>
    Task<bool> UpdatePageAsync(
        string slug,
        AdminContentPageInput input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// The single contact record. A missing record comes back with empty values and no timestamp, so the
    /// form still renders; saving then creates it.
    /// </summary>
    Task<AdminSiteContactEditor> GetContactAsync(CancellationToken cancellationToken = default);

    /// <summary>Saves the contact record (creating it when it is missing) and stamps <c>UpdatedAtUtc</c>.</summary>
    Task UpdateContactAsync(
        AdminSiteContactInput input,
        CancellationToken cancellationToken = default);
}
