using E_project.Helpers;
using E_project.Models;
using E_project.Services;
using E_project.Services.Programs;
using E_project.ViewModels.Programs;
using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Controllers;

/// <summary>
/// The public Programmes listing (DESIGN 6.8; ARCHITECTURE Sections 22.3 and 27). It is a GET with the
/// status, category, NGO, search, sort, and page values in the query string, and the whole page works
/// without JavaScript. The approved public URL is <c>/Programmes</c>.
/// </summary>
public class ProgramController : Controller
{
    /// <summary>ARCHITECTURE Section 29 caps a search term at 100 characters and requires at least 2.</summary>
    private const int MaxSearchLength = 100;

    /// <summary>The approved one-line descriptions of the three area tiles (DESIGN 6.8).</summary>
    private static readonly IReadOnlyDictionary<string, string> AreaTaglines =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [ProgramAreas.Education] = "Learning and skills for every child.",
            [ProgramAreas.HealthCare] = "Medical camps and care for families.",
            [ProgramAreas.SpeciallyChallengedChildren] = "Support for children with special needs."
        };

    private readonly IProgramService _programService;
    private readonly IProgramInterestService _programInterestService;
    private readonly UserManager<ApplicationUser> _userManager;

    public ProgramController(
        IProgramService programService,
        IProgramInterestService programInterestService,
        UserManager<ApplicationUser> userManager)
    {
        _programService = programService;
        _programInterestService = programInterestService;
        _userManager = userManager;
    }

    /// <summary>
    /// Lists the active programmes of active NGOs with the status, category, NGO, search, sort, and page
    /// values (DESIGN 6.8; ARCHITECTURE 27: <c>status</c>, <c>category</c>, <c>ngo</c>, <c>q</c>,
    /// <c>sort</c>, <c>page</c>). Upcoming is the default, and the page holds eight programmes.
    /// </summary>
    [HttpGet]
    [Route("Programmes")]
    public async Task<IActionResult> Index(
        string? status,
        string? category,
        int? ngo,
        string? q,
        string? sort,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var search = NormalizeSearch(q);
        var statusValue = ProgramStatusValues.Parse(status);
        var sortOrder = ProgramSortValues.Parse(sort);
        var ngoId = ngo is > 0 ? ngo : null;

        var listing = await _programService.GetListingAsync(
            new ProgramQuery(category, ngoId, search, statusValue, sortOrder, page),
            cancellationToken);

        // Every destination is built here from routing, so the view never guesses a URL. Nulls are omitted
        // from the query string, the default status and sort are not written, and page 1 is implicit.
        string UrlFor(
            string? categoryName,
            int? selectedNgoId,
            string? term,
            ProgramStatus selectedStatus,
            ProgramSort selectedSort,
            int? pageNumber) =>
            BuildUrl(categoryName, selectedNgoId, term, selectedStatus, selectedSort, pageNumber);

        var areas = listing.Areas
            .Select(area => new ProgramAreaTileModel(
                area.Name,
                AreaTaglines.TryGetValue(area.Name, out var tagline) ? tagline : string.Empty,
                area.Count,
                UrlFor(area.Name, listing.SelectedNgoId, search, statusValue, sortOrder, null),
                string.Equals(area.Name, listing.SelectedCategory, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        var statusOptions = new[]
        {
            ProgramStatus.Upcoming,
            ProgramStatus.Completed,
            ProgramStatus.All
        }
            .Select(value => new ProgramStatusOption(
                ProgramStatusValues.ToLabel(value),
                UrlFor(listing.SelectedCategory, listing.SelectedNgoId, search, value, sortOrder, null),
                value == statusValue))
            .ToList();

        var hasFilters = listing.SelectedCategory is not null
            || listing.SelectedNgoId is not null
            || search is not null;

        var cards = listing.Programs.Items
            .Select(programme => new ProgramCardModel(
                Title: programme.Name,
                Url: Url.Action("Details", "Program", new { id = programme.Id })
                    ?? $"/Program/Details/{programme.Id}",
                IsCompleted: programme.IsCompleted,
                ImageUrl: programme.ImagePath,
                CategoryName: programme.CategoryName,
                NgoName: programme.NgoName,
                DateRangeText: DateRange(programme.StartDate, programme.EndDate),
                Location: programme.Location,
                Description: programme.Overview,
                ImageAlt: null))
            .ToList();

        var causesUrl = Url.Action("Index", "Cause") ?? "/Causes";

        var viewModel = new ProgramListViewModel
        {
            Header = new PageHeaderModel(
                "Our Programmes",
                "Education, health care and welfare programmes run by our partner NGOs. See what is coming up and what we have already done.",
                new[]
                {
                    new BreadcrumbItem("Home", Url.Action("Index", "Home")),
                    new BreadcrumbItem("Programmes")
                }),

            Areas = areas,

            StatusOptions = statusOptions,

            Filters = new FilterBarModel(
                actionUrl: Url.Action(nameof(Index), "Program") ?? "/Programmes",
                selects: new[]
                {
                    new FilterSelect(
                        "category",
                        "Category",
                        listing.Categories
                            .Select(name => new FilterOption(name, name))
                            .Prepend(new FilterOption(string.Empty, "All categories"))
                            .ToList(),
                        listing.SelectedCategory ?? string.Empty),
                    new FilterSelect(
                        "ngo",
                        "NGO",
                        listing.Ngos
                            .Select(ngoOption => new FilterOption(
                                ngoOption.Id.ToString(),
                                ngoOption.Name))
                            .Prepend(new FilterOption(string.Empty, "All NGOs"))
                            .ToList(),
                        listing.SelectedNgoId?.ToString() ?? string.Empty),
                    new FilterSelect(
                        "sort",
                        "Sort by",
                        new[]
                        {
                            new FilterOption(
                                ProgramSortValues.Soonest,
                                ProgramSortValues.ToLabel(ProgramSort.Soonest)),
                            new FilterOption(
                                ProgramSortValues.Newest,
                                ProgramSortValues.ToLabel(ProgramSort.Newest))
                        },
                        ProgramSortValues.ToValue(sortOrder))
                },
                searchName: "q",
                searchValue: search,
                searchLabel: "Search programmes",
                searchPlaceholder: "Search programmes",
                clearUrl: hasFilters
                    ? UrlFor(null, null, null, statusValue, sortOrder, null)
                    : null,
                activeFilters: BuildChips(listing, search, statusValue, sortOrder, UrlFor),
                // The status control sits above the form, so its value travels as a hidden input.
                hiddenFields: statusValue == ProgramStatusValues.Default
                    ? null
                    : new[] { new FilterHiddenField("status", ProgramStatusValues.ToValue(statusValue)) }),

            Programs = cards,

            Pagination = new PaginationModel(
                listing.Programs.Page,
                listing.Programs.TotalPages,
                pageNumber => UrlFor(
                    listing.SelectedCategory,
                    listing.SelectedNgoId,
                    search,
                    statusValue,
                    sortOrder,
                    pageNumber)),

            EmptyState = listing.Programs.TotalCount == 0
                ? new EmptyStateModel(
                    "No programmes found",
                    "Try another category or view completed programmes.",
                    "programme")
                : null,

            Cta = new CtaBandModel(
                "Your small help can change a life",
                "Pick a cause, choose an amount and donate in a few simple steps.",
                Actions: new[]
                {
                    new CtaBandAction("Donate Now", causesUrl, CtaBandActionStyle.Donate, "heart"),
                    new CtaBandAction("Explore causes", causesUrl, CtaBandActionStyle.Light, "chevron")
                })
        };

        return View(viewModel);
    }

    /// <summary>
    /// One programme with its goals, activities, photos, key facts, the participation card, and the
    /// other programmes of the same NGO (DESIGN 6.9; ARCHITECTURE Section 27). A missing, deactivated,
    /// or inactive-NGO programme answers with the page's own 404 state so the visitor sees "Programme
    /// not found" and the way back to the listing.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken = default)
    {
        var details = await _programService.GetDetailsAsync(id, cancellationToken);

        if (details is null)
        {
            return ProgrammeNotFound();
        }

        var userId = _userManager.GetUserId(User);
        var interest = userId is null
            ? null
            : await _programInterestService.GetForUserAsync(id, userId, cancellationToken);

        // DESIGN 6.9's four states, computed on the server: an ended programme wins over everything,
        // then an active interest, then the guest case, and otherwise the action is offered.
        var interestState = details.IsCompleted
            ? ProgramInterestCardState.Ended
            : interest is { Status: ProgramInterestStatus.Active }
                ? ProgramInterestCardState.Sent
                : userId is null
                    ? ProgramInterestCardState.Guest
                    : ProgramInterestCardState.Eligible;

        var detailsUrl = Url.Action(nameof(Details), "Program", new { id })
            ?? $"/Program/Details/{id}";

        var photos = details.Photos
            .Select(photo => new ProgramPhotoModel(
                photo.Id,
                photo.Title,
                photo.ImagePath,
                Url.Action("Details", "Gallery", new { id = photo.Id })
                    ?? $"/Gallery/Details/{photo.Id}"))
            .ToList();

        var morePrograms = details.MorePrograms
            .Select(programme => new ProgramCardModel(
                Title: programme.Name,
                Url: Url.Action(nameof(Details), "Program", new { id = programme.Id })
                    ?? $"/Program/Details/{programme.Id}",
                IsCompleted: programme.IsCompleted,
                ImageUrl: programme.ImagePath,
                CategoryName: programme.CategoryName,
                NgoName: programme.NgoName,
                DateRangeText: DateRange(programme.StartDate, programme.EndDate),
                Location: programme.Location,
                Description: programme.Overview,
                ImageAlt: null))
            .ToList();

        var viewModel = new ProgramDetailsViewModel
        {
            ProgrammeId = details.Id,
            Name = details.Name,
            Breadcrumbs = new[]
            {
                new BreadcrumbItem("Home", Url.Action("Index", "Home")),
                new BreadcrumbItem("Programmes", Url.Action(nameof(Index), "Program")),
                new BreadcrumbItem(details.Name)
            },
            CategoryName = details.CategoryName,
            IsCompleted = details.IsCompleted,
            NgoName = details.NgoName,
            NgoUrl = Url.Action("Details", "Ngo", new { id = details.NgoId })
                ?? $"/Ngo/Details/{details.NgoId}",
            NgoLogoUrl = details.NgoLogoPath,
            ImageUrl = details.ImagePath,
            Overview = details.Overview,
            Goals = details.Goals,
            WhoItHelps = details.WhoItHelps,
            Activities = details.Activities,
            DateRangeText = DateRange(details.StartDate, details.EndDate),
            Location = details.Location,
            Photos = photos,
            MorePrograms = morePrograms,
            InterestState = interestState,
            LoginUrl = Url.Action("Login", "Account", new { returnUrl = detailsUrl })
                ?? $"/Account/Login?returnUrl={Uri.EscapeDataString(detailsUrl)}",
            MyProgramsUrl = Url.Action("Programs", "MyAccount") ?? "/MyAccount/Programs",
            GalleryUrl = Url.Action("Index", "Gallery") ?? "/Gallery",
            RaiseQueryUrl = HelpQueryUrl(),
            InterestSentOnText = interestState == ProgramInterestCardState.Sent && interest is not null
                ? PakistanTime.FormatDate(interest.CreatedAtUtc)
                : null
        };

        return View(viewModel);
    }

    /// <summary>
    /// Records the signed-in user's interest in an eligible upcoming programme (PRD Section 10; RULES
    /// Section 13; ARCHITECTURE Section 27). The POST redirects back to the details page, whose
    /// participation card then shows the sent state, so a refresh never repeats the submission; the
    /// eligibility and duplicate rules live in <see cref="IProgramInterestService"/>.
    /// </summary>
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> ShowInterest(int id, CancellationToken cancellationToken = default)
    {
        var userId = _userManager.GetUserId(User);

        if (userId is null)
        {
            return Challenge();
        }

        var outcome = await _programInterestService.ShowInterestAsync(id, userId, cancellationToken);

        if (outcome == ProgramInterestOutcome.NotFound)
        {
            return ProgrammeNotFound();
        }

        // Sent, already sent, and ended all land on the page whose server-rendered card states them
        // correctly; the state is read back from the database rather than trusted from the form.
        return RedirectToAction(nameof(Details), new { id });
    }

    /// <summary>
    /// A GET to the submission route never writes anything (RULES Section 10: GET never changes
    /// state). It exists so the sign-in redirect for a stale or expired session (which returns to the
    /// submitted POST path) lands on the programme page instead of a dead 405.
    /// </summary>
    [HttpGet]
    public IActionResult ShowInterest(int id) => RedirectToAction(nameof(Details), new { id });

    /// <summary>The Details 404 state for a missing, inactive, or inactive-NGO programme (DESIGN 6.9).</summary>
    private ViewResult ProgrammeNotFound()
    {
        Response.StatusCode = StatusCodes.Status404NotFound;
        return View("NotFound");
    }

    /// <summary>The Help Centre query form with the design's anchor (DESIGN 6.9).</summary>
    private string HelpQueryUrl() =>
        string.Concat(Url.Action("Index", "Help") ?? "/Help", "#raise-query");

    /// <summary>
    /// The active filters as removable chips (DESIGN 9.2). Removing one keeps the other values, the
    /// status, and the sort, so a visitor never loses their place.
    /// </summary>
    private static IReadOnlyList<FilterChip> BuildChips(
        ProgramListing listing,
        string? search,
        ProgramStatus status,
        ProgramSort sort,
        Func<string?, int?, string?, ProgramStatus, ProgramSort, int?, string> urlFor)
    {
        var chips = new List<FilterChip>();

        if (listing.SelectedCategory is { } category)
        {
            chips.Add(new FilterChip(category, urlFor(null, listing.SelectedNgoId, search, status, sort, null)));
        }

        if (listing.SelectedNgoId is { } ngoId)
        {
            var ngoName = listing.Ngos.FirstOrDefault(ngo => ngo.Id == ngoId)?.Name ?? "NGO";

            chips.Add(new FilterChip(ngoName, urlFor(listing.SelectedCategory, null, search, status, sort, null)));
        }

        if (search is not null)
        {
            chips.Add(new FilterChip(search, urlFor(listing.SelectedCategory, listing.SelectedNgoId, null, status, sort, null)));
        }

        return chips;
    }

    /// <summary>
    /// Builds a Programmes URL from routing. Null or blank values are omitted, the default status and
    /// sort are not written, and page 1 is implicit, so links stay short and stable.
    /// </summary>
    private string BuildUrl(
        string? categoryName,
        int? ngoId,
        string? search,
        ProgramStatus status,
        ProgramSort sort,
        int? pageNumber)
    {
        var values = new RouteValueDictionary();

        if (!string.IsNullOrWhiteSpace(categoryName))
        {
            values["category"] = categoryName;
        }

        if (ngoId is > 0)
        {
            values["ngo"] = ngoId;
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            values["q"] = search;
        }

        if (status != ProgramStatusValues.Default)
        {
            values["status"] = ProgramStatusValues.ToValue(status);
        }

        if (sort != ProgramSortValues.Default)
        {
            values["sort"] = ProgramSortValues.ToValue(sort);
        }

        if (pageNumber is > 1)
        {
            values["page"] = pageNumber;
        }

        return Url.Action(nameof(Index), "Program", values) ?? "/Programmes";
    }

    /// <summary>
    /// The programme date range in the approved "12 Mar 2026" format (TASKS P0-09). A single-day or
    /// open-ended programme shows one date.
    /// </summary>
    private static string DateRange(DateOnly start, DateOnly? end)
    {
        var startText = PakistanTime.FormatDate(start);

        if (end is not { } endDate || endDate == start)
        {
            return startText;
        }

        return $"{startText} - {PakistanTime.FormatDate(endDate)}";
    }

    /// <summary>
    /// Trims the search term and applies the approved limits (ARCHITECTURE Section 29: 2 to 100
    /// characters). A one-character term is not a search, so it is ignored rather than producing a
    /// misleading result page.
    /// </summary>
    private static string? NormalizeSearch(string? value)
    {
        var trimmed = value?.Trim();

        if (string.IsNullOrEmpty(trimmed))
        {
            return null;
        }

        if (trimmed.Length > MaxSearchLength)
        {
            trimmed = trimmed[..MaxSearchLength];
        }

        return trimmed.Length < 2 ? null : trimmed;
    }
}
