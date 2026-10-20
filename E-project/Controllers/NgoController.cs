using E_project.Helpers;
using E_project.Services;
using E_project.Services.Ngos;
using E_project.ViewModels.Ngos;
using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Controllers;

/// <summary>
/// The public NGO listing (DESIGN 6.6; ARCHITECTURE Section 27). It is a GET with the filter, sort, and
/// page values in the query string, and the whole page works without JavaScript. The approved public URL
/// is <c>/NGOs</c>.
/// </summary>
public class NgoController : Controller
{
    /// <summary>ARCHITECTURE Section 29 caps a search term at 100 characters and requires at least 2.</summary>
    private const int MaxSearchLength = 100;

    private readonly INgoService _ngoService;

    public NgoController(INgoService ngoService)
    {
        _ngoService = ngoService;
    }

    /// <summary>
    /// Lists the active NGOs with search, cause category, city, sort, and paging (DESIGN 6.6;
    /// ARCHITECTURE Section 27: <c>q</c>, <c>category</c>, <c>city</c>, <c>sort</c>, <c>page</c>).
    /// </summary>
    [HttpGet]
    [Route("NGOs")]
    public async Task<IActionResult> Index(
        string? category,
        string? city,
        string? q,
        string? sort,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var search = NormalizeSearch(q);
        var sortOrder = NgoSortValues.Parse(sort);

        var listing = await _ngoService.GetListingAsync(
            new NgoQuery(category, city, search, sortOrder, page),
            cancellationToken);

        // Every destination is built here from routing, so the view never guesses a URL. Nulls are omitted
        // from the query string, which keeps the chips and the pagination readable.
        string UrlFor(string? categoryName, string? cityName, string? term, int? pageNumber) =>
            BuildUrl(categoryName, cityName, term, sortOrder, pageNumber);

        var hasFilters = listing.SelectedCategory is not null
            || listing.SelectedCity is not null
            || search is not null;

        var clearUrl = UrlFor(null, null, null, null);

        var cards = listing.Ngos.Items
            .Select(ngo => new NgoCardModel(
                Name: ngo.Name,
                // The details route now exists (TASKS P3-05), so the card opens the real page.
                DetailsUrl: Url.Action("Details", "Ngo", new { id = ngo.Id }) ?? $"/Ngo/Details/{ngo.Id}",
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
            .ToList();

        var viewModel = new NgoListViewModel
        {
            Header = new PageHeaderModel(
                "Partner NGOs",
                "Welfare organisations working with Give-AID. Choose one to see its causes and programmes.",
                new[]
                {
                    new BreadcrumbItem("Home", Url.Action("Index", "Home")),
                    new BreadcrumbItem("NGOs")
                },
                Meta: CountLabel(listing.TotalActiveNgos)),

            Filters = new FilterBarModel(
                actionUrl: Url.Action(nameof(Index), "Ngo") ?? "/NGOs",
                selects: new[]
                {
                    new FilterSelect(
                        "category",
                        "Category",
                        listing.Categories
                            .Select(name => new FilterOption(name, name))
                            .Prepend(new FilterOption(string.Empty, "All categories"))
                            .ToList(),
                        listing.SelectedCategory),
                    new FilterSelect(
                        "city",
                        "City",
                        listing.Cities
                            .Select(name => new FilterOption(name, name))
                            .Prepend(new FilterOption(string.Empty, "All cities"))
                            .ToList(),
                        listing.SelectedCity),
                    new FilterSelect(
                        "sort",
                        "Sort by",
                        new[]
                        {
                            new FilterOption(NgoSortValues.Name, NgoSortValues.ToLabel(NgoSort.Name)),
                            new FilterOption(NgoSortValues.Newest, NgoSortValues.ToLabel(NgoSort.Newest)),
                            new FilterOption(NgoSortValues.MostRaised, NgoSortValues.ToLabel(NgoSort.MostRaised))
                        },
                        NgoSortValues.ToValue(sortOrder))
                },
                searchName: "q",
                searchValue: search,
                searchLabel: "Search NGOs by name",
                searchPlaceholder: "Search NGOs by name",
                clearUrl: hasFilters ? clearUrl : null,
                activeFilters: BuildChips(listing, search, UrlFor)),

            ResultsLine = ResultsLabel(listing.Ngos.Items.Count, listing.Ngos.TotalCount),

            Ngos = cards,

            Pagination = new PaginationModel(
                listing.Ngos.Page,
                listing.Ngos.TotalPages,
                pageNumber => UrlFor(listing.SelectedCategory, listing.SelectedCity, search, pageNumber)),

            EmptyState = listing.Ngos.TotalCount == 0
                ? new EmptyStateModel(
                    hasFilters ? "No NGOs match your filters" : "No NGOs yet",
                    hasFilters
                        ? "Try a different search, another category or city, or clear the filters."
                        : "Partner NGOs will appear here as they join Give-AID.",
                    "ngo",
                    hasFilters ? new EmptyStateAction("Clear filters", clearUrl, "ga-btn--primary") : null)
                : null,

            // The Help Centre form is P3-12; the design's anchor is the agreed target until then.
            RaiseQueryUrl = HelpQueryUrl()
        };

        return View(viewModel);
    }

    /// <summary>
    /// One active NGO with its header, key figures, in-page sections, support and contact cards, and three
    /// other NGOs (DESIGN 6.7; ARCHITECTURE Section 27). A missing or inactive NGO answers with this page's
    /// own 404 state, so a direct URL and a search engine see the same friendly message.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken = default)
    {
        var details = await _ngoService.GetDetailsAsync(id, cancellationToken);

        if (details is null)
        {
            Response.StatusCode = StatusCodes.Status404NotFound;
            return View("NotFound");
        }

        // Every destination is built here from routing, so the view guesses nothing. The Gallery and
        // programme pages belong to P3-08 and P3-07; their conventional routes are used until then.
        string ProgramUrl(int programId) =>
            Url.Action("Details", "Program", new { id = programId }) ?? $"/Program/Details/{programId}";

        string GalleryUrl(int galleryItemId) =>
            Url.Action("Details", "Gallery", new { id = galleryItemId }) ?? $"/Gallery/Details/{galleryItemId}";

        var causes = details.Causes
            .Select(cause => new CauseCardModel(
                Title: cause.Name,
                DetailsUrl: Url.Action("Details", "Cause", new { id = cause.Id }) ?? $"/Cause/Details/{cause.Id}",
                DonateUrl: Url.Action("Create", "Donate", new { causeId = cause.Id }) ?? "/Donate/Create",
                ImageUrl: cause.ImagePath,
                ImageAlt: null,
                CategoryName: cause.CategoryName,
                Description: cause.Description,
                RaisedAmount: cause.RaisedAmount,
                GoalAmount: cause.TargetAmount))
            .ToList();

        var programmes = details.Programmes
            .Select(programme => new ProgramCardModel(
                Title: programme.Name,
                Url: ProgramUrl(programme.Id),
                IsCompleted: programme.IsCompleted,
                ImageUrl: programme.ImagePath,
                CategoryName: programme.CategoryName,
                NgoName: details.Name,
                DateRangeText: DateRange(programme.StartDate, programme.EndDate),
                Location: programme.Location,
                Description: programme.Overview,
                ImageAlt: null))
            .ToList();

        var photos = details.Photos
            .Select(photo => new NgoPhotoModel(photo.Title, photo.ImagePath, GalleryUrl(photo.Id)))
            .ToList();

        var otherNgos = details.OtherNgos
            .Select(ngo => new NgoCardModel(
                Name: ngo.Name,
                DetailsUrl: Url.Action("Details", "Ngo", new { id = ngo.Id }) ?? $"/Ngo/Details/{ngo.Id}",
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
            .ToList();

        var viewModel = new NgoDetailsViewModel
        {
            NgoId = details.Id,
            Name = details.Name,
            Breadcrumbs = new[]
            {
                new BreadcrumbItem("Home", Url.Action("Index", "Home")),
                new BreadcrumbItem("NGOs", Url.Action(nameof(Index), "Ngo")),
                new BreadcrumbItem(details.Name)
            },
            Description = details.Description,
            CoverImageUrl = details.CoverImagePath,
            LogoUrl = details.LogoPath,
            RegistrationNumber = details.RegistrationNumber,
            ContactEmail = details.ContactEmail,
            ContactPhone = details.ContactPhone,
            Address = details.Address,
            City = details.City,
            Province = details.Province,
            WebsiteUrl = details.WebsiteUrl,
            RaisedAmount = details.RaisedAmount,
            CauseCount = details.CauseCount,
            ProgrammeCount = details.ProgrammeCount,
            PhotoCount = details.PhotoCount,
            Causes = causes,
            Programmes = programmes,
            Photos = photos,
            OtherNgos = otherNgos,
            RaiseQueryUrl = HelpQueryUrl(),
            AllCausesUrl = Url.Action("Index", "Cause", new { ngo = details.Id })
                ?? $"/Causes?ngo={details.Id}"
        };

        return View(viewModel);
    }

    /// <summary>
    /// The programme date range in the approved "12 Mar 2026" format (TASKS P0-09). A single-day or open
    /// programme shows one date.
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
    /// The active filters as removable chips (DESIGN 9.2). Removing one keeps every other value and the
    /// sort, so a visitor never loses their place.
    /// </summary>
    private static IReadOnlyList<FilterChip> BuildChips(
        NgoListing listing,
        string? search,
        Func<string?, string?, string?, int?, string> urlFor)
    {
        var chips = new List<FilterChip>();

        if (listing.SelectedCategory is { } category)
        {
            chips.Add(new FilterChip(category, urlFor(null, listing.SelectedCity, search, null)));
        }

        if (listing.SelectedCity is { } city)
        {
            chips.Add(new FilterChip(city, urlFor(listing.SelectedCategory, null, search, null)));
        }

        if (search is not null)
        {
            chips.Add(new FilterChip(search, urlFor(listing.SelectedCategory, listing.SelectedCity, null, null)));
        }

        return chips;
    }

    /// <summary>
    /// Builds an NGO listing URL from routing. Null or blank values are omitted, the default sort is not
    /// written, and page 1 is implicit, so links stay short and stable.
    /// </summary>
    private string BuildUrl(
        string? categoryName,
        string? cityName,
        string? search,
        NgoSort sort,
        int? pageNumber)
    {
        var values = new RouteValueDictionary();

        if (!string.IsNullOrWhiteSpace(categoryName))
        {
            values["category"] = categoryName;
        }

        if (!string.IsNullOrWhiteSpace(cityName))
        {
            values["city"] = cityName;
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            values["q"] = search;
        }

        if (sort != NgoSortValues.Default)
        {
            values["sort"] = NgoSortValues.ToValue(sort);
        }

        if (pageNumber is > 1)
        {
            values["page"] = pageNumber;
        }

        return Url.Action(nameof(Index), "Ngo", values) ?? "/NGOs";
    }

    /// <summary>The page header's small muted total (DESIGN 6.6), for example "24 NGOs".</summary>
    private static string CountLabel(int total) =>
        total == 1 ? "1 NGO" : $"{total} NGOs";

    /// <summary>The muted results line (DESIGN 6.6), for example "Showing 12 of 24 NGOs".</summary>
    private static string ResultsLabel(int shown, int total) =>
        total == 1
            ? $"Showing {shown} of 1 NGO"
            : $"Showing {shown} of {total} NGOs";

    /// <summary>The Help Centre query form with the design's anchor (DESIGN 6.6).</summary>
    private string HelpQueryUrl() =>
        string.Concat(Url.Action("Index", "Help") ?? "/Help", "#raise-query");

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
