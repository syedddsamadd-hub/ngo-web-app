using E_project.Data;
using E_project.Helpers;
using E_project.Services;
using E_project.Services.Categories;
using E_project.Services.Causes;
using E_project.ViewModels.Admin;
using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Areas.Admin.Controllers;

/// <summary>
/// The Admin Causes module (DESIGN 8.5; TASKS P5-04 adds its causes list and form, P5-03 added the two
/// category pages). The two category actions are inherited from <see cref="CategoryAdminController"/>, so
/// the cause and programme category pages share one implementation. The Admin guard is repeated from the
/// dashboard (RULES Section 9.1): a guest is sent to Login and a signed-in non-admin sees the approved 403
/// page.
/// <para>
/// Causes are never deleted (RULES Section 7): deactivation hides the cause and its donation card from the
/// public pages and can be reversed. The raised amount and the progress bar are read from successful
/// donations and never stored.
/// </para>
/// </summary>
[Area("Admin")]
[Authorize(Roles = DbInitializer.AdminRole)]
public sealed class CausesController : CategoryAdminController
{
    /// <summary>The stored value of each status filter, as it appears in the query string.</summary>
    private const string StatusAll = "all";
    private const string StatusActive = "active";
    private const string StatusInactive = "inactive";

    private readonly IAdminCauseService _causeService;

    public CausesController(ICategoryAdminService categories, IAdminCauseService causeService)
        : base(categories)
    {
        _causeService = causeService;
    }

    protected override AdminCategoryKind Kind => AdminCategoryKind.Cause;

    protected override string ModuleName => "Causes";

    protected override string PageTitle => "Cause categories";

    protected override string UsageHeader => "Causes";

    protected override string TabsCurrent => "cause-categories";

    /// <summary>
    /// The causes list (DESIGN 8.5): the toolbar's search, status, cause-category, and NGO filters, the
    /// paged table with its progress bars, and the Create, Edit, and Activate/Deactivate actions.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(
        string? q,
        string? status,
        string? category,
        string? ngo,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var filter = ParseStatus(status);

        // The selects only offer records that exist, so an unknown value falls back to "all" instead of
        // producing an empty page that no choice in the bar can explain.
        var options = await _causeService.GetFormOptionsAsync(cancellationToken: cancellationToken);
        var categoryId = ParseOption(category, options.Categories);
        var ngoId = ParseOption(ngo, options.Ngos);

        var listing = await _causeService.GetListingAsync(
            new AdminCauseQuery(q, filter, categoryId, ngoId, page),
            cancellationToken);

        SetCausePageMeta("Causes");

        var rows = listing.Page.Items
            .Select(row => new CauseListRowModel(
                row.Id,
                row.Name,
                row.CategoryName,
                row.NgoName,
                Money.Format(row.TargetAmount),
                Money.Format(row.RaisedAmount),
                row.ProgressPercent,
                row.ImagePath,
                row.IsActive,
                StatusBadges.ForActive(row.IsActive),
                AdminUrl(nameof(Edit), row.Id),
                StatusActionUrl(row.Id, row.IsActive)))
            .ToList();

        var statusValue = StatusValue(filter);
        var clearFiltersUrl = Url.Action(nameof(Index), new { area = "Admin" });
        var indexUrl = clearFiltersUrl ?? "/Admin/Causes";

        // Every removal URL keeps the other filter values, so dropping one chip never resets the rest.
        var activeFilters = new List<FilterChip>();

        if (listing.Search is not null)
        {
            activeFilters.Add(new FilterChip(
                $"Search: {listing.Search}",
                Url.Action(nameof(Index), new
                {
                    area = "Admin",
                    status = statusValue,
                    category = CategoryValue(listing.CauseCategoryId),
                    ngo = NgoValue(listing.NgoId)
                }) ?? indexUrl));
        }

        if (filter != AdminCauseStatusFilter.All)
        {
            activeFilters.Add(new FilterChip(
                $"Status: {StatusLabel(filter)}",
                Url.Action(nameof(Index), new
                {
                    area = "Admin",
                    q = listing.Search,
                    category = CategoryValue(listing.CauseCategoryId),
                    ngo = NgoValue(listing.NgoId)
                }) ?? indexUrl));
        }

        if (listing.CauseCategoryId is int selectedCategory)
        {
            activeFilters.Add(new FilterChip(
                $"Category: {NameOf(options.Categories, selectedCategory)}",
                Url.Action(nameof(Index), new
                {
                    area = "Admin",
                    q = listing.Search,
                    status = statusValue,
                    ngo = NgoValue(listing.NgoId)
                }) ?? indexUrl));
        }

        if (listing.NgoId is int selectedNgo)
        {
            activeFilters.Add(new FilterChip(
                $"NGO: {NameOf(options.Ngos, selectedNgo)}",
                Url.Action(nameof(Index), new
                {
                    area = "Admin",
                    q = listing.Search,
                    status = statusValue,
                    category = CategoryValue(listing.CauseCategoryId)
                }) ?? indexUrl));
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
                        new FilterOption(StatusAll, "All statuses", filter == AdminCauseStatusFilter.All),
                        new FilterOption(StatusActive, "Active", filter == AdminCauseStatusFilter.Active),
                        new FilterOption(StatusInactive, "Inactive", filter == AdminCauseStatusFilter.Inactive)
                    },
                    statusValue),
                new FilterSelect(
                    "category",
                    "Cause category",
                    OptionList(options.Categories, "All categories", listing.CauseCategoryId?.ToString()),
                    CategoryValue(listing.CauseCategoryId)),
                new FilterSelect(
                    "ngo",
                    "NGO",
                    OptionList(options.Ngos, "All NGOs", listing.NgoId?.ToString()),
                    NgoValue(listing.NgoId))
            },
            searchName: "q",
            searchValue: listing.Search,
            searchLabel: "Search causes by name",
            searchPlaceholder: "Search causes by name",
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
                category = CategoryValue(listing.CauseCategoryId),
                ngo = NgoValue(listing.NgoId),
                page = number
            }) ?? indexUrl);

        return View(new CauseListViewModel
        {
            FilterBar = filterBar,
            Page = new PagedResult<CauseListRowModel>(
                rows,
                listing.Page.Page,
                listing.Page.PageSize,
                listing.Page.TotalCount),
            Pagination = pagination,
            ResultCountLabel = $"Showing {rows.Count} of {listing.Page.TotalCount} causes",
            ClearFiltersUrl = clearFiltersUrl,
            HasAnyCause = listing.TotalCauseCount > 0
        });
    }

    /// <summary>The empty create form (DESIGN 8.5).</summary>
    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var options = await _causeService.GetFormOptionsAsync(cancellationToken: cancellationToken);

        SetCausePageMeta("Add cause", "Causes");

        return View(new CauseFormViewModel
        {
            IsActive = true,
            CategoryOptions = ToOptionModels(options.Categories),
            NgoOptions = ToOptionModels(options.Ngos)
        });
    }

    /// <summary>
    /// Creates a cause. The image is validated by <c>IFileService</c>; a refused upload or a category or
    /// NGO that no longer exists writes nothing and its reason appears under that field.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create(CauseFormViewModel form, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return await CreatePageAsync(form, cancellationToken);
        }

        var result = await _causeService.CreateAsync(ToInput(form), cancellationToken);

        if (!result.Succeeded)
        {
            AddSaveErrors(result);
            return await CreatePageAsync(form, cancellationToken);
        }

        TempData["CauseSaved"] = "The cause was created.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>The edit form for one cause, or the friendly 404 page when it does not exist.</summary>
    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var editor = await _causeService.GetForEditAsync(id, cancellationToken);

        if (editor is null)
        {
            return NotFound();
        }

        var options = await _causeService.GetFormOptionsAsync(
            editor.CauseCategoryId,
            editor.NgoId,
            cancellationToken);

        SetCausePageMeta("Edit cause", "Causes");

        var form = ToForm(editor);
        form.CategoryOptions = ToOptionModels(options.Categories);
        form.NgoOptions = ToOptionModels(options.Ngos);

        return View(form);
    }

    /// <summary>Saves one cause. A replaced or removed image is deleted only after the save succeeds.</summary>
    [HttpPost]
    public async Task<IActionResult> Edit(
        [FromRoute] int id,
        [FromForm] CauseFormViewModel form,
        CancellationToken cancellationToken)
    {
        // The route id is authoritative. Form values bind before route values by default, so the id is
        // taken from the route explicitly: a tampered field in the body can never change which record
        // is written.
        form.Id = id;

        if (!ModelState.IsValid)
        {
            return await EditPageAsync(form, cancellationToken);
        }

        var result = await _causeService.UpdateAsync(id, ToInput(form), cancellationToken);

        if (result.NotFound)
        {
            return NotFound();
        }

        if (!result.Succeeded)
        {
            AddSaveErrors(result);
            return await EditPageAsync(form, cancellationToken);
        }

        TempData["CauseSaved"] = "The cause was updated.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Deactivates one cause (RULES Section 7: soft delete). The confirmation dialog on the list posts
    /// here with its anti-forgery token.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Deactivate(int id, CancellationToken cancellationToken)
    {
        if (!await _causeService.SetActiveAsync(id, isActive: false, cancellationToken))
        {
            return NotFound();
        }

        TempData["CauseSaved"] = "The cause is now inactive.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Activates one cause again, which puts it back on the public pages.</summary>
    [HttpPost]
    public async Task<IActionResult> Activate(int id, CancellationToken cancellationToken)
    {
        if (!await _causeService.SetActiveAsync(id, isActive: true, cancellationToken))
        {
            return NotFound();
        }

        TempData["CauseSaved"] = "The cause is now active.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Re-renders the create form after a failed submit, with what the Admin entered.</summary>
    private async Task<IActionResult> CreatePageAsync(
        CauseFormViewModel form,
        CancellationToken cancellationToken)
    {
        var options = await _causeService.GetFormOptionsAsync(
            form.CauseCategoryId > 0 ? form.CauseCategoryId : null,
            form.NgoId > 0 ? form.NgoId : null,
            cancellationToken);

        form.CategoryOptions = ToOptionModels(options.Categories);
        form.NgoOptions = ToOptionModels(options.Ngos);

        SetCausePageMeta("Add cause", "Causes");
        return View(nameof(Create), form);
    }

    /// <summary>
    /// Re-renders the edit form after a failed submit. The stored image comes from the database, so the
    /// preview still shows what is saved while a rejected file is explained under its field.
    /// </summary>
    private async Task<IActionResult> EditPageAsync(
        CauseFormViewModel form,
        CancellationToken cancellationToken)
    {
        var editor = await _causeService.GetForEditAsync(form.Id, cancellationToken);

        if (editor is null)
        {
            return NotFound();
        }

        var options = await _causeService.GetFormOptionsAsync(
            editor.CauseCategoryId,
            editor.NgoId,
            cancellationToken);

        form.ImagePath = editor.ImagePath;
        form.CategoryOptions = ToOptionModels(options.Categories);
        form.NgoOptions = ToOptionModels(options.Ngos);

        SetCausePageMeta("Edit cause", "Causes");
        return View(nameof(Edit), form);
    }

    /// <summary>Puts the service's rejection under the field it belongs to.</summary>
    private void AddSaveErrors(AdminCauseSaveResult result)
    {
        if (result.ImageError is not null)
        {
            ModelState.AddModelError(nameof(CauseFormViewModel.Image), result.ImageError);
        }

        if (result.UnknownCategory)
        {
            ModelState.AddModelError(
                nameof(CauseFormViewModel.CauseCategoryId),
                "Choose a cause category from the list.");
        }

        if (result.UnknownNgo)
        {
            ModelState.AddModelError(nameof(CauseFormViewModel.NgoId), "Choose an NGO from the list.");
        }
    }

    /// <summary>Copies the stored record into the form.</summary>
    private static CauseFormViewModel ToForm(AdminCauseEditor editor) => new()
    {
        Id = editor.Id,
        Name = editor.Name,
        CauseCategoryId = editor.CauseCategoryId,
        NgoId = editor.NgoId,
        Description = editor.Description,
        HowItHelps = editor.HowItHelps,
        TargetAmount = editor.TargetAmount,
        IsFeatured = editor.IsFeatured,
        IsActive = editor.IsActive,
        ImagePath = editor.ImagePath
    };

    /// <summary>Copies the form into the service input.</summary>
    private static AdminCauseInput ToInput(CauseFormViewModel form) => new(
        form.Name,
        form.CauseCategoryId,
        form.NgoId,
        form.Description,
        form.HowItHelps,
        form.TargetAmount,
        form.IsFeatured,
        form.IsActive,
        form.Image,
        form.RemoveImage);

    /// <summary>Turns the service's select records into the view's option records.</summary>
    private static IReadOnlyList<CauseOptionModel> ToOptionModels(IReadOnlyList<AdminCauseOption> options) =>
        options.Select(option => new CauseOptionModel(option.Id, option.Name, option.IsActive)).ToList();

    /// <summary>The option list of a filter select, with the "all" choice first.</summary>
    private static IReadOnlyList<FilterOption> OptionList(
        IReadOnlyList<AdminCauseOption> options,
        string allLabel,
        string? selectedId)
    {
        var items = new List<FilterOption> { new(string.Empty, allLabel, selectedId is null) };

        items.AddRange(options.Select(option => new FilterOption(
            option.Id.ToString(),
            option.IsActive ? option.Name : $"{option.Name} (inactive)",
            selectedId == option.Id.ToString())));

        return items;
    }

    /// <summary>The name of a chosen option, or a readable fallback when it is no longer offered.</summary>
    private static string NameOf(IReadOnlyList<AdminCauseOption> options, int id) =>
        options.FirstOrDefault(option => option.Id == id)?.Name ?? $"#{id}";

    /// <summary>Reads a select value, accepting only an id the bar is actually offering.</summary>
    private static int? ParseOption(string? value, IReadOnlyList<AdminCauseOption> options) =>
        int.TryParse(value, out var id) && options.Any(option => option.Id == id) ? id : null;

    /// <summary>The query-string value of a chosen category, or <c>null</c> for every category.</summary>
    private static string? CategoryValue(int? id) => id?.ToString();

    /// <summary>The query-string value of a chosen NGO, or <c>null</c> for every NGO.</summary>
    private static string? NgoValue(int? id) => id?.ToString();

    /// <summary>An Admin action destination built from routing, so no route is hard-coded.</summary>
    private string AdminUrl(string action, int id) =>
        Url.Action(action, new { area = "Admin", id }) ?? $"/Admin/Causes/{action}/{id}";

    /// <summary>The POST destination of the status action for one row.</summary>
    private string StatusActionUrl(int id, bool isActive) =>
        Url.Action(isActive ? nameof(Deactivate) : nameof(Activate), new { area = "Admin", id })
            ?? (isActive ? $"/Admin/Causes/Deactivate/{id}" : $"/Admin/Causes/Activate/{id}");

    /// <summary>Maps the query-string status value; an unknown value falls back to All.</summary>
    private static AdminCauseStatusFilter ParseStatus(string? status) => status?.Trim().ToLowerInvariant() switch
    {
        StatusActive => AdminCauseStatusFilter.Active,
        StatusInactive => AdminCauseStatusFilter.Inactive,
        _ => AdminCauseStatusFilter.All
    };

    /// <summary>The query-string value of a status filter.</summary>
    private static string StatusValue(AdminCauseStatusFilter filter) => filter switch
    {
        AdminCauseStatusFilter.Active => StatusActive,
        AdminCauseStatusFilter.Inactive => StatusInactive,
        _ => StatusAll
    };

    /// <summary>The label of a status filter, used on its removable chip.</summary>
    private static string StatusLabel(AdminCauseStatusFilter filter) => filter switch
    {
        AdminCauseStatusFilter.Active => "Active",
        AdminCauseStatusFilter.Inactive => "Inactive",
        _ => "All statuses"
    };

    /// <summary>
    /// Sets the page title and the Admin breadcrumb (DESIGN 9.9). The list page is the module's root, so
    /// it passes no parent and reads Admin > Causes; the two form pages read Admin > Causes > action.
    /// </summary>
    private void SetCausePageMeta(string title, string? parent = null)
    {
        ViewData["Title"] = title;
        ViewData["Breadcrumb"] = parent is null
            ? new[] { new BreadcrumbItem("Admin"), new BreadcrumbItem(title) }
            : new[] { new BreadcrumbItem("Admin"), new BreadcrumbItem(parent), new BreadcrumbItem(title) };
    }
}
