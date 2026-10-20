using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Ngos;

/// <summary>
/// The NGO Details page (DESIGN 6.7): cover and logo header, the four key figures, the in-page links,
/// the About, Causes, Programmes, and Gallery sections, the support and contact cards, and the three
/// other partner NGOs. Every URL and every number is built by the controller or this model, so the view
/// measures and filters nothing itself.
/// </summary>
public sealed class NgoDetailsViewModel
{
    public required int NgoId { get; init; }

    /// <summary>The NGO name, rendered as the page <c>h1</c>.</summary>
    public required string Name { get; init; }

    /// <summary>Home &gt; NGOs &gt; name (DESIGN 6.7).</summary>
    public required IReadOnlyList<BreadcrumbItem> Breadcrumbs { get; init; }

    public required string Description { get; init; }

    public string? CoverImageUrl { get; init; }

    public string? LogoUrl { get; init; }

    public string? RegistrationNumber { get; init; }

    public required string ContactEmail { get; init; }

    public required string ContactPhone { get; init; }

    public required string Address { get; init; }

    public required string City { get; init; }

    public required string Province { get; init; }

    public string? WebsiteUrl { get; init; }

    public required decimal RaisedAmount { get; init; }

    public required int CauseCount { get; init; }

    public required int ProgrammeCount { get; init; }

    public required int PhotoCount { get; init; }

    /// <summary>Up to four active causes, featured first and then newest (DESIGN 6.7).</summary>
    public required IReadOnlyList<CauseCardModel> Causes { get; init; }

    /// <summary>All active programmes, upcoming first (DESIGN 6.7).</summary>
    public required IReadOnlyList<ProgramCardModel> Programmes { get; init; }

    /// <summary>Up to six photos linking to their Gallery stories (DESIGN 6.7).</summary>
    public required IReadOnlyList<NgoPhotoModel> Photos { get; init; }

    /// <summary>Three other active NGOs (DESIGN 6.7).</summary>
    public required IReadOnlyList<NgoCardModel> OtherNgos { get; init; }

    /// <summary>The Help Centre query form with the design's anchor.</summary>
    public required string RaiseQueryUrl { get; init; }

    /// <summary>The Causes page filtered to this NGO, shown when it has more than four causes.</summary>
    public required string AllCausesUrl { get; init; }

    public bool HasRegistration => !string.IsNullOrWhiteSpace(RegistrationNumber);

    /// <summary>
    /// The website is rendered only when it is an absolute http or https URL (RULES Section 16), so a
    /// malformed or unsafe value from the data never becomes a link.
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

    public bool HasCauses => Causes.Count > 0;

    public bool HasProgrammes => Programmes.Count > 0;

    public bool HasPhotos => Photos.Count > 0;

    public bool HasOtherNgos => OtherNgos.Count > 0;

    /// <summary>"View all causes" appears only when more than four causes exist (DESIGN 6.7).</summary>
    public bool ShowAllCausesLink => CauseCount > Causes.Count;

    /// <summary>"City, Province", omitting either part when it is missing.</summary>
    public string Location => string.Join(", ",
        new[] { City, Province }.Where(value => !string.IsNullOrWhiteSpace(value)));

    public bool HasLocation => Location.Length > 0;

    /// <summary>The two letters shown when the NGO has no logo (DESIGN 5).</summary>
    public string Initials
    {
        get
        {
            var words = Name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return words.Length switch
            {
                0 => "?",
                1 => words[0][..Math.Min(2, words[0].Length)].ToUpperInvariant(),
                _ => $"{char.ToUpperInvariant(words[0][0])}{char.ToUpperInvariant(words[1][0])}"
            };
        }
    }

    /// <summary>The description split into plain paragraphs; line breaks are the only markup a visitor sees.</summary>
    public IReadOnlyList<string> AboutParagraphs => Description
        .Split('\n', StringSplitOptions.RemoveEmptyEntries)
        .Select(line => line.Trim())
        .Where(line => line.Length > 0)
        .ToList();

    /// <summary>"About {NGO}" (DESIGN 6.7), used as the About section heading.</summary>
    public string AboutHeading => $"About {Name}";

    /// <summary>The mailto destination of the header quick link and the contact card.</summary>
    public string EmailUrl => $"mailto:{ContactEmail}";

    /// <summary>The tel destination of the header quick link and the contact card.</summary>
    public string PhoneUrl => $"tel:{ContactPhone.Replace(" ", string.Empty, StringComparison.Ordinal)}";
}

/// <summary>
/// One photo in the "Moments" grid (DESIGN 6.7): its image and the Gallery story it opens.
/// </summary>
/// <param name="Title">The story title; it is also the image's alternative text.</param>
/// <param name="ImageUrl">The stored relative image path.</param>
/// <param name="Url">The Gallery story destination, built by the controller.</param>
public sealed record NgoPhotoModel(string Title, string ImageUrl, string Url);
