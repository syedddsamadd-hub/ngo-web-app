using E_project.Data;
using E_project.Helpers;
using E_project.Services;
using E_project.Services.Testimonials;
using E_project.ViewModels.Admin;
using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Areas.Admin.Controllers;

/// <summary>
/// The Admin Testimonials module (DESIGN 8.16; TASKS P5-12): the moderation list of the testimonials
/// visitors send from the Contact page, the show/hide actions, and the permanent delete. It carries the
/// Admin guard the dashboard established (RULES Section 9.1): a guest is sent to Login and a signed-in
/// non-admin sees the approved 403 page.
/// <para>
/// Visitors submit testimonials; every one is stored hidden, so the site only shows what an Admin has
/// shown here. There is no Admin create or edit form. DESIGN 8.16 is the one Admin content module that
/// allows a permanent delete, with the shared confirmation dialog; the stored avatar is removed with the row.
/// </para>
/// </summary>
[Area("Admin")]
[Authorize(Roles = DbInitializer.AdminRole)]
public sealed class TestimonialsController : Controller
{
    /// <summary>The stored value of each status filter, as it appears in the query string.</summary>
    private const string StatusAll = "all";
    private const string StatusActive = "active";
    private const string StatusInactive = "inactive";

    private readonly IAdminTestimonialService _testimonialService;

    public TestimonialsController(IAdminTestimonialService testimonialService)
    {
        _testimonialService = testimonialService;
    }

    /// <summary>
    /// The testimonials list (DESIGN 8.16): the toolbar's search and status filters, the paged table, and
    /// the show, hide, and delete actions.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(
        string? q,
        string? status,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var filter = ParseStatus(status);
        var listing = await _testimonialService.GetListingAsync(
            new AdminTestimonialQuery(q, filter, page),
            cancellationToken);

        SetPageMeta("Testimonials");

        var rows = listing.Page.Items
            .Select(row => new TestimonialListRowModel(
                row.Id,
                row.AuthorName,
                row.RoleOrOrganization,
                row.Quote,
                row.AvatarPath,
                Initials(row.AuthorName),
                row.DisplayOrder,
                row.IsActive,
                StatusBadges.ForActive(row.IsActive),
                AdminUrl(nameof(Publish), row.Id),
                AdminUrl(nameof(Unpublish), row.Id),
                AdminUrl(nameof(Delete), row.Id)))
            .ToList();

        var statusValue = StatusValue(filter);
        var clearFiltersUrl = Url.Action(nameof(Index), new { area = "Admin" });
        var indexUrl = clearFiltersUrl ?? "/Admin/Testimonials";

        // Every removal URL keeps the other filter value, so removing one chip never resets the rest.
        var activeFilters = new List<FilterChip>();

        if (listing.Search is not null)
        {
            activeFilters.Add(new FilterChip(
                $"Search: {listing.Search}",
                Url.Action(nameof(Index), new { area = "Admin", status = statusValue }) ?? indexUrl));
        }

        if (filter != AdminTestimonialStatusFilter.All)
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
                        new FilterOption(StatusAll, "All statuses", filter == AdminTestimonialStatusFilter.All),
                        new FilterOption(StatusActive, "Shown on the site", filter == AdminTestimonialStatusFilter.Active),
                        new FilterOption(StatusInactive, "Hidden", filter == AdminTestimonialStatusFilter.Inactive)
                    },
                    statusValue)
            },
            searchName: "q",
            searchValue: listing.Search,
            searchLabel: "Search testimonials by author",
            searchPlaceholder: "Search by author or organization",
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
            }) ?? indexUrl);

        return View(new TestimonialListViewModel
        {
            FilterBar = filterBar,
            Page = new PagedResult<TestimonialListRowModel>(
                rows,
                listing.Page.Page,
                listing.Page.PageSize,
                listing.Page.TotalCount),
            Pagination = pagination,
            ResultCountLabel = $"Showing {rows.Count} of {listing.Page.TotalCount} testimonials",
            ClearFiltersUrl = clearFiltersUrl,
            HasAnyTestimonial = listing.TotalTestimonialCount > 0
        });
    }

    /// <summary>
    /// Shows one testimonial on the site. The list's Show button posts here with its anti-forgery token,
    /// and a repeated post changes nothing.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Publish(int id, CancellationToken cancellationToken)
    {
        if (!await _testimonialService.SetActiveAsync(id, true, cancellationToken))
        {
            return NotFound();
        }

        TempData["TestimonialSaved"] = "The testimonial now appears on the site.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Hides one testimonial from the site; the record is never deleted by this action.</summary>
    [HttpPost]
    public async Task<IActionResult> Unpublish(int id, CancellationToken cancellationToken)
    {
        if (!await _testimonialService.SetActiveAsync(id, false, cancellationToken))
        {
            return NotFound();
        }

        TempData["TestimonialSaved"] = "The testimonial is hidden from the site.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Deletes one testimonial permanently (DESIGN 8.16 allows it, with confirmation). The confirmation
    /// dialog on the list posts here with its anti-forgery token, and the stored avatar is removed.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (!await _testimonialService.DeleteAsync(id, cancellationToken))
        {
            return NotFound();
        }

        TempData["TestimonialSaved"] = "The testimonial was deleted.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>The two-letter stand-in the list shows while no avatar is stored (DESIGN 8.16).</summary>
    private static string Initials(string name)
    {
        var words = (name ?? string.Empty)
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (words.Length == 0)
        {
            return "T";
        }

        if (words.Length == 1)
        {
            return words[0].Length >= 2 ? words[0][..2].ToUpperInvariant() : words[0].ToUpperInvariant();
        }

        return string.Concat(words[0][..1], words[1][..1]).ToUpperInvariant();
    }

    /// <summary>An Admin action destination built from routing, so no route is hard-coded.</summary>
    private string AdminUrl(string action, int id) =>
        Url.Action(action, new { area = "Admin", id }) ?? $"/Admin/Testimonials/{action}/{id}";

    /// <summary>Maps the query-string status value; an unknown value falls back to All.</summary>
    private static AdminTestimonialStatusFilter ParseStatus(string? status) =>
        status?.Trim().ToLowerInvariant() switch
        {
            StatusActive => AdminTestimonialStatusFilter.Active,
            StatusInactive => AdminTestimonialStatusFilter.Inactive,
            _ => AdminTestimonialStatusFilter.All
        };

    /// <summary>The query-string value of a status filter.</summary>
    private static string StatusValue(AdminTestimonialStatusFilter filter) => filter switch
    {
        AdminTestimonialStatusFilter.Active => StatusActive,
        AdminTestimonialStatusFilter.Inactive => StatusInactive,
        _ => StatusAll
    };

    /// <summary>The label of a status filter, used on its removable chip.</summary>
    private static string StatusLabel(AdminTestimonialStatusFilter filter) => filter switch
    {
        AdminTestimonialStatusFilter.Active => "Shown",
        AdminTestimonialStatusFilter.Inactive => "Hidden",
        _ => "All statuses"
    };

    /// <summary>
    /// Sets the page title and the Admin breadcrumb (DESIGN 9.9). The list page is the module's root, so it
    /// reads Admin > Testimonials.
    /// </summary>
    private void SetPageMeta(string title)
    {
        ViewData["Title"] = title;
        ViewData["Breadcrumb"] = new[] { new BreadcrumbItem("Admin"), new BreadcrumbItem(title) };
    }
}
