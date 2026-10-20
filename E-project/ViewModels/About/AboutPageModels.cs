using E_project.ViewModels.Shared;

namespace E_project.ViewModels.About;

/// <summary>
/// The shared About sub-page header (DESIGN 6.13): breadcrumb Home &gt; About Us &gt; page, the
/// <c>h1</c>, the subtitle, and the horizontal About sub-navigation with the current page marked.
/// </summary>
public sealed class AboutPageHeader
{
    /// <summary>The ContentPage slug of the current page.</summary>
    public required string Slug { get; init; }

    /// <summary>The page header data (DESIGN 9.1).</summary>
    public required PageHeaderModel Header { get; init; }

    /// <summary>The seven About links, in the approved navbar order.</summary>
    public required IReadOnlyList<AboutNavItem> Nav { get; init; }
}

/// <summary>One pill of the About sub-navigation. The current page is not a link.</summary>
public sealed record AboutNavItem(string Title, string Url, bool IsCurrent);

/// <summary>One value of the About stats card, already formatted (DESIGN 6.1).</summary>
public sealed record AboutStatModel(string Label, string Value);

/// <summary>
/// The six approved service cards (DESIGN 6.1). On Read About Us they sit under the "What We Do"
/// <c>h2</c>, so each card is an <c>h3</c>; on the What We Do sub-page the cards are the top level under
/// the page <c>h1</c>, so each card is an <c>h2</c>.
/// </summary>
public sealed record ServiceCardsModel(bool CardsAreH2 = false);

/// <summary>
/// The Read About Us page (DESIGN 6.1): the intro with its four figures, the Who We Are paragraphs,
/// and the closing Join Our Mission band. The What We Do cards are approved static copy in the view.
/// </summary>
public sealed class AboutIndexViewModel
{
    public required string Subtitle { get; init; }

    /// <summary>The Who We Are paragraphs from the editable body, or the approved copy.</summary>
    public required IReadOnlyList<string> Paragraphs { get; init; }

    public required IReadOnlyList<AboutStatModel> Stats { get; init; }

    public required string DonateUrl { get; init; }

    public required CtaBandModel Cta { get; init; }
}

/// <summary>The What We Do sub-page (DESIGN 6.13): intro, the six service cards, and a Programmes link.</summary>
public sealed class AboutWhatWeDoViewModel
{
    public required AboutPageHeader Page { get; init; }

    public required IReadOnlyList<string> Paragraphs { get; init; }

    public required string ProgrammesUrl { get; init; }

    public required CtaBandModel Cta { get; init; }
}

/// <summary>The Our Mission sub-page (DESIGN 6.13): mission and vision statements plus four values.</summary>
public sealed class AboutMissionViewModel
{
    public required AboutPageHeader Page { get; init; }

    public required IReadOnlyList<string> Paragraphs { get; init; }

    public required CtaBandModel Cta { get; init; }
}

/// <summary>The Our Team sub-page (DESIGN 6.13), grouped by the optional Leadership and Team groups.</summary>
public sealed class AboutTeamViewModel
{
    public required AboutPageHeader Page { get; init; }

    public required IReadOnlyList<string> Paragraphs { get; init; }

    public required IReadOnlyList<AboutTeamGroup> Groups { get; init; }

    public required CtaBandModel Cta { get; init; }
}

/// <summary>One team card; a missing photo shows <see cref="Initials"/> instead.</summary>
public sealed record AboutTeamMember(
    string Name,
    string Role,
    string Bio,
    string? PhotoUrl,
    string Initials);

/// <summary>One team group; a blank name means the cards render without a group heading.</summary>
public sealed record AboutTeamGroup(string Name, IReadOnlyList<AboutTeamMember> Members);

/// <summary>The Career With Us sub-page (DESIGN 6.13): intro, why join us, and the open positions.</summary>
public sealed class AboutCareerViewModel
{
    public required AboutPageHeader Page { get; init; }

    public required IReadOnlyList<string> Paragraphs { get; init; }

    public required IReadOnlyList<AboutPosition> Positions { get; init; }

    /// <summary>The approved Contact page link used by the empty state.</summary>
    public required string ContactUrl { get; init; }

    public required CtaBandModel Cta { get; init; }
}

/// <summary>One open position; the Apply link opens the Contact page with the subject filled in.</summary>
public sealed record AboutPosition(
    string Title,
    string EmploymentType,
    string Location,
    string Summary,
    string ApplyUrl);

/// <summary>The Our Achievements sub-page (DESIGN 6.13): four database figures and the milestone timeline.</summary>
public sealed class AboutAchievementsViewModel
{
    public required AboutPageHeader Page { get; init; }

    public required IReadOnlyList<string> Paragraphs { get; init; }

    public required IReadOnlyList<AboutStatModel> Stats { get; init; }

    public required IReadOnlyList<AboutMilestone> Milestones { get; init; }

    public required CtaBandModel Cta { get; init; }
}

/// <summary>One timeline entry, newest first.</summary>
public sealed record AboutMilestone(int Year, string Title, string Description);

/// <summary>The Our Supporters sub-page (DESIGN 6.13): thank-you text, partner logos, and the Causes call to action.</summary>
public sealed class AboutSupportersViewModel
{
    public required AboutPageHeader Page { get; init; }

    public required IReadOnlyList<string> Paragraphs { get; init; }

    public required IReadOnlyList<AboutPartner> Partners { get; init; }

    public required string PartnersUrl { get; init; }

    public required string BecomeSupporterUrl { get; init; }

    public required CtaBandModel Cta { get; init; }
}

/// <summary>One logo tile; a partner without a logo shows its name and initials instead.</summary>
public sealed record AboutPartner(string Name, string? LogoUrl, string Initials);
