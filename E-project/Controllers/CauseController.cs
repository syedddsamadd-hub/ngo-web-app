using E_project.Helpers;
using E_project.Services;
using E_project.Services.Causes;
using E_project.ViewModels.Causes;
using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Controllers;

/// <summary>
/// The public Causes page (DESIGN 6.10; ARCHITECTURE Section 27). It is a GET with the filter, sort, and
/// page values in the query string, and the whole page works without JavaScript. The approved public URL
/// is <c>/Causes</c> (PRD Section 7 and the design's category links).
/// </summary>
public class CauseController : Controller
{
    /// <summary>ARCHITECTURE Section 29 caps a search term at 100 characters and requires at least 2.</summary>
    private const int MaxSearchLength = 100;

    /// <summary>The card shows three lines of description (DESIGN 4), so no more than this is sent.</summary>
    private const int CardDescriptionLength = 180;

    private readonly ICauseService _causeService;

    public CauseController(ICauseService causeService)
    {
        _causeService = causeService;
    }

    /// <summary>
    /// Lists the active causes of active NGOs with category tiles, search, NGO filter, sort, and paging
    /// (DESIGN 6.10; ARCHITECTURE Section 27: <c>category</c>, <c>ngo</c>, <c>q</c>, <c>sort</c>, <c>page</c>).
    /// </summary>
    [HttpGet]
    [Route("Causes")]
    public async Task<IActionResult> Index(
        string? category,
        int? ngo,
        string? q,
        string? sort,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var search = NormalizeSearch(q);
        var sortOrder = CauseSortValues.Parse(sort);

        var listing = await _causeService.GetListingAsync(
            new CauseQuery(category, ngo, search, sortOrder, page),
            cancellationToken);

        // Every destination is built here from routing, so the view never guesses a URL. Nulls are omitted
        // from the query string, which keeps the shared links and the pagination readable.
        string UrlFor(string? categoryName, int? ngoId, string? term, int? pageNumber) =>
            BuildUrl(categoryName, ngoId, term, sortOrder, pageNumber);

        var selectedNgo = listing.Ngos.FirstOrDefault(option => option.Id == listing.SelectedNgoId);
        var hasFilters = listing.SelectedCategory is not null || selectedNgo is not null || search is not null;

        var cards = listing.Causes.Items
            .Select(cause => new CauseCardModel(
                Title: cause.Name,
                // The details page is P3-02 and the donation page is P3-03; both routes are provisional until
                // then (recorded in TASKS Section 4 and MEMORY Section 8).
                DetailsUrl: Url.Action("Details", "Cause", new { id = cause.Id }) ?? $"/Cause/Details/{cause.Id}",
                DonateUrl: Url.Action("Create", "Donate", new { causeId = cause.Id }) ?? $"/Donate/Create?causeId={cause.Id}",
                ImageUrl: cause.ImagePath,
                ImageAlt: null,
                CategoryName: cause.CategoryName,
                Description: Shorten(cause.Description, CardDescriptionLength),
                RaisedAmount: cause.RaisedAmount,
                GoalAmount: cause.TargetAmount))
            .ToList();

        var viewModel = new CauseListViewModel
        {
            Header = new PageHeaderModel(
                "Choose a cause",
                "Every donation goes to the cause you pick. Pick one and give in a few steps.",
                new[]
                {
                    new BreadcrumbItem("Home", Url.Action("Index", "Home")),
                    new BreadcrumbItem("Causes")
                }),

            Filters = new FilterBarModel(
                actionUrl: Url.Action(nameof(Index), "Cause") ?? "/Causes",
                selects: new[]
                {
                    new FilterSelect(
                        "ngo",
                        "NGO",
                        listing.Ngos
                            .Select(option => new FilterOption(option.Id.ToString(), option.Name))
                            .Prepend(new FilterOption(string.Empty, "All NGOs"))
                            .ToList(),
                        listing.SelectedNgoId?.ToString()),
                    new FilterSelect(
                        "sort",
                        "Sort",
                        new[]
                        {
                            new FilterOption(CauseSortValues.ClosestToGoal, CauseSortValues.ToLabel(CauseSort.ClosestToGoal)),
                            new FilterOption(CauseSortValues.Newest, CauseSortValues.ToLabel(CauseSort.Newest)),
                            new FilterOption(CauseSortValues.MostRaised, CauseSortValues.ToLabel(CauseSort.MostRaised)),
                            new FilterOption(CauseSortValues.TargetHighToLow, CauseSortValues.ToLabel(CauseSort.TargetHighToLow))
                        },
                        CauseSortValues.ToValue(sortOrder))
                },
                searchName: "q",
                searchValue: search,
                searchLabel: "Search causes",
                searchPlaceholder: "Search causes",
                clearUrl: hasFilters ? UrlFor(null, null, null, null) : null,
                activeFilters: BuildChips(listing, selectedNgo?.Name, search, UrlFor)),

            AllTile = new CauseCategoryTileModel(
                "All causes",
                "all",
                listing.TotalActiveCauses,
                UrlFor(null, listing.SelectedNgoId, search, null),
                listing.SelectedCategory is null),

            CategoryTiles = listing.Categories
                .Select(categorySummary => new CauseCategoryTileModel(
                    categorySummary.Name,
                    categorySummary.IconKey,
                    categorySummary.ActiveCauseCount,
                    UrlFor(categorySummary.Name, listing.SelectedNgoId, search, null),
                    string.Equals(categorySummary.Name, listing.SelectedCategory?.Name, StringComparison.OrdinalIgnoreCase)))
                .ToList(),

            Causes = cards,

            Pagination = new PaginationModel(
                listing.Causes.Page,
                listing.Causes.TotalPages,
                pageNumber => UrlFor(listing.SelectedCategory?.Name, listing.SelectedNgoId, search, pageNumber)),

            EmptyState = listing.Causes.TotalCount == 0
                ? new EmptyStateModel(
                    "No causes found",
                    "Try a different search, choose another category, or clear the filters.",
                    "cause",
                    hasFilters ? new EmptyStateAction("Clear filters", UrlFor(null, null, null, null), "ga-btn--primary") : null)
                : null
        };

        return View(viewModel);
    }

    /// <summary>
    /// One cause with its story, progress, donate card, and related causes (DESIGN 6.11; ARCHITECTURE
    /// Section 27). A missing, deactivated, or inactive-NGO cause answers with the page's own 404 state so
    /// the visitor sees "Cause not found" and the way back to the Causes page.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken = default)
    {
        var details = await _causeService.GetDetailsAsync(id, cancellationToken);

        if (details is null)
        {
            Response.StatusCode = StatusCodes.Status404NotFound;
            return View("NotFound");
        }

        // The donation page takes the cause and the amount in the query string (ARCHITECTURE Section 27).
        // The page prefills the first preset and the amount control in site.js rewrites this same link.
        var defaultAmount = details.PresetAmounts.Count > 0 ? details.PresetAmounts[0] : (decimal?)null;

        string DonateUrl(decimal? amount)
        {
            var values = new RouteValueDictionary { ["causeId"] = details.Id };

            if (amount is { } value)
            {
                values["amount"] = value;
            }

            return Url.Action("Create", "Donate", values) ?? "/Donate/Create";
        }

        var presets = details.PresetAmounts
            .Select((amount, index) => new DonatePresetModel(
                amount,
                Money.Format(amount),
                index == 0))
            .ToList();

        var relatedCauses = details.RelatedCauses
            .Select(cause => new CauseCardModel(
                Title: cause.Name,
                DetailsUrl: Url.Action("Details", "Cause", new { id = cause.Id }) ?? $"/Cause/Details/{cause.Id}",
                DonateUrl: Url.Action("Create", "Donate", new { causeId = cause.Id }) ?? "/Donate/Create",
                ImageUrl: cause.ImagePath,
                ImageAlt: null,
                CategoryName: cause.CategoryName,
                Description: Shorten(cause.Description, CardDescriptionLength),
                RaisedAmount: cause.RaisedAmount,
                GoalAmount: cause.TargetAmount))
            .ToList();

        var viewModel = new CauseDetailsViewModel
        {
            CauseId = details.Id,
            Name = details.Name,
            Breadcrumbs = new[]
            {
                new BreadcrumbItem("Home", Url.Action("Index", "Home")),
                new BreadcrumbItem("Causes", Url.Action("Index", "Cause")),
                new BreadcrumbItem(details.Name)
            },
            CategoryName = details.CategoryName,
            NgoName = details.NgoName,
            // The NGO details page exists (TASKS P3-05), so this link resolves to the real page.
            NgoUrl = Url.Action("Details", "Ngo", new { id = details.NgoId })
                ?? $"/Ngo/Details/{details.NgoId}",
            NgoLogoUrl = details.NgoLogoPath,
            NgoCity = details.NgoCity,
            ImageUrl = details.ImagePath,
            RaisedAmount = details.RaisedAmount,
            GoalAmount = details.TargetAmount,
            DonationCount = details.DonationCount,
            Description = details.Description,
            HowItHelps = details.HowItHelps,
            Presets = presets,
            DonateUrl = DonateUrl(defaultAmount),
            DonateUrlBase = DonateUrl(null),
            DefaultAmount = defaultAmount,
            RelatedCauses = relatedCauses
        };

        return View(viewModel);
    }

    /// <summary>
    /// The active filters as removable chips (DESIGN 9.2). Removing one keeps every other value and the
    /// current sort, so a visitor never loses their place.
    /// </summary>
    private static IReadOnlyList<FilterChip> BuildChips(
        CauseListing listing,
        string? ngoName,
        string? search,
        Func<string?, int?, string?, int?, string> urlFor)
    {
        var chips = new List<FilterChip>();

        if (listing.SelectedCategory is { } category)
        {
            chips.Add(new FilterChip(category.Name, urlFor(null, listing.SelectedNgoId, search, null)));
        }

        if (listing.SelectedNgoId is not null && ngoName is not null)
        {
            chips.Add(new FilterChip(ngoName, urlFor(listing.SelectedCategory?.Name, null, search, null)));
        }

        if (search is not null)
        {
            chips.Add(new FilterChip(search, urlFor(listing.SelectedCategory?.Name, listing.SelectedNgoId, null, null)));
        }

        return chips;
    }

    /// <summary>
    /// Builds a Causes URL from routing. Null or blank values are omitted, the default sort is not written,
    /// and page 1 is implicit, so links stay short and stable.
    /// </summary>
    private string BuildUrl(string? categoryName, int? ngoId, string? search, CauseSort sort, int? pageNumber)
    {
        var values = new RouteValueDictionary();

        if (!string.IsNullOrWhiteSpace(categoryName))
        {
            values["category"] = categoryName;
        }

        if (ngoId is not null)
        {
            values["ngo"] = ngoId;
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            values["q"] = search;
        }

        if (sort != CauseSortValues.Default)
        {
            values["sort"] = CauseSortValues.ToValue(sort);
        }

        if (pageNumber is > 1)
        {
            values["page"] = pageNumber;
        }

        return Url.Action(nameof(Index), "Cause", values) ?? "/Causes";
    }

    /// <summary>
    /// Trims the search term and applies the approved limits (ARCHITECTURE Section 29: 2 to 100 characters).
    /// A one-character term is not a search, so it is ignored rather than producing a misleading result page.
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

    /// <summary>
    /// Shortens a card description at a word boundary. The card clamps three lines visually, so sending the
    /// whole 4,000-character description would only cost bandwidth.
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
