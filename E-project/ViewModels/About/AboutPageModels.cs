using E_project.ViewModels.Shared;

namespace E_project.ViewModels.About;

/// <summary>One value of the About stats card, already formatted (DESIGN 6.1).</summary>
public sealed record AboutStatModel(string Label, string Value);

/// <summary>
/// One "Explore more about Give-AID" card on Read About Us (about-subpages-design.md Section 7):
/// an icon tile, a title, one line, and a "Learn more" link to the page.
/// </summary>
public sealed record AboutLinkCard(string Title, string Text, string Url, string IconKey);

/// <summary>
/// The Read About Us page (DESIGN 6.1 as adjusted by about-subpages-design.md Section 7): the intro
/// with its four figures, the Who We Are paragraphs, the three Explore cards, and the Join Our Mission
/// band. The intro, impact panel, and Vision/Mission copy are approved static copy in the view.
/// </summary>
public sealed class AboutIndexViewModel
{
    public required string Subtitle { get; init; }

    /// <summary>The Who We Are paragraphs from the editable body, or the approved copy.</summary>
    public required IReadOnlyList<string> Paragraphs { get; init; }

    public required IReadOnlyList<AboutStatModel> Stats { get; init; }

    public required string DonateUrl { get; init; }

    public required IReadOnlyList<AboutLinkCard> ExploreCards { get; init; }

    public required CtaBandModel Cta { get; init; }
}

/// <summary>
/// What We Do (about-subpages-design.md Section 1): the intro and the "How Give-AID works" card, the
/// six focus areas, up to three upcoming programmes, and the page CTA.
/// </summary>
public sealed class AboutWhatWeDoViewModel
{
    public required PageHeaderModel Page { get; init; }

    public required IReadOnlyList<string> Paragraphs { get; init; }

    public required IReadOnlyList<AboutFocusArea> FocusAreas { get; init; }

    public required IReadOnlyList<ProgramCardModel> Programmes { get; init; }

    public required string ProgrammesUrl { get; init; }

    public required CtaBandModel Cta { get; init; }
}

/// <summary>
/// One focus area card (about-subpages-design.md Section 1): description, tags, and a "View causes"
/// link that opens the Causes page filtered to the category.
/// </summary>
public sealed record AboutFocusArea(
    string Title,
    string Description,
    IReadOnlyList<string> Tags,
    string IconKey,
    string CausesUrl);

/// <summary>
/// Our Mission (about-subpages-design.md Section 2): the intro, the Mission block and Vision card,
/// the four values, the three promise steps, and the page CTA.
/// </summary>
public sealed class AboutMissionViewModel
{
    public required PageHeaderModel Page { get; init; }

    public required IReadOnlyList<string> Paragraphs { get; init; }

    public required CtaBandModel Cta { get; init; }
}

/// <summary>
/// Our Team (about-subpages-design.md Section 3): the intro, the Leadership group, the other groups,
/// and the closing join band. This page has no CTA Band.
/// </summary>
public sealed class AboutTeamViewModel
{
    public required PageHeaderModel Page { get; init; }

    public required IReadOnlyList<string> Paragraphs { get; init; }

    public required IReadOnlyList<AboutTeamMember> Leadership { get; init; }

    public required IReadOnlyList<AboutTeamGroup> Groups { get; init; }

    public required string CareerUrl { get; init; }

    public bool HasMembers => Leadership.Count > 0 || Groups.Count > 0;
}

/// <summary>One team card; a missing photo shows <see cref="Initials"/> instead.</summary>
public sealed record AboutTeamMember(
    string Name,
    string Role,
    string Bio,
    string? PhotoUrl,
    string Initials);

/// <summary>One team group (for example "Team"), with its members in display order.</summary>
public sealed record AboutTeamGroup(string Name, IReadOnlyList<AboutTeamMember> Members);

/// <summary>
/// Career With Us (about-subpages-design.md Section 4): the intro and why-join cards, the open
/// positions, the how-to-apply steps, and the page CTA.
/// </summary>
public sealed class AboutCareerViewModel
{
    public required PageHeaderModel Page { get; init; }

    public required IReadOnlyList<string> Paragraphs { get; init; }

    public required IReadOnlyList<AboutPosition> Positions { get; init; }

    /// <summary>The Contact page link used by the empty state and the apply steps.</summary>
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

/// <summary>
/// Our Achievements (about-subpages-design.md Section 5): the intro and four live figures, the
/// milestone timeline grouped by year, the three newest stories, and the page CTA.
/// </summary>
public sealed class AboutAchievementsViewModel
{
    public required PageHeaderModel Page { get; init; }

    public required IReadOnlyList<string> Paragraphs { get; init; }

    public required IReadOnlyList<AboutStatModel> Stats { get; init; }

    public required IReadOnlyList<AboutMilestoneYear> Years { get; init; }

    public required IReadOnlyList<StoryCardModel> Stories { get; init; }

    public required string GalleryUrl { get; init; }

    public required CtaBandModel Cta { get; init; }
}

/// <summary>One year of the achievements timeline, with its milestones in display order.</summary>
public sealed record AboutMilestoneYear(int Year, IReadOnlyList<AboutMilestone> Milestones);

/// <summary>One timeline entry (title and one-line description).</summary>
public sealed record AboutMilestone(string Title, string Description);

/// <summary>
/// Our Supporters (about-subpages-design.md Section 6): the thank-you text, the first three active
/// testimonials, the partner logo grid, the ways to support, and the page CTA.
/// </summary>
public sealed class AboutSupportersViewModel
{
    public required PageHeaderModel Page { get; init; }

    public required IReadOnlyList<string> Paragraphs { get; init; }

    public required IReadOnlyList<TestimonialCardModel> Testimonials { get; init; }

    public required IReadOnlyList<AboutPartner> Partners { get; init; }

    public required string PartnersUrl { get; init; }

    public required IReadOnlyList<AboutWayToSupport> Ways { get; init; }

    public required CtaBandModel Cta { get; init; }
}

/// <summary>One logo tile; a partner without a logo shows its name and initials instead.</summary>
public sealed record AboutPartner(string Name, string? LogoUrl, string Initials);

/// <summary>One "Ways to support" card: icon, title, one line, and one link.</summary>
public sealed record AboutWayToSupport(
    string Title,
    string Text,
    string LinkLabel,
    string Url,
    string IconKey);
