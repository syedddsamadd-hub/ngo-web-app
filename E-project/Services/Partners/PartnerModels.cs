namespace E_project.Services.Partners;

/// <summary>
/// One active partner (DESIGN 6.14; ARCHITECTURE Section 28.4). The logo, website, and descriptions are
/// Admin-entered plain text; the page validates the website before rendering it as a link.
/// </summary>
/// <param name="Id">The partner's key.</param>
/// <param name="Name">The partner name.</param>
/// <param name="LogoUrl">The stored relative logo path, or <c>null</c> when no logo file exists.</param>
/// <param name="WebsiteUrl">The stored website, still unvalidated; the view model exposes only a safe value.</param>
/// <param name="Description">The short plain-text description (ARCHITECTURE 28.4 caps it at 500 characters).</param>
/// <param name="PartnershipType">The Admin-entered partnership type, used by the filter chips.</param>
public sealed record PartnerCardItem(
    int Id,
    string Name,
    string? LogoUrl,
    string? WebsiteUrl,
    string Description,
    string PartnershipType);

/// <summary>
/// The Our Partners listing (DESIGN 6.14; ARCHITECTURE Section 27): the active partners matching the
/// selected type, the distinct partnership types of those partners, and the selected type.
/// </summary>
/// <param name="Partners">The partners on the page, ordered by name.</param>
/// <param name="Types">The distinct partnership types of the active partners, ordered by name.</param>
/// <param name="SelectedType">The matched type, or <c>null</c> for "All".</param>
public sealed record PartnerListing(
    IReadOnlyList<PartnerCardItem> Partners,
    IReadOnlyList<string> Types,
    string? SelectedType);
