using E_project.Data;
using E_project.Helpers;
using E_project.Services;
using E_project.Services.Partners;
using E_project.ViewModels.Admin;
using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Areas.Admin.Controllers;

/// <summary>
/// The Admin Partners module (DESIGN 8.7; TASKS P5-07): the list, the create and edit forms with the logo
/// upload, and the permanent delete. It carries the Admin guard the dashboard established (RULES Section
/// 9.1): a guest is sent to Login and a signed-in non-admin sees the approved 403 page.
/// <para>
/// DESIGN 8.7 is one of the content modules that allows a permanent delete, behind the shared confirmation
/// dialog; the stored logo is removed with the row. The website is stored only when it is an absolute http
/// or https address, so the public card can render it as a link.
/// </para>
/// </summary>
[Area("Admin")]
[Authorize(Roles = DbInitializer.AdminRole)]
public sealed class PartnersController : Controller
{
    /// <summary>The stored value of each status filter, as it appears in the query string.</summary>
    private const string StatusAll = "all";
    private const string StatusActive = "active";
    private const string StatusInactive = "inactive";

    private readonly IAdminPartnerService _partnerService;

    public PartnersController(IAdminPartnerService partnerService)
    {
        _partnerService = partnerService;
    }

    /// <summary>
    /// The partners list (DESIGN 8.7): the toolbar's search and status filters, the paged table, and the
    /// Create, Edit, and Delete actions.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(
        string? q,
        string? status,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var filter = ParseStatus(status);
        var listing = await _partnerService.GetListingAsync(
            new AdminPartnerQuery(q, filter, page),
            cancellationToken);

        SetPageMeta("Partners");

        var rows = listing.Page.Items
            .Select(row => new PartnerListRowModel(
                row.Id,
                row.Name,
                row.PartnershipType,
                row.WebsiteUrl,
                row.Description,
                row.LogoPath,
                Initials(row.Name),
                row.IsActive,
                StatusBadges.ForActive(row.IsActive),
                AdminUrl(nameof(Edit), row.Id),
                AdminUrl(nameof(Delete), row.Id)))
            .ToList();

        var statusValue = StatusValue(filter);
        var clearFiltersUrl = Url.Action(nameof(Index), new { area = "Admin" });
        var indexUrl = clearFiltersUrl ?? "/Admin/Partners";

        // Every removal URL keeps the other filter value, so removing one chip never resets the rest.
        var activeFilters = new List<FilterChip>();

        if (listing.Search is not null)
        {
            activeFilters.Add(new FilterChip(
                $"Search: {listing.Search}",
                Url.Action(nameof(Index), new { area = "Admin", status = statusValue }) ?? indexUrl));
        }

        if (filter != AdminPartnerStatusFilter.All)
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
                        new FilterOption(StatusAll, "All statuses", filter == AdminPartnerStatusFilter.All),
                        new FilterOption(StatusActive, "Active", filter == AdminPartnerStatusFilter.Active),
                        new FilterOption(StatusInactive, "Inactive", filter == AdminPartnerStatusFilter.Inactive)
                    },
                    statusValue)
            },
            searchName: "q",
            searchValue: listing.Search,
            searchLabel: "Search partners by name",
            searchPlaceholder: "Search partners by name",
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

        return View(new PartnerListViewModel
        {
            FilterBar = filterBar,
            Page = new PagedResult<PartnerListRowModel>(
                rows,
                listing.Page.Page,
                listing.Page.PageSize,
                listing.Page.TotalCount),
            Pagination = pagination,
            ResultCountLabel = $"Showing {rows.Count} of {listing.Page.TotalCount} partners",
            ClearFiltersUrl = clearFiltersUrl,
            HasAnyPartner = listing.TotalPartnerCount > 0
        });
    }

    /// <summary>The empty create form (DESIGN 8.7).</summary>
    [HttpGet]
    public IActionResult Create()
    {
        SetPageMeta("Add partner", "Partners");
        return View(new PartnerFormViewModel { IsActive = true });
    }

    /// <summary>
    /// Creates a partner. The logo is validated by <c>IFileService</c>; a refused upload or an invalid
    /// website writes nothing and its reason appears under that field.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create(
        PartnerFormViewModel form,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return CreatePage(form);
        }

        var result = await _partnerService.CreateAsync(ToInput(form), cancellationToken);

        if (!result.Succeeded)
        {
            AddSaveErrors(result);
            return CreatePage(form);
        }

        TempData["PartnerSaved"] = "The partner was created.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>The edit form for one partner, or the friendly 404 page when it does not exist.</summary>
    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var editor = await _partnerService.GetForEditAsync(id, cancellationToken);

        if (editor is null)
        {
            return NotFound();
        }

        SetPageMeta("Edit partner", "Partners");
        return View(ToForm(editor));
    }

    /// <summary>Saves one partner. A replaced or removed logo is deleted only after the save.</summary>
    [HttpPost]
    public async Task<IActionResult> Edit(
        [FromRoute] int id,
        [FromForm] PartnerFormViewModel form,
        CancellationToken cancellationToken)
    {
        // The route id is authoritative. Form values bind before route values by default, so the id is
        // taken from the route explicitly: a tampered field in the body can never change which record is
        // written (the defect P5-04 fixed for causes).
        form.Id = id;

        if (!ModelState.IsValid)
        {
            return await EditPageAsync(form, cancellationToken);
        }

        var result = await _partnerService.UpdateAsync(id, ToInput(form), cancellationToken);

        if (result.NotFound)
        {
            return NotFound();
        }

        if (!result.Succeeded)
        {
            AddSaveErrors(result);
            return await EditPageAsync(form, cancellationToken);
        }

        TempData["PartnerSaved"] = "The partner was updated.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Deletes one partner permanently (DESIGN 8.7 allows it, with confirmation). The confirmation dialog on
    /// the list posts here with its anti-forgery token, and the stored logo is removed.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (!await _partnerService.DeleteAsync(id, cancellationToken))
        {
            return NotFound();
        }

        TempData["PartnerSaved"] = "The partner was deleted.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Re-renders the create form after a failed submit, with what the Admin entered.</summary>
    private IActionResult CreatePage(PartnerFormViewModel form)
    {
        SetPageMeta("Add partner", "Partners");
        return View(nameof(Create), form);
    }

    /// <summary>
    /// Re-renders the edit form after a failed submit. The stored logo comes from the database, so the
    /// preview still shows what is saved while a rejected file is explained under its field.
    /// </summary>
    private async Task<IActionResult> EditPageAsync(
        PartnerFormViewModel form,
        CancellationToken cancellationToken)
    {
        var editor = await _partnerService.GetForEditAsync(form.Id, cancellationToken);

        if (editor is null)
        {
            return NotFound();
        }

        form.LogoPath = editor.LogoPath;

        SetPageMeta("Edit partner", "Partners");
        return View(nameof(Edit), form);
    }

    /// <summary>Puts the service's rejection under the field it belongs to.</summary>
    private void AddSaveErrors(AdminPartnerSaveResult result)
    {
        if (result.LogoError is not null)
        {
            ModelState.AddModelError(nameof(PartnerFormViewModel.Logo), result.LogoError);
        }

        if (result.InvalidWebsite)
        {
            ModelState.AddModelError(
                nameof(PartnerFormViewModel.WebsiteUrl),
                "Enter a full website address starting with http:// or https://.");
        }
    }

    /// <summary>Copies the stored record into the form.</summary>
    private static PartnerFormViewModel ToForm(AdminPartnerEditor editor) => new()
    {
        Id = editor.Id,
        Name = editor.Name,
        PartnershipType = editor.PartnershipType,
        WebsiteUrl = editor.WebsiteUrl,
        Description = editor.Description,
        IsActive = editor.IsActive,
        LogoPath = editor.LogoPath
    };

    /// <summary>Copies the form into the service input.</summary>
    private static AdminPartnerInput ToInput(PartnerFormViewModel form) => new(
        form.Name,
        form.PartnershipType,
        form.WebsiteUrl,
        form.Description,
        form.IsActive,
        form.Logo,
        form.RemoveLogo);

    /// <summary>The two-letter stand-in the list shows while no logo is stored (DESIGN 8.7).</summary>
    private static string Initials(string name)
    {
        var words = (name ?? string.Empty)
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (words.Length == 0)
        {
            return "P";
        }

        if (words.Length == 1)
        {
            return words[0].Length >= 2 ? words[0][..2].ToUpperInvariant() : words[0].ToUpperInvariant();
        }

        return string.Concat(words[0][..1], words[1][..1]).ToUpperInvariant();
    }

    /// <summary>An Admin action destination built from routing, so no route is hard-coded.</summary>
    private string AdminUrl(string action, int id) =>
        Url.Action(action, new { area = "Admin", id }) ?? $"/Admin/Partners/{action}/{id}";

    /// <summary>Maps the query-string status value; an unknown value falls back to All.</summary>
    private static AdminPartnerStatusFilter ParseStatus(string? status) =>
        status?.Trim().ToLowerInvariant() switch
        {
            StatusActive => AdminPartnerStatusFilter.Active,
            StatusInactive => AdminPartnerStatusFilter.Inactive,
            _ => AdminPartnerStatusFilter.All
        };

    /// <summary>The query-string value of a status filter.</summary>
    private static string StatusValue(AdminPartnerStatusFilter filter) => filter switch
    {
        AdminPartnerStatusFilter.Active => StatusActive,
        AdminPartnerStatusFilter.Inactive => StatusInactive,
        _ => StatusAll
    };

    /// <summary>The label of a status filter, used on its removable chip.</summary>
    private static string StatusLabel(AdminPartnerStatusFilter filter) => filter switch
    {
        AdminPartnerStatusFilter.Active => "Active",
        AdminPartnerStatusFilter.Inactive => "Inactive",
        _ => "All statuses"
    };

    /// <summary>
    /// Sets the page title and the Admin breadcrumb (DESIGN 9.9). The list page is the module's root, so it
    /// passes no parent and reads Admin > Partners; the two form pages read Admin > Partners > action.
    /// </summary>
    private void SetPageMeta(string title, string? parent = null)
    {
        ViewData["Title"] = title;
        ViewData["Breadcrumb"] = parent is null
            ? new[] { new BreadcrumbItem("Admin"), new BreadcrumbItem(title) }
            : new[] { new BreadcrumbItem("Admin"), new BreadcrumbItem(parent), new BreadcrumbItem(title) };
    }
}
