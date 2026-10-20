using System.Globalization;
using E_project.Services;
using E_project.Services.Content;
using E_project.ViewModels.About;
using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Controllers;

/// <summary>
/// The About Us pages (TASKS P3-09; DESIGN Sections 6.1 and 6.13; PRD Section 7.2). The Read About Us
/// page and the six sub-pages share the seeded <c>ContentPage</c> rows: the title and subtitle come from
/// the page, and the body supplies the intro paragraphs. Team members, open positions, milestones, and
/// partners come from their own tables; every figure on the page is counted from the database.
/// <para>
/// The navbar and footer already link to <c>/About?page=&lt;slug&gt;</c> (P1-04, approved in MEMORY), and
/// <c>/About</c> without a page opens Read About Us. An unknown slug returns the page's own 404 state.
/// </para>
/// </summary>
public class AboutController : Controller
{
    private const string ReadAboutUsSlug = "read-about-us";

    /// <summary>The seven approved About pages in the navbar order (DESIGN 2.4 and 6.13).</summary>
    private static readonly (string Slug, string Title)[] ApprovedPages =
    {
        ("what-we-do", "What We Do"),
        ("our-mission", "Our Mission"),
        ("our-team", "Our Team"),
        ("career-with-us", "Career With Us"),
        ("our-achievements", "Our Achievements"),
        ("our-supporters", "Our Supporters"),
        (ReadAboutUsSlug, "Read About Us")
    };

    /// <summary>
    /// DESIGN 6.1's approved subtitle and Who We Are paragraphs. They are used only while the editable
    /// body is empty, so a seeded or edited page always wins.
    /// </summary>
    private static readonly string[] ApprovedWhoWeAreParagraphs =
    {
        "Give-AID brings multiple NGOs together on a single, transparent platform. Visitors can explore each organisation, follow its programmes and donate to the cause that matters most to them.",
        "Our partner NGOs run welfare programmes in health care, education, food and shelter, women's empowerment and elderly care. Every cause shows its target and progress, so supporters can see where their help goes."
    };

    /// <summary>
    /// Sub-page subtitles for a row whose summary is empty. The What We Do line is approved copy from
    /// DESIGN 6.1; the other five are placeholders until a document approves their wording (TASKS
    /// Section 4).
    /// </summary>
    private static readonly IReadOnlyDictionary<string, string> FallbackSummaries =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["what-we-do"] = "Welfare programmes from our partner NGOs, designed to meet real needs across communities.",
            ["our-mission"] = "The beliefs that guide our work and the future we want to help build.",
            ["our-team"] = "The people who look after partnerships, programmes, content, and supporter care.",
            ["career-with-us"] = "Work with us on a platform that connects supporters with welfare programmes.",
            ["our-achievements"] = "The milestones we have reached together with our partner NGOs and supporters.",
            ["our-supporters"] = "The partners and people who help keep the platform and its programmes visible."
        };

    /// <summary>The approved CTA band copy used at the end of every About page (DESIGN 6.1, Section 4).</summary>
    private const string CtaHeading = "Join Our Mission";

    private const string CtaText =
        "Every contribution, however small, helps someone take a step forward. Together we can build a community where compassion reaches everyone.";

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
            Subtitle = string.IsNullOrWhiteSpace(content.Summary)
                ? "One place to discover partner NGOs, support the causes you care about, and see the difference your giving makes."
                : content.Summary.Trim(),
            Paragraphs = content.Paragraphs.Count > 0
                ? content.Paragraphs
                : ApprovedWhoWeAreParagraphs,
            Stats = ToStatModels(stats),
            DonateUrl = DonateUrl(),
            Cta = BuildCta()
        };

        return View("Index", viewModel);
    }

    private async Task<IActionResult> WhatWeDoAsync(
        ContentPageContent content,
        CancellationToken cancellationToken)
    {
        var page = BuildHeader(content);

        return View("WhatWeDo", new AboutWhatWeDoViewModel
        {
            Page = page,
            Paragraphs = content.Paragraphs,
            ProgrammesUrl = Url.Action("Index", "Program") ?? "/Programmes",
            Cta = BuildCta()
        });
    }

    private IActionResult Mission(ContentPageContent content)
    {
        return View("OurMission", new AboutMissionViewModel
        {
            Page = BuildHeader(content),
            Paragraphs = content.Paragraphs,
            Cta = BuildCta()
        });
    }

    private async Task<IActionResult> TeamAsync(
        ContentPageContent content,
        CancellationToken cancellationToken)
    {
        var members = await _contentService.GetTeamAsync(cancellationToken);

        var groups = members
            .GroupBy(member => member.GroupName.Trim(), StringComparer.Ordinal)
            .Select(group => new AboutTeamGroup(
                group.Key,
                group.Select(member => new AboutTeamMember(
                    member.Name,
                    member.Role,
                    member.Bio,
                    member.PhotoUrl,
                    member.Initials)).ToList()))
            .ToList();

        return View("OurTeam", new AboutTeamViewModel
        {
            Page = BuildHeader(content),
            Paragraphs = content.Paragraphs,
            Groups = groups,
            Cta = BuildCta()
        });
    }

    private async Task<IActionResult> CareerAsync(
        ContentPageContent content,
        CancellationToken cancellationToken)
    {
        var positions = await _contentService.GetOpenPositionsAsync(cancellationToken);
        var contactUrl = Url.Action("Index", "Contact") ?? "/Contact";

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
                    // DESIGN 6.13: the Apply link opens the Contact page with the subject pre-filled.
                    // The Contact page itself is P3-12, so this route is provisional until it lands.
                    $"{contactUrl}?subject={Uri.EscapeDataString($"Application for {position.Title}")}"))
                .ToList(),
            ContactUrl = contactUrl,
            Cta = BuildCta()
        });
    }

    private async Task<IActionResult> AchievementsAsync(
        ContentPageContent content,
        CancellationToken cancellationToken)
    {
        var stats = await _contentService.GetStatsAsync(cancellationToken);
        var milestones = await _contentService.GetMilestonesAsync(cancellationToken);

        return View("OurAchievements", new AboutAchievementsViewModel
        {
            Page = BuildHeader(content),
            Paragraphs = content.Paragraphs,
            Stats = ToStatModels(stats),
            Milestones = milestones
                .Select(milestone => new AboutMilestone(
                    milestone.Year,
                    milestone.Title,
                    milestone.Description))
                .ToList(),
            Cta = BuildCta()
        });
    }

    private async Task<IActionResult> SupportersAsync(
        ContentPageContent content,
        CancellationToken cancellationToken)
    {
        var partners = await _contentService.GetPartnersAsync(cancellationToken);

        return View("OurSupporters", new AboutSupportersViewModel
        {
            Page = BuildHeader(content),
            Paragraphs = content.Paragraphs,
            Partners = partners
                .Select(partner => new AboutPartner(
                    partner.Name,
                    partner.LogoUrl,
                    Initials(partner.Name)))
                .ToList(),
            PartnersUrl = Url.Action("Index", "Partner") ?? "/Partner",
            BecomeSupporterUrl = Url.Action("Index", "Cause") ?? "/Causes",
            Cta = BuildCta()
        });
    }

    /// <summary>The shared header: breadcrumb, heading, subtitle, and the seven About links.</summary>
    private AboutPageHeader BuildHeader(ContentPageContent content)
    {
        var fallbackTitle = ApprovedPages
            .First(item => item.Slug == content.Slug)
            .Title;

        var title = string.IsNullOrWhiteSpace(content.Title)
            ? fallbackTitle
            : content.Title.Trim();

        var subtitle = string.IsNullOrWhiteSpace(content.Summary)
            ? FallbackSummaries.GetValueOrDefault(content.Slug)
            : content.Summary.Trim();

        var nav = ApprovedPages
            .Select(item => new AboutNavItem(
                item.Title,
                Url.Action(nameof(Index), "About", new { page = item.Slug })
                    ?? $"/About?page={item.Slug}",
                item.Slug == content.Slug))
            .ToList();

        return new AboutPageHeader
        {
            Slug = content.Slug,
            Header = new PageHeaderModel(
                title,
                subtitle,
                new[]
                {
                    new BreadcrumbItem("Home", Url.Action("Index", "Home") ?? "/"),
                    new BreadcrumbItem("About Us", Url.Action(nameof(Index), "About") ?? "/About"),
                    new BreadcrumbItem(title)
                }),
            Nav = nav
        };
    }

    private CtaBandModel BuildCta() => new(
        CtaHeading,
        CtaText,
        Actions: new[]
        {
            new CtaBandAction("Donate Now", DonateUrl(), CtaBandActionStyle.Donate, "heart")
        });

    private string DonateUrl() => Url.Action("Create", "Donate") ?? "/Donate/Create";

    private static IReadOnlyList<AboutStatModel> ToStatModels(AboutStats stats) => new[]
    {
        new AboutStatModel("Partner NGOs", Format(stats.PartnerNgos)),
        new AboutStatModel("Active Causes", Format(stats.ActiveCauses)),
        new AboutStatModel("Programmes", Format(stats.Programmes)),
        new AboutStatModel("Members", Format(stats.Members))
    };

    private static string Format(int value) => value.ToString("N0", CultureInfo.InvariantCulture);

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
