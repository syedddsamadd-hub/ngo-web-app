using E_project.Data;
using E_project.Helpers;
using E_project.Services;
using E_project.Services.Ngos;
using E_project.ViewModels.Admin;
using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Areas.Admin.Controllers;

/// <summary>
/// The Admin NGO module (DESIGN 8.4; TASKS P5-02): the list, the create and edit forms with their logo
/// and cover uploads, and the activate/deactivate actions. It carries the Admin guard the dashboard
/// established (RULES Section 9.1): a guest is sent to Login and a signed-in non-admin sees the approved
/// 403 page.
/// <para>
/// NGOs are never deleted (RULES Section 7); deactivation hides the NGO and its causes, programmes, and
/// gallery items from the public pages, and it can be reversed.
/// </para>
/// </summary>
[Area("Admin")]
[Authorize(Roles = DbInitializer.AdminRole)]
public sealed class NGOsController : Controller
{
    /// <summary>The stored value of each status filter, as it appears in the query string.</summary>
    private const string StatusAll = "all";
    private const string StatusActive = "active";
    private const string StatusInactive = "inactive";

    private readonly INgoAdminService _ngoService;

    public NGOsController(INgoAdminService ngoService)
    {
        _ngoService = ngoService;
    }

    /// <summary>
    /// The NGO list (DESIGN 8.4): the toolbar's search and status filters, the paged table, and the
    /// Create, Edit, and Activate/Deactivate actions.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(
        string? q,
        string? status,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var filter = ParseStatus(status);
        var listing = await _ngoService.GetListingAsync(new AdminNgoQuery(q, filter, page), cancellationToken);

        SetPageMeta("NGOs", "NGOs");

        var rows = listing.Page.Items
            .Select(row => new NgoListRowModel(
                row.Id,
                row.Name,
                row.City,
                string.IsNullOrWhiteSpace(row.RegistrationNumber) ? "—" : row.RegistrationNumber,
                Initials(row.Name),
                row.LogoPath,
                row.ActiveCauseCount,
                row.ProgrammeCount,
                row.IsActive,
                StatusBadges.ForActive(row.IsActive),
                AdminUrl(nameof(Edit), row.Id),
                StatusActionUrl(row.Id, row.IsActive)))
            .ToList();

        // Every URL keeps the other filter values, so removing one chip never resets the rest.
        var statusValue = StatusValue(filter);
        var clearFiltersUrl = Url.Action(nameof(Index), new { area = "Admin" });

        var activeFilters = new List<FilterChip>();
        if (listing.Search is not null)
        {
            activeFilters.Add(new FilterChip(
                $"Search: {listing.Search}",
                Url.Action(nameof(Index), new { area = "Admin", status = statusValue }) ?? clearFiltersUrl ?? "/Admin/NGOs"));
        }

        if (filter != AdminNgoStatusFilter.All)
        {
            activeFilters.Add(new FilterChip(
                $"Status: {StatusLabel(filter)}",
                Url.Action(nameof(Index), new { area = "Admin", q = listing.Search }) ?? clearFiltersUrl ?? "/Admin/NGOs"));
        }

        var filterBar = new FilterBarModel(
            actionUrl: Url.Action(nameof(Index), new { area = "Admin" }) ?? "/Admin/NGOs",
            selects: new[]
            {
                new FilterSelect(
                    "status",
                    "Status",
                    new[]
                    {
                        new FilterOption(StatusAll, "All statuses", filter == AdminNgoStatusFilter.All),
                        new FilterOption(StatusActive, "Active", filter == AdminNgoStatusFilter.Active),
                        new FilterOption(StatusInactive, "Inactive", filter == AdminNgoStatusFilter.Inactive)
                    },
                    statusValue)
            },
            searchName: "q",
            searchValue: listing.Search,
            searchLabel: "Search NGOs by name",
            searchPlaceholder: "Search NGOs by name",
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
            }) ?? "/Admin/NGOs");

        return View(new NgoListViewModel
        {
            FilterBar = filterBar,
            Page = new PagedResult<NgoListRowModel>(
                rows,
                listing.Page.Page,
                listing.Page.PageSize,
                listing.Page.TotalCount),
            Pagination = pagination,
            ResultCountLabel = $"Showing {rows.Count} of {listing.Page.TotalCount} NGOs",
            ClearFiltersUrl = clearFiltersUrl,
            HasAnyNgo = listing.TotalNgoCount > 0
        });
    }

    /// <summary>The empty create form (DESIGN 8.4).</summary>
    [HttpGet]
    public IActionResult Create()
    {
        SetPageMeta("Add NGO", "Add NGO");
        return View(new NgoFormViewModel { IsActive = true });
    }

    /// <summary>
    /// Creates an NGO. The images are validated by <c>IFileService</c>; a refused upload writes nothing
    /// and its reason appears under that field.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create(NgoFormViewModel form, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return CreatePage(form);
        }

        var result = await _ngoService.CreateAsync(ToInput(form), cancellationToken);

        if (!result.Succeeded)
        {
            AddUploadErrors(result);
            return CreatePage(form);
        }

        TempData["NgoSaved"] = "The NGO was created.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>The edit form for one NGO, or the friendly 404 page when it does not exist.</summary>
    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var editor = await _ngoService.GetForEditAsync(id, cancellationToken);

        if (editor is null)
        {
            return NotFound();
        }

        SetPageMeta("Edit NGO", editor.Name);
        return View(ToForm(editor));
    }

    /// <summary>Saves one NGO. A replaced or removed image is deleted only after the save succeeds.</summary>
    [HttpPost]
    public async Task<IActionResult> Edit(int id, NgoFormViewModel form, CancellationToken cancellationToken)
    {
        // The route id is authoritative; a tampered hidden field never changes which record is written.
        form.Id = id;

        if (!ModelState.IsValid)
        {
            return await EditPageAsync(form, cancellationToken);
        }

        var result = await _ngoService.UpdateAsync(id, ToInput(form), cancellationToken);

        if (result.NotFound)
        {
            return NotFound();
        }

        if (!result.Succeeded)
        {
            AddUploadErrors(result);
            return await EditPageAsync(form, cancellationToken);
        }

        TempData["NgoSaved"] = "The NGO was updated.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Deactivates one NGO (RULES Section 7: soft delete). The confirmation dialog on the list posts
    /// here with its anti-forgery token.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Deactivate(int id, CancellationToken cancellationToken)
    {
        if (!await _ngoService.SetActiveAsync(id, isActive: false, cancellationToken))
        {
            return NotFound();
        }

        TempData["NgoSaved"] = "The NGO is now inactive.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Activates one NGO again, which puts it back on the public pages.</summary>
    [HttpPost]
    public async Task<IActionResult> Activate(int id, CancellationToken cancellationToken)
    {
        if (!await _ngoService.SetActiveAsync(id, isActive: true, cancellationToken))
        {
            return NotFound();
        }

        TempData["NgoSaved"] = "The NGO is now active.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Re-renders the create form after a failed submit, with what the Admin entered.</summary>
    private IActionResult CreatePage(NgoFormViewModel form)
    {
        SetPageMeta("Add NGO", "Add NGO");
        return View(nameof(Create), form);
    }

    /// <summary>
    /// Re-renders the edit form after a failed submit. The stored image paths come from the database, so
    /// the previews still show what is saved while a rejected file is explained under its field.
    /// </summary>
    private async Task<IActionResult> EditPageAsync(
        NgoFormViewModel form,
        CancellationToken cancellationToken)
    {
        var editor = await _ngoService.GetForEditAsync(form.Id, cancellationToken);

        if (editor is null)
        {
            return NotFound();
        }

        form.LogoPath = editor.LogoPath;
        form.CoverImagePath = editor.CoverImagePath;

        SetPageMeta("Edit NGO", editor.Name);
        return View(nameof(Edit), form);
    }

    /// <summary>Puts the service's upload rejection under the image field it belongs to.</summary>
    private void AddUploadErrors(AdminNgoSaveResult result)
    {
        if (result.LogoError is not null)
        {
            ModelState.AddModelError(nameof(NgoFormViewModel.Logo), result.LogoError);
        }

        if (result.CoverError is not null)
        {
            ModelState.AddModelError(nameof(NgoFormViewModel.Cover), result.CoverError);
        }
    }

    /// <summary>Copies the stored record into the form.</summary>
    private static NgoFormViewModel ToForm(AdminNgoEditor editor) => new()
    {
        Id = editor.Id,
        Name = editor.Name,
        Description = editor.Description,
        ContactEmail = editor.ContactEmail,
        ContactPhone = editor.ContactPhone,
        Address = editor.Address,
        City = editor.City,
        Province = editor.Province,
        RegistrationNumber = editor.RegistrationNumber,
        IsActive = editor.IsActive,
        LogoPath = editor.LogoPath,
        CoverImagePath = editor.CoverImagePath
    };

    /// <summary>Copies the form into the service input.</summary>
    private static AdminNgoInput ToInput(NgoFormViewModel form) => new(
        form.Name,
        form.Description,
        form.ContactEmail,
        form.ContactPhone,
        form.Address,
        form.City,
        form.Province,
        form.RegistrationNumber,
        form.IsActive,
        form.Logo,
        form.Cover,
        form.RemoveLogo,
        form.RemoveCover);

    /// <summary>The two-letter stand-in the list shows while no logo is stored (DESIGN 8.4).</summary>
    private static string Initials(string name)
    {
        var words = (name ?? string.Empty)
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (words.Length == 0)
        {
            return "N";
        }

        if (words.Length == 1)
        {
            return words[0].Length >= 2 ? words[0][..2].ToUpperInvariant() : words[0].ToUpperInvariant();
        }

        return string.Concat(words[0][..1], words[1][..1]).ToUpperInvariant();
    }

    /// <summary>An Admin action destination built from routing, so no route is hard-coded.</summary>
    private string AdminUrl(string action, int id) =>
        Url.Action(action, new { area = "Admin", id }) ?? $"/Admin/NGOs/{action}/{id}";

    /// <summary>The POST destination of the status action for one row.</summary>
    private string StatusActionUrl(int id, bool isActive) =>
        Url.Action(isActive ? nameof(Deactivate) : nameof(Activate), new { area = "Admin", id })
            ?? (isActive ? $"/Admin/NGOs/Deactivate/{id}" : $"/Admin/NGOs/Activate/{id}");

    /// <summary>Maps the query-string status value; an unknown value falls back to All.</summary>
    private static AdminNgoStatusFilter ParseStatus(string? status) => status?.Trim().ToLowerInvariant() switch
    {
        StatusActive => AdminNgoStatusFilter.Active,
        StatusInactive => AdminNgoStatusFilter.Inactive,
        _ => AdminNgoStatusFilter.All
    };

    /// <summary>The query-string value of a status filter.</summary>
    private static string StatusValue(AdminNgoStatusFilter filter) => filter switch
    {
        AdminNgoStatusFilter.Active => StatusActive,
        AdminNgoStatusFilter.Inactive => StatusInactive,
        _ => StatusAll
    };

    /// <summary>The label of a status filter, used on its removable chip.</summary>
    private static string StatusLabel(AdminNgoStatusFilter filter) => filter switch
    {
        AdminNgoStatusFilter.Active => "Active",
        AdminNgoStatusFilter.Inactive => "Inactive",
        _ => "All statuses"
    };

    /// <summary>Sets the page title and the Admin breadcrumb (DESIGN 9.9).</summary>
    private void SetPageMeta(string title, string currentPage)
    {
        ViewData["Title"] = title;
        ViewData["Breadcrumb"] = new[]
        {
            new BreadcrumbItem("Admin"),
            new BreadcrumbItem(currentPage)
        };
    }
}
