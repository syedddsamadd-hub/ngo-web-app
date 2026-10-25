using System.Security.Claims;
using E_project.Data;
using E_project.Helpers;
using E_project.Services;
using E_project.Services.Contact;
using E_project.ViewModels.Admin;
using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Areas.Admin.Controllers;

/// <summary>
/// The Admin Queries inbox (DESIGN 8.11; TASKS P5-13): the New, Replied, and All tabs with their search,
/// the query page, the reply composer, and the Closed action. The Admin guard is the same as the other
/// modules: a guest is sent to Login and a signed-in non-admin sees the approved 403 page.
/// <para>
/// The reply is stored and then emailed to the sender; My Queries reads the same stored reply, so the
/// conversation state never has a second source. The reply is never rendered as HTML, and the sender's
/// password or tokens are never read (DESIGN 8.11).
/// </para>
/// </summary>
[Area("Admin")]
[Authorize(Roles = DbInitializer.AdminRole)]
public sealed class QueriesController : Controller
{
    private const string StatusNew = "new";
    private const string StatusReplied = "replied";
    private const string StatusAll = "all";

    private readonly IAdminQueryService _queryService;

    public QueriesController(IAdminQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <summary>
    /// The inbox (DESIGN 8.11): the status tabs, the search box, and the paged table with the Overdue badge.
    /// The New tab is the default, and an unknown status value falls back to it.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(
        string? q,
        string? status,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var filter = ParseStatus(status);
        var listing = await _queryService.GetInboxAsync(
            new AdminQueryQuery(q, filter, page),
            cancellationToken);

        SetPageMeta("Queries");

        var rows = listing.Page.Items
            .Select(row => new QueryListRowModel(
                row.Id,
                row.Subject,
                row.Name,
                row.Email,
                PakistanTime.FormatDateTime(row.CreatedAtUtc),
                AgeText(row.CreatedAtUtc),
                StatusBadges.ForQuery(row.Status),
                row.IsOverdue,
                DetailsUrl(row.Id)))
            .ToList();

        var statusValue = StatusValue(filter);
        var indexUrl = Url.Action(nameof(Index), new { area = "Admin" }) ?? "/Admin/Queries";

        var tabs = new[]
        {
            new QueryTabModel(
                "New",
                Url.Action(nameof(Index), new { area = "Admin", status = StatusNew, q = listing.Search }) ?? indexUrl,
                filter == AdminQueryFilter.New),
            new QueryTabModel(
                "Replied",
                Url.Action(nameof(Index), new { area = "Admin", status = StatusReplied, q = listing.Search }) ?? indexUrl,
                filter == AdminQueryFilter.Replied),
            new QueryTabModel(
                "All",
                Url.Action(nameof(Index), new { area = "Admin", status = StatusAll, q = listing.Search }) ?? indexUrl,
                filter == AdminQueryFilter.All)
        };

        var clearFiltersUrl = Url.Action(
            nameof(Index),
            new { area = "Admin", status = statusValue });

        var activeFilters = listing.Search is null
            ? new List<FilterChip>()
            : new List<FilterChip>
            {
                new(
                    $"Search: {listing.Search}",
                    Url.Action(nameof(Index), new { area = "Admin", status = statusValue }) ?? indexUrl)
            };

        var filterBar = new FilterBarModel(
            actionUrl: indexUrl,
            searchName: "q",
            searchValue: listing.Search,
            searchLabel: "Search queries by subject, name, or email",
            searchPlaceholder: "Search by subject, name, or email",
            clearUrl: clearFiltersUrl,
            activeFilters: activeFilters,
            hiddenFields: new[] { new FilterHiddenField("status", statusValue) });

        var pagination = new PaginationModel(
            listing.Page.Page,
            listing.Page.TotalPages,
            number => Url.Action(nameof(Index), new
            {
                area = "Admin",
                q = listing.Search,
                status = statusValue,
                page = number
            }) ?? indexUrl);

        return View(new QueryListViewModel
        {
            Tabs = tabs,
            FilterBar = filterBar,
            Page = new PagedResult<QueryListRowModel>(
                rows,
                listing.Page.Page,
                listing.Page.PageSize,
                listing.Page.TotalCount),
            Pagination = pagination,
            ResultCountLabel = $"Showing {rows.Count} of {listing.Page.TotalCount} queries",
            ClearFiltersUrl = clearFiltersUrl,
            HasAnyQuery = listing.TotalQueryCount > 0
        });
    }

    /// <summary>The query page (DESIGN 8.11), or the friendly 404 page when the id does not exist.</summary>
    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var details = await _queryService.GetDetailsAsync(id, cancellationToken);

        if (details is null)
        {
            return NotFound();
        }

        return View(BuildDetails(details, new QueryReplyFormViewModel()));
    }

    /// <summary>
    /// Stores and emails one reply (DESIGN 8.11). The body is validated again by the service, so a crafted
    /// POST cannot store an empty or over-long reply.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Reply(
        [FromRoute] int id,
        [FromForm] QueryReplyFormViewModel form,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return await DetailsPageAsync(id, form, cancellationToken);
        }

        var adminUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(adminUserId))
        {
            return Forbid();
        }

        var outcome = await _queryService.ReplyAsync(id, form.ReplyText, adminUserId, cancellationToken);

        switch (outcome.Status)
        {
            case AdminQueryReplyStatus.NotFound:
                return NotFound();

            case AdminQueryReplyStatus.Invalid:
                ModelState.AddModelError(
                    nameof(QueryReplyFormViewModel.ReplyText),
                    outcome.Error ?? "Enter your reply.");
                return await DetailsPageAsync(id, form, cancellationToken);

            case AdminQueryReplyStatus.AlreadyReplied:
                TempData["QueryWarning"] = "This query already has a reply.";
                return RedirectToAction(nameof(Details), new { id });

            case AdminQueryReplyStatus.Closed:
                TempData["QueryWarning"] = "This query is closed, so it cannot be answered.";
                return RedirectToAction(nameof(Details), new { id });

            default:
                if (outcome.EmailSent)
                {
                    TempData["QuerySaved"] = "The reply was sent.";
                }
                else
                {
                    TempData["QueryWarning"] =
                        "The reply was saved, but the email could not be sent.";
                }

                return RedirectToAction(nameof(Details), new { id });
        }
    }

    /// <summary>Marks one query Closed (DESIGN 8.11).</summary>
    [HttpPost]
    public async Task<IActionResult> Close(int id, CancellationToken cancellationToken)
    {
        var result = await _queryService.CloseAsync(id, cancellationToken);

        switch (result)
        {
            case AdminQueryCloseStatus.NotFound:
                return NotFound();

            case AdminQueryCloseStatus.AlreadyClosed:
                TempData["QueryWarning"] = "This query is already closed.";
                break;

            default:
                TempData["QuerySaved"] = "The query was closed.";
                break;
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    /// <summary>Re-renders the query page with the entered reply and the field error.</summary>
    private async Task<IActionResult> DetailsPageAsync(
        int id,
        QueryReplyFormViewModel form,
        CancellationToken cancellationToken)
    {
        var details = await _queryService.GetDetailsAsync(id, cancellationToken);

        if (details is null)
        {
            return NotFound();
        }

        return View(nameof(Details), BuildDetails(details, form));
    }

    /// <summary>Builds the query page model from the stored row and the current composer values.</summary>
    private QueryDetailsViewModel BuildDetails(AdminQueryDetails details, QueryReplyFormViewModel form)
    {
        SetPageMeta(details.Subject, "Queries");

        return new QueryDetailsViewModel
        {
            Details = details,
            Status = StatusBadges.ForQuery(details.Status),
            ReplyText = form.ReplyText,
            ReceivedText = PakistanTime.FormatDateTime(details.CreatedAtUtc),
            AgeText = AgeText(details.CreatedAtUtc),
            RepliedText = details.RepliedAtUtc is DateTimeOffset repliedAt
                ? PakistanTime.FormatDateTime(repliedAt)
                : null,
            ReplyUrl = Url.Action(nameof(Reply), new { area = "Admin", id = details.Id })
                ?? $"/Admin/Queries/Reply/{details.Id}",
            CloseUrl = Url.Action(nameof(Close), new { area = "Admin", id = details.Id })
                ?? $"/Admin/Queries/Close/{details.Id}",
            BackUrl = Url.Action(nameof(Index), new { area = "Admin" }) ?? "/Admin/Queries"
        };
    }

    /// <summary>
    /// How long ago a query arrived. The age is the same continuous clock the overdue rule uses
    /// (ARCHITECTURE Section 24.5), so the two can never disagree.
    /// </summary>
    private static string AgeText(DateTimeOffset createdAtUtc)
    {
        var span = DateTimeOffset.UtcNow - createdAtUtc;

        if (span.TotalMinutes < 60)
        {
            return "Less than an hour";
        }

        if (span.TotalHours < 24)
        {
            var hours = (int)span.TotalHours;
            return hours == 1 ? "1 hour" : $"{hours} hours";
        }

        var days = (int)span.TotalDays;
        return days == 1 ? "1 day" : $"{days} days";
    }

    private string DetailsUrl(int id) =>
        Url.Action(nameof(Details), new { area = "Admin", id }) ?? $"/Admin/Queries/Details/{id}";

    /// <summary>Maps the query-string status value; an unknown value falls back to New.</summary>
    private static AdminQueryFilter ParseStatus(string? status) =>
        status?.Trim().ToLowerInvariant() switch
        {
            StatusReplied => AdminQueryFilter.Replied,
            StatusAll => AdminQueryFilter.All,
            _ => AdminQueryFilter.New
        };

    /// <summary>The query-string value of a status tab.</summary>
    private static string StatusValue(AdminQueryFilter filter) => filter switch
    {
        AdminQueryFilter.Replied => StatusReplied,
        AdminQueryFilter.All => StatusAll,
        _ => StatusNew
    };

    /// <summary>Sets the page title and the Admin breadcrumb (DESIGN 9.9).</summary>
    private void SetPageMeta(string title, string? parent = null)
    {
        ViewData["Title"] = title;
        ViewData["Breadcrumb"] = parent is null
            ? new[] { new BreadcrumbItem("Admin"), new BreadcrumbItem(title) }
            : new[] { new BreadcrumbItem("Admin"), new BreadcrumbItem(parent), new BreadcrumbItem(title) };
    }
}
