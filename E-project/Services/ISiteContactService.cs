using E_project.Models;

namespace E_project.Services;

/// <summary>
/// The single source of the public contact details (DESIGN Sections 2.4 and 2.5; ARCHITECTURE Section 28.4).
/// The navbar, the footer, and later the Contact Us page all read the one Admin-editable
/// <see cref="SiteContact"/> record, so editing it changes every place at once (TASKS P3-14).
/// </summary>
public interface ISiteContactService
{
    /// <summary>
    /// Reads the single contact record.
    /// </summary>
    /// <returns>
    /// The record, or <c>null</c> when none exists yet. Callers hide their contact details rather than
    /// failing, so a missing or unreadable record never breaks a public page.
    /// </returns>
    Task<SiteContact?> GetAsync(CancellationToken cancellationToken = default);
}
