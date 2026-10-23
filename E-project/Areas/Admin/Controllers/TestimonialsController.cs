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
/// The Admin Testimonials module (DESIGN 8.16; TASKS P5-12): the list, the create and edit forms with the
/// avatar upload, and the permanent delete. It carries the Admin guard the dashboard established (RULES
/// Section 9.1): a guest is sent to Login and a signed-in non-admin sees the approved 403 page.
/// <para>
/// Testimonials are entered by the Admin only and Home shows the active ones in the Admin's order. DESIGN
/// 8.16 is the one Admin content module that allows a permanent delete, with the shared confirmation
/// dialog; the stored avatar is removed with the row.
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
    /// the Create, Edit, and Delete actions.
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
                AdminUrl(nameof(Edit), row.Id),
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
                        new FilterOption(StatusActive, "Active", filter == AdminTestimonialStatusFilter.Active),
                        new FilterOption(StatusInactive, "Inactive", filter == AdminTestimonialStatusFilter.Inactive)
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

    /// <summary>The empty create form (DESIGN 8.16).</summary>
    [HttpGet]
    public IActionResult Create()
    {
        SetPageMeta("Add testimonial", "Testimonials");
        return View(new TestimonialFormViewModel { IsActive = true });
    }

    /// <summary>
    /// Creates a testimonial. The avatar is validated by <c>IFileService</c>; a refused upload writes
    /// nothing and its reason appears under that field.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create(
        TestimonialFormViewModel form,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return CreatePage(form);
        }

        var result = await _testimonialService.CreateAsync(ToInput(form), cancellationToken);

        if (!result.Succeeded)
        {
            AddUploadError(result);
            return CreatePage(form);
        }

        TempData["TestimonialSaved"] = "The testimonial was created.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>The edit form for one testimonial, or the friendly 404 page when it does not exist.</summary>
    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var editor = await _testimonialService.GetForEditAsync(id, cancellationToken);

        if (editor is null)
        {
            return NotFound();
        }

        SetPageMeta("Edit testimonial", "Testimonials");
        return View(ToForm(editor));
    }

    /// <summary>Saves one testimonial. A replaced or removed avatar is deleted only after the save.</summary>
    [HttpPost]
    public async Task<IActionResult> Edit(
        [FromRoute] int id,
        [FromForm] TestimonialFormViewModel form,
        CancellationToken cancellationToken)
    {
        // The route id is authoritative. Form values bind before route values by default, so the id is
        // taken from the route explicitly: a tampered field in the body can never change which record
        // is written (the defect P5-04 fixed for causes).
        form.Id = id;

        if (!ModelState.IsValid)
        {
            return await EditPageAsync(form, cancellationToken);
        }

        var result = await _testimonialService.UpdateAsync(id, ToInput(form), cancellationToken);

        if (result.NotFound)
        {
            return NotFound();
        }

        if (!result.Succeeded)
        {
            AddUploadError(result);
            return await EditPageAsync(form, cancellationToken);
        }

        TempData["TestimonialSaved"] = "The testimonial was updated.";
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

    /// <summary>Re-renders the create form after a failed submit, with what the Admin entered.</summary>
    private IActionResult CreatePage(TestimonialFormViewModel form)
    {
        SetPageMeta("Add testimonial", "Testimonials");
        return View(nameof(Create), form);
    }

    /// <summary>
    /// Re-renders the edit form after a failed submit. The stored avatar comes from the database, so the
    /// preview still shows what is saved while a rejected file is explained under its field.
    /// </summary>
    private async Task<IActionResult> EditPageAsync(
        TestimonialFormViewModel form,
        CancellationToken cancellationToken)
    {
        var editor = await _testimonialService.GetForEditAsync(form.Id, cancellationToken);

        if (editor is null)
        {
            return NotFound();
        }

        form.AvatarPath = editor.AvatarPath;

        SetPageMeta("Edit testimonial", "Testimonials");
        return View(nameof(Edit), form);
    }

    /// <summary>Puts the service's upload rejection under the avatar field.</summary>
    private void AddUploadError(AdminTestimonialSaveResult result)
    {
        if (result.AvatarError is not null)
        {
            ModelState.AddModelError(nameof(TestimonialFormViewModel.Avatar), result.AvatarError);
        }
    }

    /// <summary>Copies the stored record into the form.</summary>
    private static TestimonialFormViewModel ToForm(AdminTestimonialEditor editor) => new()
    {
        Id = editor.Id,
        AuthorName = editor.AuthorName,
        RoleOrOrganization = editor.RoleOrOrganization,
        Quote = editor.Quote,
        DisplayOrder = editor.DisplayOrder,
        IsActive = editor.IsActive,
        AvatarPath = editor.AvatarPath
    };

    /// <summary>Copies the form into the service input.</summary>
    private static AdminTestimonialInput ToInput(TestimonialFormViewModel form) => new(
        form.AuthorName,
        form.RoleOrOrganization,
        form.Quote,
        form.DisplayOrder,
        form.IsActive,
        form.Avatar,
        form.RemoveAvatar);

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
        AdminTestimonialStatusFilter.Active => "Active",
        AdminTestimonialStatusFilter.Inactive => "Inactive",
        _ => "All statuses"
    };

    /// <summary>
    /// Sets the page title and the Admin breadcrumb (DESIGN 9.9). The list page is the module's root, so it
    /// passes no parent and reads Admin > Testimonials; the two form pages read Admin > Testimonials > action.
    /// </summary>
    private void SetPageMeta(string title, string? parent = null)
    {
        ViewData["Title"] = title;
        ViewData["Breadcrumb"] = parent is null
            ? new[] { new BreadcrumbItem("Admin"), new BreadcrumbItem(title) }
            : new[] { new BreadcrumbItem("Admin"), new BreadcrumbItem(parent), new BreadcrumbItem(title) };
    }
}
