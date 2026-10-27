using E_project.Data;
using E_project.Helpers;
using E_project.Services;
using E_project.Services.Newsletter;
using E_project.ViewModels.Admin;
using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Areas.Admin.Controllers;

/// <summary>
/// The Admin newsletter subscribers list (DESIGN 8.17; TASKS P5-18): the email search, the status filter,
/// the active-subscriber count above the table, and the activate/deactivate actions. It carries the Admin
/// guard the dashboard established (RULES Section 9.1): a guest is sent to Login and a signed-in non-admin
/// sees the approved 403 page.
/// <para>
/// There is no create, edit, or delete action: addresses are only ever subscribed to from the public
/// footer, and RULES Section 7 keeps the row when someone opts out. No campaign is sent from here.
/// </para>
/// </summary>
[Area("Admin")]
[Authorize(Roles = DbInitializer.AdminRole)]
public sealed class NewsletterController : Controller
{
    /// <summary>The stored value of each status filter, as it appears in the query string.</summary>
    private const string StatusAll = "all";
    private const string StatusActive = "active";
    private const string StatusUnsubscribed = "unsubscribed";

    private readonly IAdminNewsletterService _newsletterService;

    public NewsletterController(IAdminNewsletterService newsletterService)
    {
        _newsletterService = newsletterService;
    }

    /// <summary>
    /// The subscriber list (DESIGN 8.17): the active count, the toolbar's email search and status filter,
    /// the paged table, and the Activate/Deactivate actions.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(
        string? q,
        string? status,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var filter = ParseStatus(status);
        var listing = await _newsletterService.GetListingAsync(
            new AdminNewsletterQuery(q, filter, page),
            cancellationToken);

        SetPageMeta("Newsletter subscribers");

        var rows = listing.Page.Items
            .Select(row => new NewsletterListRowModel(
                row.Id,
                row.Email,
                PakistanTime.FormatDate(row.SubscribedAtUtc),
                row.IsActive,
                StatusBadges.ForSubscriber(row.IsActive),
                StatusActionUrl(row.Id, row.IsActive)))
            .ToList();

        // Every URL keeps the other filter values, so removing one chip never resets the rest.
        var statusValue = StatusValue(filter);
        var indexUrl = Url.Action(nameof(Index), new { area = "Admin" }) ?? "/Admin/Newsletter";
        var clearFiltersUrl = Url.Action(nameof(Index), new { area = "Admin" });

        var activeFilters = new List<FilterChip>();
        if (listing.Search is not null)
        {
            activeFilters.Add(new FilterChip(
                $"Search: {listing.Search}",
                Url.Action(nameof(Index), new { area = "Admin", status = statusValue }) ?? indexUrl));
        }

        if (filter != AdminNewsletterStatusFilter.All)
        {
            activeFilters.Add(new FilterChip(
                $"Status: {StatusLabel(filter)}",
                Url.Action(nameof(Index), new { area = "Admin", q = listing.Search }) ?? indexUrl));
        }

        var filterBar = new FilterBarModel(
            actionUrl: indexUrl,
            selects: new[]
            {
                new FilterSelect(
                    "status",
                    "Status",
                    new[]
                    {
                        new FilterOption(StatusAll, "All statuses", filter == AdminNewsletterStatusFilter.All),
                        new FilterOption(StatusActive, "Active", filter == AdminNewsletterStatusFilter.Active),
                        new FilterOption(StatusUnsubscribed, "Unsubscribed", filter == AdminNewsletterStatusFilter.Unsubscribed)
                    },
                    statusValue)
            },
            searchName: "q",
            searchValue: listing.Search,
            searchLabel: "Search subscribers by email",
            searchPlaceholder: "Search subscribers by email",
            clearUrl: clearFiltersUrl,
            activeFilters: activeFilters);

        var pagination = new PaginationModel(
            listing.Page.Page,
            listing.Page.TotalPages,
            number => Url.Action(nameof(Index), new
            {
                area = "Admin",
                q = listing.Search,
                status = statusValue,
                page = number
            }) ?? "/Admin/Newsletter");

        var addressesLabel = listing.TotalSubscriberCount == 1 ? "address" : "addresses";

        return View(new NewsletterListViewModel
        {
            FilterBar = filterBar,
            Page = new PagedResult<NewsletterListRowModel>(
                rows,
                listing.Page.Page,
                listing.Page.PageSize,
                listing.Page.TotalCount),
            Pagination = pagination,
            ResultCountLabel = $"Showing {rows.Count} of {listing.Page.TotalCount} subscribers",
            ActiveSubscriberCount = listing.ActiveSubscriberCount,
            SubscriberTotalsLabel =
                $"of {listing.TotalSubscriberCount} stored {addressesLabel}. Addresses are never deleted.",
            ClearFiltersUrl = clearFiltersUrl,
            HasAnySubscriber = listing.TotalSubscriberCount > 0
        });
    }

    /// <summary>
    /// Deactivates one address: it stops receiving the newsletter, exactly as an unsubscribe does, and the
    /// record is kept (RULES Section 7). The confirmation dialog on the list posts here with its anti-forgery
    /// token.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Deactivate(int id, CancellationToken cancellationToken)
    {
        if (!await _newsletterService.SetActiveAsync(id, isActive: false, cancellationToken))
        {
            return NotFound();
        }

        TempData["NewsletterSaved"] = "The address is now unsubscribed.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Reactivates one address, which puts it back on the newsletter.</summary>
    [HttpPost]
    public async Task<IActionResult> Activate(int id, CancellationToken cancellationToken)
    {
        if (!await _newsletterService.SetActiveAsync(id, isActive: true, cancellationToken))
        {
            return NotFound();
        }

        TempData["NewsletterSaved"] = "The address is now active.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// The POST destination of the status action for one row. The direction is reversed from the current
    /// state, so the button on the page and the form it posts always agree.
    /// </summary>
    private string StatusActionUrl(int id, bool isActive) =>
        Url.Action(isActive ? nameof(Deactivate) : nameof(Activate), new { area = "Admin", id })
            ?? (isActive ? $"/Admin/Newsletter/Deactivate/{id}" : $"/Admin/Newsletter/Activate/{id}");

    /// <summary>Maps the query-string status value; an unknown value falls back to All.</summary>
    private static AdminNewsletterStatusFilter ParseStatus(string? status) => status?.Trim().ToLowerInvariant() switch
    {
        StatusActive => AdminNewsletterStatusFilter.Active,
        StatusUnsubscribed => AdminNewsletterStatusFilter.Unsubscribed,
        _ => AdminNewsletterStatusFilter.All
    };

    /// <summary>The query-string value of a status filter.</summary>
    private static string StatusValue(AdminNewsletterStatusFilter filter) => filter switch
    {
        AdminNewsletterStatusFilter.Active => StatusActive,
        AdminNewsletterStatusFilter.Unsubscribed => StatusUnsubscribed,
        _ => StatusAll
    };

    /// <summary>The label of a status filter, used on its removable chip.</summary>
    private static string StatusLabel(AdminNewsletterStatusFilter filter) => filter switch
    {
        AdminNewsletterStatusFilter.Active => "Active",
        AdminNewsletterStatusFilter.Unsubscribed => "Unsubscribed",
        _ => "All statuses"
    };

    /// <summary>Sets the page title and the Admin breadcrumb (DESIGN 9.9).</summary>
    private void SetPageMeta(string title)
    {
        ViewData["Title"] = title;
        ViewData["Breadcrumb"] = new[] { new BreadcrumbItem("Admin"), new BreadcrumbItem(title) };
    }
}
