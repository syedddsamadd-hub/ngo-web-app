using E_project.Helpers;
using E_project.Services;
using E_project.ViewModels.Home;
using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Controllers;

/// <summary>
/// The Home page (TASKS P6-01; ARCHITECTURE Sections 21 and 22). This task supplies the controller, the
/// ViewModel, and the queries; the Hero, Welcome, and section layouts are built by P6-02 to P6-07.
/// <para>
/// The page asks <see cref="IHomeService"/> for one snapshot and maps it to the shared component models,
/// building every destination from routing. The view therefore never queries, calculates a percentage, or
/// guesses a URL (ARCHITECTURE Section 4.1).
/// </para>
/// </summary>
public class HomeController : Controller
{
    /// <summary>The Cause Card clamps three lines, so no more description than this is sent.</summary>
    private const int CardDescriptionLength = 180;

    private readonly IHomeService _homeService;

    public HomeController(IHomeService homeService)
    {
        _homeService = homeService;
    }

    /// <summary>
    /// Renders the Home page. <paramref name="programmeCategory"/> is the requested programme category
    /// (the Home filter chips); an unknown or deactivated value means "all programmes" (ARCHITECTURE 22.3).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(
        string? programmeCategory = null,
        CancellationToken cancellationToken = default)
    {
        var data = await _homeService.GetPageAsync(programmeCategory, cancellationToken);

        var homeUrl = Url.Action(nameof(Index), "Home") ?? "/";
        var causesUrl = Url.Action("Index", "Cause") ?? "/Causes";
        var ngosUrl = Url.Action("Index", "Ngo") ?? "/NGOs";
        var programmesUrl = Url.Action("Index", "Program") ?? "/Programmes";

        // The What We Do pillars (DESIGN 4). The copy is static; the links are the Causes page filtered by
        // the category name, resolved here so the view never builds a route.
        var missionPillars = new List<HomeMissionPillarModel>
        {
            new(
                "Health care",
                "Help partner NGOs bring clinics, medicines and everyday check-ups to families who cannot afford care.",
                PillarUrl("Health Care"),
                "heart"),
            new(
                "Food and shelter",
                "Give children and families a safe place to live and a reliable meal every day.",
                PillarUrl("Children Welfare"),
                "meal"),
            new(
                "Education support",
                "Keep children in school with books, uniforms and the support they need to learn.",
                PillarUrl("Education"),
                "education")
        };

        // The chips are built here, like every other destination, so the view never guesses a route. The
        // selected chip is the category the service resolved, not the raw query value.
        var filters = new List<HomeProgrammeFilterModel>
        {
            new("All", null, homeUrl, data.SelectedProgrammeCategory is null)
        };

        filters.AddRange(data.ProgrammeCategories.Select(name => new HomeProgrammeFilterModel(
            name,
            name,
            Url.Action(nameof(Index), "Home", new { programmeCategory = name })
                ?? $"{homeUrl}?programmeCategory={Uri.EscapeDataString(name)}",
            string.Equals(name, data.SelectedProgrammeCategory, StringComparison.Ordinal))));

        var viewModel = new HomeViewModel
        {
            FeaturedCauses = data.FeaturedCauses
                .Select(cause => new CauseCardModel(
                    Title: cause.Name,
                    DetailsUrl: Url.Action("Details", "Cause", new { id = cause.Id })
                        ?? $"/Cause/Details/{cause.Id}",
                    DonateUrl: Url.Action("Create", "Donate", new { causeId = cause.Id })
                        ?? $"/Donate/Create?causeId={cause.Id}",
                    ImageUrl: cause.ImagePath,
                    ImageAlt: null,
                    CategoryName: cause.CategoryName,
                    Description: Shorten(cause.Description, CardDescriptionLength),
                    RaisedAmount: cause.RaisedAmount,
                    GoalAmount: cause.TargetAmount,
                    ProgressPercent: cause.ProgressPercent))
                .ToList(),

            PartnerNgos = data.PartnerNgos
                .Select(ngo => new NgoCardModel(
                    Name: ngo.Name,
                    DetailsUrl: Url.Action("Details", "Ngo", new { id = ngo.Id })
                        ?? $"/Ngo/Details/{ngo.Id}",
                    CoverImageUrl: ngo.CoverImagePath,
                    LogoImageUrl: ngo.LogoPath,
                    RegistrationNumber: ngo.RegistrationNumber,
                    City: ngo.City,
                    Province: ngo.Province,
                    Description: ngo.Description,
                    CauseCategories: ngo.Categories,
                    RaisedAmount: ngo.RaisedAmount,
                    CauseCount: ngo.CauseCount,
                    ProgrammeCount: ngo.ProgrammeCount))
                .ToList(),

            Programmes = data.Programmes
                .Select(programme => new ProgramTileModel(
                    Name: programme.Name,
                    Url: Url.Action("Details", "Program", new { id = programme.Id })
                        ?? $"/Program/Details/{programme.Id}",
                    ImageUrl: programme.ImagePath,
                    StatusText: programme.IsCompleted
                        ? "Completed"
                        : PakistanTime.FormatDate(programme.StartDate),
                    IsCompleted: programme.IsCompleted,
                    NgoName: null,
                    ImageAlt: null))
                .ToList(),

            ProgrammeFilters = filters,

            Testimonials = data.Testimonials
                .Select(testimonial => new TestimonialCardModel(
                    Quote: testimonial.Quote,
                    AuthorName: testimonial.AuthorName,
                    AuthorRole: testimonial.RoleOrOrganization,
                    AvatarImageUrl: testimonial.AvatarPath))
                .ToList(),

            PartnerLogos = data.PartnerLogos
                .Select(partner => new HomePartnerLogoModel(partner.Name, partner.LogoPath))
                .ToList(),

            // The Hero and Welcome destinations (DESIGN 4): Donate Now opens the Causes page, the start of
            // the donation flow; both Learn More actions open the About Us pages.
            CausesUrl = causesUrl,
            NgosUrl = ngosUrl,
            ProgrammesUrl = programmesUrl,
            MissionPillars = missionPillars,
            MissionBackgroundImageUrl = data.Media.MissionBackgroundImageUrl,
            AboutUrl = Url.Action("Index", "About") ?? "/About",
            WhatWeDoUrl = Url.Action("Index", "About", new { page = "what-we-do" })
                ?? "/About?page=what-we-do",

            // The Closing CTA is Home's last section (DESIGN 4). Its copy is approved and both buttons
            // open the Causes page, the start of the donation flow; the owner photo is optional, so a
            // missing file leaves the shared band's dark surface in place.
            ClosingCta = new CtaBandModel(
                "Your small help can change a life",
                "Pick a cause, choose an amount and donate in a few simple steps.",
                data.Media.ClosingCtaImageUrl,
                new[]
                {
                    new CtaBandAction("Donate Now", causesUrl, CtaBandActionStyle.Donate, "heart"),
                    new CtaBandAction("Explore causes", causesUrl, CtaBandActionStyle.Light)
                }),

            HeroPhotos = data.Media.HeroPhotos.Select(photo => photo.Url).ToList(),
            WelcomeMainImageUrl = data.Media.WelcomeMainImageUrl,
            WelcomeSecondaryImageUrl = data.Media.WelcomeSecondaryImageUrl,

            FundingGoalReachedPercent = data.FundingGoalReachedPercent,
            ProgrammesCompletedPercent = data.ProgrammesCompletedPercent
        };

        return View(viewModel);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    // The friendly system page (DESIGN 6.15). UseStatusCodePagesWithReExecute calls this with
    // ?statusCode=<code> for 4xx and 503 responses; the production exception handler re-executes the
    // same path and sets the exception feature, which means 500. A request without either falls back
    // to the 404 page. No technical detail is ever exposed.
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error(int? statusCode)
    {
        var isUnhandledException = HttpContext.Features.Get<IExceptionHandlerFeature>() is not null;

        // DESIGN 6.15: "The Admin area uses the same pages inside its own layout." The re-executed
        // path is the only clue left after the rewrite, so it is read from the status-code or the
        // exception feature, and the Admin area prefix decides which layout the view asks for.
        var originalPath = HttpContext.Features.Get<IStatusCodeReExecuteFeature>()?.OriginalPath
            ?? HttpContext.Features.Get<IExceptionHandlerFeature>()?.Path;

        ViewData["UseAdminLayout"] = originalPath is not null
            && originalPath.StartsWith("/Admin", StringComparison.OrdinalIgnoreCase);

        return View("Error", SystemPageModel.ForStatus(isUnhandledException ? 500 : statusCode ?? 404));
    }

    /// <summary>
    /// The Causes listing filtered by a category name (DESIGN 4's pillar links), with a plain fallback of
    /// the same shape so a missing route can never produce an invented path.
    /// </summary>
    private string PillarUrl(string categoryName) =>
        Url.Action("Index", "Cause", new { category = categoryName })
            ?? $"/Causes?category={Uri.EscapeDataString(categoryName)}";

    /// <summary>
    /// Shortens the card description at a word boundary, the same rule the Causes listing applies.
    /// </summary>
    private static string Shorten(string text, int maxLength)
    {
        var trimmed = text.Trim();

        if (trimmed.Length <= maxLength)
        {
            return trimmed;
        }

        var cut = trimmed.LastIndexOf(' ', maxLength - 1);

        if (cut < maxLength / 2)
        {
            cut = maxLength - 1;
        }

        return string.Concat(trimmed.AsSpan(0, cut).TrimEnd(), "\u2026");
    }
}
