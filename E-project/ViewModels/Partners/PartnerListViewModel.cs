using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Partners;

/// <summary>
/// The Our Partners page (DESIGN 6.14): page header, the partnership-type filter chips, the partner grid
/// or the empty state, and the become-a-partner band. Every URL is built by the controller from routing,
/// so the view guesses nothing.
/// </summary>
public sealed class PartnerListViewModel
{
    public required PageHeaderModel Header { get; init; }

    /// <summary>The "All" chip followed by one chip per partnership type (DESIGN 6.14).</summary>
    public required IReadOnlyList<PartnerTypeChipModel> TypeChips { get; init; }

    /// <summary>The partners to show; empty only when <see cref="EmptyState"/> is set instead.</summary>
    public required IReadOnlyList<PartnerCardModel> Partners { get; init; }

    /// <summary>Shown instead of the grid when there is nothing to show (DESIGN 6.14, 9.5).</summary>
    public EmptyStateModel? EmptyState { get; init; }

    /// <summary>The Help Centre query form with the design's anchor, used by the band button.</summary>
    public required string RaiseQueryUrl { get; init; }
}

/// <summary>One partnership-type filter chip (DESIGN 6.14); the selected chip is marked for assistive tech.</summary>
/// <param name="Name">The chip label; "All" for the unfiltered state.</param>
/// <param name="Url">The filter destination, built by the controller.</param>
/// <param name="IsSelected">Whether this chip is the current filter.</param>
public sealed record PartnerTypeChipModel(string Name, string Url, bool IsSelected);

/// <summary>
/// One partner card (DESIGN 6.14): the logo tile (or its initials), the name, the partnership type chip, a
/// two-line description, and the "Visit website" link when a safe address exists.
/// </summary>
/// <param name="Name">The partner name.</param>
/// <param name="LogoUrl">The stored relative logo path, or <c>null</c>.</param>
/// <param name="WebsiteUrl">The stored website, validated below before it can become a link.</param>
/// <param name="Description">The short plain-text description.</param>
/// <param name="PartnershipType">The Admin-entered partnership type.</param>
public sealed record PartnerCardModel(
    string Name,
    string? LogoUrl,
    string? WebsiteUrl,
    string Description,
    string PartnershipType)
{
    public bool HasLogo => !string.IsNullOrWhiteSpace(LogoUrl);

    /// <summary>
    /// The website is rendered only when it is an absolute http or https URL (ARCHITECTURE Section 30), so
    /// a malformed or unsafe value from the data never becomes a link. The link itself opens in a new tab
    /// with <c>rel="noopener noreferrer"</c> (DESIGN 6.14).
    /// </summary>
    public string? SafeWebsiteUrl
    {
        get
        {
            if (string.IsNullOrWhiteSpace(WebsiteUrl))
            {
                return null;
            }

            return Uri.TryCreate(WebsiteUrl, UriKind.Absolute, out var uri)
                && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
                ? WebsiteUrl
                : null;
        }
    }

    public bool HasWebsite => SafeWebsiteUrl is not null;

    /// <summary>
    /// Up to two initials for the logo tile when no logo file exists, so a card never shows an empty
    /// square. The fallback is the same one the Our Supporters and NGO cards use, and its exact style is
    /// recorded as a pending owner question in TASKS Section 4.
    /// </summary>
    public string Initials
    {
        get
        {
            var words = Name.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            return words.Length switch
            {
                0 => "?",
                1 => char.ToUpperInvariant(words[0][0]).ToString(),
                _ => string.Concat(
                    char.ToUpperInvariant(words[0][0]),
                    char.ToUpperInvariant(words[^1][0]))
            };
        }
    }
}
