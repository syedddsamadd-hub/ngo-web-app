using System.Globalization;

namespace E_project.Services.Content;

/// <summary>
/// One editable About Us page (ARCHITECTURE Section 28.4). The title and summary are shown in the page
/// header; <see cref="Paragraphs"/> is the plain-text body split into paragraphs and is always rendered
/// encoded, never as HTML (ARCHITECTURE Section 30).
/// </summary>
public sealed record ContentPageContent(
    string Slug,
    string Title,
    string Summary,
    IReadOnlyList<string> Paragraphs,
    DateTimeOffset UpdatedAtUtc);

/// <summary>
/// One value of the About Us stats card (DESIGN 6.1): the number from the database over a short label.
/// The number is formatted with thousands separators, and zero stays "0".
/// </summary>
public sealed record AboutStat(int Value, string Label)
{
    public string DisplayValue => Value.ToString("N0", CultureInfo.InvariantCulture);
}

/// <summary>The four About Us figures (DESIGN 6.1): active records only, with Members as registered users.</summary>
public sealed record AboutStats(int PartnerNgos, int ActiveCauses, int Programmes, int Members);

/// <summary>
/// One team card on the Our Team page (DESIGN 6.13). The photo is optional; without one the card shows
/// the member's initials, so a card never renders an empty square.
/// </summary>
public sealed record TeamMemberItem(
    string Name,
    string Role,
    string Bio,
    string? PhotoUrl,
    string GroupName,
    string Initials);

/// <summary>One open position row on the Career With Us page (DESIGN 6.13; ARCHITECTURE 28.4).</summary>
public sealed record OpenPositionItem(
    string Title,
    string EmploymentType,
    string Location,
    string Summary);

/// <summary>One entry of the achievements timeline (DESIGN 6.13; ARCHITECTURE 28.4).</summary>
public sealed record MilestoneItem(int Year, string Title, string Description);

/// <summary>
/// One logo in the Our Supporters grid (DESIGN 6.13). The grid links to the Our Partners page, so a logo
/// is only a visual; the name is always shown as the accessible label.
/// </summary>
public sealed record PartnerItem(string Name, string? LogoUrl);
