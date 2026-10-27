using System.Globalization;
using E_project.Helpers;
using E_project.Services;
using E_project.Services.Content;
using E_project.ViewModels.About;
using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Controllers;

/// <summary>
/// The About Us pages (TASKS P3-09; DESIGN Sections 6.1 and 9.1; PRD Section 7.2), now following the
/// owner-approved separate page designs in <c>about-subpages-design.md</c>: every page has its own
/// layout, the shared About sub-navigation is gone, and navigation to these pages stays in the navbar
/// About Us panel and the footer About Us column.
/// <para>
/// The navbar and footer link to <c>/About?page=&lt;slug&gt;</c>, and <c>/About</c> without a page opens
/// Read About Us. Each page's <c>h1</c> and subtitle come from its <c>ContentPage</c> Title and Summary;
/// every dynamic list comes from an existing table and shows an approved empty state when it is empty.
/// </para>
/// </summary>
public class AboutController : Controller
{
    private const string ReadAboutUsSlug = "read-about-us";

    /// <summary>The seven approved About pages in the navbar order (DESIGN 2.4).</summary>
    private static readonly (string Slug, string Title)[] ApprovedPages =
    {
        ("what-we-do", "What We Do"),
        ("our-mission", "Our Mission"),
        ("our-team", "Our Team"),
        ("career-with-us", "Career With Us"),
        ("our-achievements", "Our Achievements"),
        ("our-supporters", "Our Supporters"),
        (ReadAboutUsSlug, "About Give-AID")
    };

    /// <summary>
    /// DESIGN 6.1's approved Who We Are paragraphs. They are used only while the editable body is
    /// empty, so a seeded or edited page always wins.
    /// </summary>
    private static readonly string[] ApprovedWhoWeAreParagraphs =
    {
        "Give-AID brings multiple NGOs together on a single, transparent platform. Visitors can explore each organisation, follow its programmes and donate to the cause that matters most to them.",
        "Our partner NGOs run welfare programmes in health care, education, food and shelter, women's empowerment and elderly care. Every cause shows its target and progress, so supporters can see where their help goes."
    };

    /// <summary>
    /// Sub-page subtitles for a row whose summary is empty. The wording is the approved summary from
    /// <c>about-subpages-design.md</c> Section 0, used only when the stored row has no text.
    /// </summary>
    private static readonly IReadOnlyDictionary<string, string> FallbackSummaries =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["what-we-do"] = "Welfare programmes from our partner NGOs, designed to meet real needs across communities.",
            ["our-mission"] = "Making giving simple, transparent and meaningful.",
            ["our-team"] = "The people behind Give-AID.",
            ["career-with-us"] = "Join a team that cares about social good.",
            ["our-achievements"] = "Milestones and impact so far.",
            ["our-supporters"] = "People and partners who help.",
            [ReadAboutUsSlug] = "One place to discover partner NGOs, support the causes you care about, and see the difference your giving makes."
        };

    private readonly IContentService _contentService;

    public AboutController(IContentService contentService)
    {
        _contentService = contentService;
    }

    /// <summary>
    /// Opens one of the seven About pages. <c>/About</c> opens Read About Us; any other slug outside the
    /// approved seven returns the About not-found state with HTTP 404.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(
        string? page,
        CancellationToken cancellationToken = default)
    {
        var slug = NormalizeSlug(page);
        if (slug is null || !ApprovedPages.Any(item => item.Slug == slug))
        {
            return AboutNotFound();
        }

        var content = await _contentService.GetPageAsync(slug, cancellationToken);
        if (content is null)
        {
            return AboutNotFound();
        }

        // DESIGN 6.1 keeps "About Us | Give-AID" for the Read page; every other page is "{Page} | Give-AID"
        // and the shared layout appends the suffix.
        ViewData["Title"] = slug == ReadAboutUsSlug ? "About Us" : content.Title;

        return slug switch
        {
            ReadAboutUsSlug => await ReadAboutUsAsync(content, cancellationToken),
            "what-we-do" => await WhatWeDoAsync(content, cancellationToken),
            "our-mission" => Mission(content),
            "our-team" => await TeamAsync(content, cancellationToken),
            "career-with-us" => await CareerAsync(content, cancellationToken),
            "our-achievements" => await AchievementsAsync(content, cancellationToken),
            "our-supporters" => await SupportersAsync(content, cancellationToken),
            _ => AboutNotFound()
        };
    }

    private async Task<IActionResult> ReadAboutUsAsync(
        ContentPageContent content,
        CancellationToken cancellationToken)
    {
        var stats = await _contentService.GetStatsAsync(cancellationToken);

        var viewModel = new AboutIndexViewModel
        {
            Subtitle = Subtitle(content),
            Paragraphs = content.Paragraphs.Count > 0
                ? content.Paragraphs
                : ApprovedWhoWeAreParagraphs,
            Stats = ToStatModels(stats),
            DonateUrl = DonateUrl(),
            ExploreCards = new[]
            {
                new AboutLinkCard(
                    "What We Do",
                    "See our focus areas and how Give-AID works.",
                    AboutPageUrl("what-we-do"),
                    "focus"),
                new AboutLinkCard(
                    "Our Mission",
                    "Read what we stand for and the promises we keep.",
                    AboutPageUrl("our-mission"),
                    "mission"),
                new AboutLinkCard(
                    "Our Team",
                    "Meet the people behind Give-AID.",
                    AboutPageUrl("our-team"),
                    "team")
            },
            Cta = BuildCta(
                "Join Our Mission",
                "Every contribution, however small, helps someone take a step forward. Together we can build a community where compassion reaches everyone.",
                new CtaBandAction("Donate Now", DonateUrl(), CtaBandActionStyle.Donate, "heart"))
        };

        return View("Index", viewModel);
    }

    private async Task<IActionResult> WhatWeDoAsync(
        ContentPageContent content,
        CancellationToken cancellationToken)
    {
        var causesUrl = CausesUrl();
        var programmes = await _contentService.GetUpcomingProgrammesAsync(3, cancellationToken);

        return View("WhatWeDo", new AboutWhatWeDoViewModel
        {
            Page = BuildHeader(content),

            // about-subpages-design.md Section 1: the stored body is the intro; when it is empty the
            // approved summary carries the page instead of leaving a blank column.
            Paragraphs = content.Paragraphs,
            FocusAreas = BuildFocusAreas(causesUrl),
            Programmes = programmes
                .Select(programme => new ProgramCardModel(
                    Title: programme.Name,
                    Url: ProgramDetailsUrl(programme.Id),
                    IsCompleted: false,
                    ImageUrl: programme.ImagePath,
                    CategoryName: programme.CategoryName,
                    NgoName: programme.NgoName,
                    DateRangeText: DateRange(programme.StartDate, programme.EndDate),
                    Location: programme.Location,
                    Description: programme.Overview,
                    ImageAlt: null))
                .ToList(),
            ProgrammesUrl = ProgrammesUrl(),
            Cta = BuildCta(
                "Ready to make a difference?",
                "Pick a cause and donate in a few simple steps.",
                new CtaBandAction("Donate Now", DonateUrl(), CtaBandActionStyle.Donate, "heart"),
                new CtaBandAction("Explore causes", causesUrl, CtaBandActionStyle.Light))
        });
    }

    private IActionResult Mission(ContentPageContent content)
    {
        return View("OurMission", new AboutMissionViewModel
        {
            Page = BuildHeader(content),
            Paragraphs = content.Paragraphs,
            Cta = BuildCta(
                "Share our mission",
                "Support a cause or invite a friend to join Give-AID.",
                new CtaBandAction("Donate Now", DonateUrl(), CtaBandActionStyle.Donate, "heart"),
                new CtaBandAction("Meet our team", AboutPageUrl("our-team"), CtaBandActionStyle.Light))
        });
    }

    private async Task<IActionResult> TeamAsync(
        ContentPageContent content,
        CancellationToken cancellationToken)
    {
        var members = await _contentService.GetTeamAsync(cancellationToken);

        // about-subpages-design.md Section 3: "Leadership" is the featured group; every other group keeps
        // its own name and the Admin's display order.
        var leadership = members
            .Where(member => string.Equals(member.GroupName.Trim(), "Leadership", StringComparison.OrdinalIgnoreCase))
            .Select(ToTeamMember)
            .ToList();

        var groups = members
            .Where(member => !string.Equals(member.GroupName.Trim(), "Leadership", StringComparison.OrdinalIgnoreCase))
            .GroupBy(member => member.GroupName.Trim(), StringComparer.Ordinal)
            .Select(group => new AboutTeamGroup(
                group.Key,
                group.Select(ToTeamMember).ToList()))
            .ToList();

        return View("OurTeam", new AboutTeamViewModel
        {
            Page = BuildHeader(content),
            Paragraphs = content.Paragraphs,
            Leadership = leadership,
            Groups = groups,
            CareerUrl = AboutPageUrl("career-with-us")
        });
    }

    private async Task<IActionResult> CareerAsync(
        ContentPageContent content,
        CancellationToken cancellationToken)
    {
        var positions = await _contentService.GetOpenPositionsAsync(cancellationToken);
        var contactUrl = ContactUrl();

        return View("CareerWithUs", new AboutCareerViewModel
        {
            Page = BuildHeader(content),
            Paragraphs = content.Paragraphs,
            Positions = positions
                .Select(position => new AboutPosition(
                    position.Title,
                    position.EmploymentType,
                    position.Location,
                    position.Summary,
                    $"{contactUrl}?subject={Uri.EscapeDataString($"Application for {position.Title}")}"))
                .ToList(),
            ContactUrl = contactUrl,
            Cta = BuildCta(
                "Not seeing the right role?",
                "Introduce yourself. We would love to hear from you.",
                new CtaBandAction("Contact us", contactUrl, CtaBandActionStyle.Light))
        });
    }

    private async Task<IActionResult> AchievementsAsync(
        ContentPageContent content,
        CancellationToken cancellationToken)
    {
        var stats = await _contentService.GetStatsAsync(cancellationToken);
        var milestones = await _contentService.GetMilestonesAsync(cancellationToken);
        var stories = await _contentService.GetLatestStoriesAsync(3, cancellationToken);

        return View("OurAchievements", new AboutAchievementsViewModel
        {
            Page = BuildHeader(content),
            Paragraphs = content.Paragraphs,
            Stats = ToStatModels(stats),
            Years = milestones
                .GroupBy(milestone => milestone.Year)
                .Select(group => new AboutMilestoneYear(
                    group.Key,
                    group.Select(milestone => new AboutMilestone(
                        milestone.Title,
                        milestone.Description)).ToList()))
                .ToList(),
            Stories = stories
                .Select(story => new StoryCardModel(
                    Title: story.Title,
                    Url: StoryUrl(story.Id),
                    ImageUrl: story.ImagePath,
                    ImageAlt: null,
                    NgoName: story.NgoName,
                    MonthYear: story.EventDate.ToString("MMMM yyyy", CultureInfo.InvariantCulture),
                    Description: story.ShortDescription,
                    DisclosureIsPublic: true))
                .ToList(),
            GalleryUrl = GalleryUrl(),
            Cta = BuildCta(
                "Be part of the next milestone",
                "Every contribution helps us reach more people.",
                new CtaBandAction("Donate Now", DonateUrl(), CtaBandActionStyle.Donate, "heart"),
                new CtaBandAction("Explore programmes", ProgrammesUrl(), CtaBandActionStyle.Light))
        });
    }

    private async Task<IActionResult> SupportersAsync(
        ContentPageContent content,
        CancellationToken cancellationToken)
    {
        var partners = await _contentService.GetPartnersAsync(cancellationToken);
        var testimonials = await _contentService.GetTestimonialsAsync(3, cancellationToken);
        var partnersUrl = PartnersUrl();

        return View("OurSupporters", new AboutSupportersViewModel
        {
            Page = BuildHeader(content),
            Paragraphs = content.Paragraphs,
            Testimonials = testimonials
                .Select(testimonial => new TestimonialCardModel(
                    testimonial.Quote,
                    testimonial.AuthorName,
                    testimonial.RoleOrOrganization,
                    testimonial.AvatarPath))
                .ToList(),
            Partners = partners
                .Select(partner => new AboutPartner(
                    partner.Name,
                    partner.LogoUrl,
                    Initials(partner.Name)))
                .ToList(),
            PartnersUrl = partnersUrl,
            Ways = new[]
            {
                new AboutWayToSupport(
                    "Donate",
                    "Choose a cause and give in a few simple steps.",
                    "Browse causes",
                    CausesUrl(),
                    "heart"),
                new AboutWayToSupport(
                    "Join a programme",
                    "Show interest in an upcoming programme near you.",
                    "View programmes",
                    ProgrammesUrl(),
                    "programme"),
                new AboutWayToSupport(
                    "Spread the word",
                    "Invite a friend to join Give-AID.",
                    "Invite a friend",
                    InviteUrl(),
                    "invite")
            },
            Cta = BuildCta(
                "Thank you for standing with us",
                "Your support helps our partner NGOs reach more people.",
                new CtaBandAction("Donate Now", DonateUrl(), CtaBandActionStyle.Donate, "heart"))
        });
    }

    /// <summary>The shared inner page header (DESIGN 9.1): breadcrumb, heading, and subtitle.</summary>
    private PageHeaderModel BuildHeader(ContentPageContent content)
    {
        var fallbackTitle = ApprovedPages
            .First(item => item.Slug == content.Slug)
            .Title;

        var title = string.IsNullOrWhiteSpace(content.Title)
            ? fallbackTitle
            : content.Title.Trim();

        return new PageHeaderModel(
            title,
            Subtitle(content),
            new[]
            {
                new BreadcrumbItem("Home", Url.Action("Index", "Home") ?? "/"),
                new BreadcrumbItem("About Us", AboutPageUrl(ReadAboutUsSlug)),
                new BreadcrumbItem(title)
            });
    }

    private static string Subtitle(ContentPageContent content) =>
        string.IsNullOrWhiteSpace(content.Summary)
            ? FallbackSummaries.GetValueOrDefault(content.Slug) ?? string.Empty
            : content.Summary.Trim();

    private static CtaBandModel BuildCta(string heading, string? text, params CtaBandAction[] actions) =>
        new(heading, text, Actions: actions);

    /// <summary>
    /// The six approved focus areas (about-subpages-design.md Section 1). Each card links to the Causes
    /// page filtered to that cause category name.
    /// </summary>
    private static IReadOnlyList<AboutFocusArea> BuildFocusAreas(string causesUrl) => new[]
    {
        new AboutFocusArea(
            "Children Welfare",
            "Food, shelter and care for children who need it most, delivered through our partner NGOs.",
            new[] { "Food and shelter", "Back-to-school drive", "Special education support" },
            "children",
            $"{causesUrl}?category={Uri.EscapeDataString("Children Welfare")}"),
        new AboutFocusArea(
            "Education",
            "Scholarships, school supplies and skills training that help students stay in school and find work.",
            new[] { "Scholarships", "School supplies", "Digital skills bootcamp" },
            "education",
            $"{causesUrl}?category={Uri.EscapeDataString("Education")}"),
        new AboutFocusArea(
            "Health Care",
            "Free medical camps and treatment support for families who cannot afford care.",
            new[] { "Medical camps", "Mobility aids", "Eye care" },
            "health",
            $"{causesUrl}?category={Uri.EscapeDataString("Health Care")}"),
        new AboutFocusArea(
            "Women Empowerment",
            "Skills training and starter grants that help women earn and support their families.",
            new[] { "Skills training", "Starter grants", "Skills fair" },
            "women",
            $"{causesUrl}?category={Uri.EscapeDataString("Women Empowerment")}"),
        new AboutFocusArea(
            "Elderly Care",
            "Care-home support, health checkups and warm essentials for elderly citizens.",
            new[] { "Care homes", "Winter warmth", "Eye care for seniors" },
            "elderly",
            $"{causesUrl}?category={Uri.EscapeDataString("Elderly Care")}"),
        new AboutFocusArea(
            "Youth Development",
            "Digital skills and recognition programmes that prepare young people for work.",
            new[] { "Digital skills bootcamp", "Scholarship awards" },
            "youth",
            $"{causesUrl}?category={Uri.EscapeDataString("Youth Development")}")
    };

    private static AboutTeamMember ToTeamMember(TeamMemberItem member) => new(
        member.Name,
        member.Role,
        member.Bio,
        member.PhotoUrl,
        member.Initials);

    private static IReadOnlyList<AboutStatModel> ToStatModels(AboutStats stats) => new[]
    {
        new AboutStatModel("Partner NGOs", Format(stats.PartnerNgos)),
        new AboutStatModel("Active causes", Format(stats.ActiveCauses)),
        new AboutStatModel("Programmes", Format(stats.Programmes)),
        new AboutStatModel("Members", Format(stats.Members))
    };

    private static string Format(int value) => value.ToString("N0", CultureInfo.InvariantCulture);

    /// <summary>The programme date range in the approved "12 Mar 2026" format (TASKS P0-09).</summary>
    private static string DateRange(DateOnly start, DateOnly? end)
    {
        var startText = PakistanTime.FormatDate(start);

        if (end is not { } endDate || endDate == start)
        {
            return startText;
        }

        return $"{startText} - {PakistanTime.FormatDate(endDate)}";
    }

    private string DonateUrl() => Url.Action("Create", "Donate") ?? "/Donate/Create";

    private string CausesUrl() => Url.Action("Index", "Cause") ?? "/Causes";

    private string ProgrammesUrl() => Url.Action("Index", "Program") ?? "/Programmes";

    private string ProgramDetailsUrl(int id) =>
        Url.Action("Details", "Program", new { id }) ?? $"/Program/Details/{id}";

    private string GalleryUrl() => Url.Action("Index", "Gallery") ?? "/Gallery";

    private string StoryUrl(int id) =>
        Url.Action("Details", "Gallery", new { id }) ?? $"/Gallery/Details/{id}";

    private string PartnersUrl() => Url.Action("Index", "Partner") ?? "/Partner";

    private string ContactUrl() => Url.Action("Index", "Contact") ?? "/Contact";

    private string AboutPageUrl(string slug) =>
        Url.Action(nameof(Index), "About", new { page = slug }) ?? $"/About?page={slug}";

    /// <summary>
    /// The rounded "Spread the word" destination (about-subpages-design.md Section 6): Invite Friends when
    /// signed in, Register when not.
    /// </summary>
    private string InviteUrl() => User.Identity?.IsAuthenticated == true
        ? Url.Action("Index", "Invitation") ?? "/Invitation"
        : Url.Action("Register", "Account") ?? "/Account/Register";

    private static string NormalizeSlug(string? page)
    {
        if (string.IsNullOrWhiteSpace(page))
        {
            return ReadAboutUsSlug;
        }

        return page.Trim().ToLowerInvariant();
    }

    private static string Initials(string name)
    {
        var parts = name
            .Split(' ', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

        return parts.Length switch
        {
            0 => string.Empty,
            1 => parts[0][..1].ToUpperInvariant(),
            _ => string.Concat(parts[0][..1], parts[^1][..1]).ToUpperInvariant()
        };
    }

    private ViewResult AboutNotFound()
    {
        Response.StatusCode = StatusCodes.Status404NotFound;
        ViewData["Title"] = "This About page could not be found";

        return View("NotFound");
    }
}
