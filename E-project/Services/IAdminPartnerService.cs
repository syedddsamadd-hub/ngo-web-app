using E_project.Services.Partners;

namespace E_project.Services;

/// <summary>
/// The Admin Partners module (DESIGN 8.7; TASKS P5-07). It is the only place the Admin list reads and the
/// only place a partner is written, so the list, the form, and the delete agree.
/// <para>
/// Unlike NGOs, causes, and programmes, DESIGN 8.7 allows a partner to be deleted permanently (RULES
/// Section 7): <see cref="DeleteAsync"/> removes the row and its stored logo behind the shared
/// confirmation dialog.
/// </para>
/// </summary>
public interface IAdminPartnerService
{
    /// <summary>The page size approved for the Admin lists (ARCHITECTURE Section 29).</summary>
    const int PageSize = 15;

    /// <summary>
    /// The requested page of partners for the values in <paramref name="query"/>, name A to Z. Both active
    /// and inactive partners are included, because the Admin manages all of them.
    /// </summary>
    Task<AdminPartnerListing> GetListingAsync(
        AdminPartnerQuery query,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// One partner with every field the form edits, or <c>null</c> when the id does not exist (the page then
    /// answers 404).
    /// </summary>
    Task<AdminPartnerEditor?> GetForEditAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a partner after validating and storing its logo. An invalid upload or website writes nothing
    /// and reports the reason against that field.
    /// </summary>
    Task<AdminPartnerSaveResult> CreateAsync(
        AdminPartnerInput input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates one partner. A replaced or removed logo is deleted from disk only after the new path is
    /// stored, and only when the old file lives under <c>/uploads/</c> (RULES Section 14).
    /// </summary>
    Task<AdminPartnerSaveResult> UpdateAsync(
        int id,
        AdminPartnerInput input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes one partner permanently (DESIGN 8.7) and removes its stored logo.
    /// </summary>
    /// <returns><c>false</c> when the id does not exist.</returns>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
