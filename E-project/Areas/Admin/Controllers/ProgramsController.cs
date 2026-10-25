using E_project.Data;
using E_project.Helpers;
using E_project.Services;
using E_project.Services.Categories;
using E_project.Services.Programs;
using E_project.ViewModels.Admin;
using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Areas.Admin.Controllers;

/// <summary>
/// The Admin Programmes module (DESIGN 8.6; TASKS P5-06). The two category actions are inherited from
/// <see cref="CategoryAdminController"/>, so the cause and programme category pages share one
/// implementation. The Admin guard is repeated from the dashboard (RULES Section 9.1): a guest is sent to
/// Login and a signed-in non-admin sees the approved 403 page.
/// <para>
/// Programmes are never deleted (RULES Section 7): deactivation hides the programme from the public
/// pages and can be reversed. The interests figure is counted from the stored interest rows and never
/// stored on the programme.
/// </para>
/// </summary>
[Area("Admin")]
[Authorize(Roles = DbInitializer.AdminRole)]
public sealed class ProgramsController : CategoryAdminController
{
    /// <summary>The stored value of each status filter, as it appears in the query string.</summary>
    private const string StatusAll = "all";
    private const string StatusActive = "active";
    private const string StatusInactive = "inactive";

    private readonly IAdminProgramService _programService;

    public ProgramsController(ICategoryAdminService categories, IAdminProgramService programService)
        : base(categories)
    {
        _programService = programService;
    }

    protected override AdminCategoryKind Kind => AdminCategoryKind.Program;

    protected override string ModuleName => "Programmes";

    protected override string PageTitle => "Programme categories";

    protected override string UsageHeader => "Programmes";

    protected override string TabsCurrent => "program-categories";

    /// <summary>
    /// The programmes list (DESIGN 8.6): the toolbar's search, status, programme-category, and NGO
    /// filters, the paged table with its interests count, and the Create, Edit, and Activate/Deactivate
    /// actions.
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
        var options = await _programService.GetFormOptionsAsync(cancellationToken: cancellationToken);
        var categoryId = ParseOption(category, options.Categories);
        var ngoId = ParseOption(ngo, options.Ngos);

        var listing = await _programService.GetListingAsync(
            new AdminProgramQuery(q, filter, categoryId, ngoId, page),
            cancellationToken);

        SetProgramPageMeta("Programmes");

        var rows = listing.Page.Items
            .Select(row => new ProgramListRowModel(
                row.Id,
                row.Name,
                row.CategoryName,
                row.NgoName,
                DateRange(row.StartDate, row.EndDate),
                row.Location,
                row.InterestCount,
                row.ImagePath,
                row.IsActive,
                StatusBadges.ForActive(row.IsActive),
                AdminUrl(nameof(Edit), row.Id),
                StatusActionUrl(row.Id, row.IsActive)))
            .ToList();

        var statusValue = StatusValue(filter);
        var clearFiltersUrl = Url.Action(nameof(Index), new { area = "Admin" });
        var indexUrl = clearFiltersUrl ?? "/Admin/Programs";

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
                    category = CategoryValue(listing.ProgramCategoryId),
                    ngo = NgoValue(listing.NgoId)
                }) ?? indexUrl));
        }

        if (filter != AdminProgramStatusFilter.All)
        {
            activeFilters.Add(new FilterChip(
                $"Status: {StatusLabel(filter)}",
                Url.Action(nameof(Index), new
                {
                    area = "Admin",
                    q = listing.Search,
                    category = CategoryValue(listing.ProgramCategoryId),
                    ngo = NgoValue(listing.NgoId)
                }) ?? indexUrl));
        }

        if (listing.ProgramCategoryId is int selectedCategory)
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
                    category = CategoryValue(listing.ProgramCategoryId)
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
                        new FilterOption(StatusAll, "All statuses", filter == AdminProgramStatusFilter.All),
                        new FilterOption(StatusActive, "Active", filter == AdminProgramStatusFilter.Active),
                        new FilterOption(StatusInactive, "Inactive", filter == AdminProgramStatusFilter.Inactive)
                    },
                    statusValue),
                new FilterSelect(
                    "category",
                    "Programme category",
                    OptionList(options.Categories, "All categories", listing.ProgramCategoryId?.ToString()),
                    CategoryValue(listing.ProgramCategoryId)),
                new FilterSelect(
                    "ngo",
                    "NGO",
                    OptionList(options.Ngos, "All NGOs", listing.NgoId?.ToString()),
                    NgoValue(listing.NgoId))
            },
            searchName: "q",
            searchValue: listing.Search,
            searchLabel: "Search programmes by name",
            searchPlaceholder: "Search programmes by name",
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
                category = CategoryValue(listing.ProgramCategoryId),
                ngo = NgoValue(listing.NgoId),
                page = number
            }) ?? indexUrl);

        return View(new ProgramListViewModel
        {
            FilterBar = filterBar,
            Page = new PagedResult<ProgramListRowModel>(
                rows,
                listing.Page.Page,
                listing.Page.PageSize,
                listing.Page.TotalCount),
            Pagination = pagination,
            ResultCountLabel = $"Showing {rows.Count} of {listing.Page.TotalCount} programmes",
            ClearFiltersUrl = clearFiltersUrl,
            HasAnyProgram = listing.TotalProgramCount > 0
        });
    }

    /// <summary>The empty create form (DESIGN 8.6).</summary>
    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var options = await _programService.GetFormOptionsAsync(cancellationToken: cancellationToken);

        SetProgramPageMeta("Add programme", "Programmes");

        return View(new ProgramFormViewModel
        {
            IsActive = true,
            StartDate = null,
            CategoryOptions = ToOptionModels(options.Categories),
            NgoOptions = ToOptionModels(options.Ngos)
        });
    }

    /// <summary>
    /// Creates a programme. The image is validated by <c>IFileService</c>; a refused upload or a category,
    /// NGO, or date range that fails validation writes nothing and its reason appears under that field.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create(ProgramFormViewModel form, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return await CreatePageAsync(form, cancellationToken);
        }

        var result = await _programService.CreateAsync(ToInput(form), cancellationToken);

        if (!result.Succeeded)
        {
            AddSaveErrors(result);
            return await CreatePageAsync(form, cancellationToken);
        }

        TempData["ProgramSaved"] = "The programme was created.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>The edit form for one programme, or the friendly 404 page when it does not exist.</summary>
    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var editor = await _programService.GetForEditAsync(id, cancellationToken);

        if (editor is null)
        {
            return NotFound();
        }

        var options = await _programService.GetFormOptionsAsync(
            editor.ProgramCategoryId,
            editor.NgoId,
            cancellationToken);

        SetProgramPageMeta("Edit programme", "Programmes");

        var form = ToForm(editor);
        form.CategoryOptions = ToOptionModels(options.Categories);
        form.NgoOptions = ToOptionModels(options.Ngos);

        return View(form);
    }

    /// <summary>Saves one programme. A replaced or removed image is deleted only after the save succeeds.</summary>
    [HttpPost]
    public async Task<IActionResult> Edit(
        [FromRoute] int id,
        [FromForm] ProgramFormViewModel form,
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

        var result = await _programService.UpdateAsync(id, ToInput(form), cancellationToken);

        if (result.NotFound)
        {
            return NotFound();
        }

        if (!result.Succeeded)
        {
            AddSaveErrors(result);
            return await EditPageAsync(form, cancellationToken);
        }

        TempData["ProgramSaved"] = "The programme was updated.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Deactivates one programme (RULES Section 7: soft delete). The confirmation dialog on the list posts
    /// here with its anti-forgery token.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Deactivate(int id, CancellationToken cancellationToken)
    {
        if (!await _programService.SetActiveAsync(id, isActive: false, cancellationToken))
        {
            return NotFound();
        }

        TempData["ProgramSaved"] = "The programme is now inactive.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Activates one programme again, which puts it back on the public pages.</summary>
    [HttpPost]
    public async Task<IActionResult> Activate(int id, CancellationToken cancellationToken)
    {
        if (!await _programService.SetActiveAsync(id, isActive: true, cancellationToken))
        {
            return NotFound();
        }

        TempData["ProgramSaved"] = "The programme is now active.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Re-renders the create form after a failed submit, with what the Admin entered.</summary>
    private async Task<IActionResult> CreatePageAsync(
        ProgramFormViewModel form,
        CancellationToken cancellationToken)
    {
        var options = await _programService.GetFormOptionsAsync(
            form.ProgramCategoryId > 0 ? form.ProgramCategoryId : null,
            form.NgoId > 0 ? form.NgoId : null,
            cancellationToken);

        form.CategoryOptions = ToOptionModels(options.Categories);
        form.NgoOptions = ToOptionModels(options.Ngos);

        SetProgramPageMeta("Add programme", "Programmes");
        return View(nameof(Create), form);
    }

    /// <summary>
    /// Re-renders the edit form after a failed submit. The stored image comes from the database, so the
    /// preview still shows what is saved while a rejected file is explained under its field.
    /// </summary>
    private async Task<IActionResult> EditPageAsync(
        ProgramFormViewModel form,
        CancellationToken cancellationToken)
    {
        var editor = await _programService.GetForEditAsync(form.Id, cancellationToken);

        if (editor is null)
        {
            return NotFound();
        }

        var options = await _programService.GetFormOptionsAsync(
            editor.ProgramCategoryId,
            editor.NgoId,
            cancellationToken);

        form.ImagePath = editor.ImagePath;
        form.CategoryOptions = ToOptionModels(options.Categories);
        form.NgoOptions = ToOptionModels(options.Ngos);

        SetProgramPageMeta("Edit programme", "Programmes");
        return View(nameof(Edit), form);
    }

    /// <summary>Puts the service's rejection under the field it belongs to.</summary>
    private void AddSaveErrors(AdminProgramSaveResult result)
    {
        if (result.ImageError is not null)
        {
            ModelState.AddModelError(nameof(ProgramFormViewModel.Image), result.ImageError);
        }

        if (result.UnknownCategory)
        {
            ModelState.AddModelError(
                nameof(ProgramFormViewModel.ProgramCategoryId),
                "Choose a programme category from the list.");
        }

        if (result.UnknownNgo)
        {
            ModelState.AddModelError(nameof(ProgramFormViewModel.NgoId), "Choose an NGO from the list.");
        }

        if (result.InvalidDates)
        {
            ModelState.AddModelError(
                nameof(ProgramFormViewModel.EndDate),
                "The end date cannot be before the start date.");
        }
    }

    /// <summary>Copies the stored record into the form.</summary>
    private static ProgramFormViewModel ToForm(AdminProgramEditor editor) => new()
    {
        Id = editor.Id,
        Name = editor.Name,
        ProgramCategoryId = editor.ProgramCategoryId,
        NgoId = editor.NgoId,
        Overview = editor.Overview,
        Goals = editor.Goals,
        WhoItHelps = editor.WhoItHelps,
        Activities = editor.Activities,
        StartDate = editor.StartDate,
        EndDate = editor.EndDate,
        Location = editor.Location,
        IsActive = editor.IsActive,
        ImagePath = editor.ImagePath
    };

    /// <summary>Copies the form into the service input.</summary>
    private static AdminProgramInput ToInput(ProgramFormViewModel form) => new(
        form.Name,
        form.ProgramCategoryId,
        form.NgoId,
        form.Overview,
        form.Goals,
        form.WhoItHelps,
        form.Activities,
        form.StartDate ?? default,
        form.EndDate,
        form.Location,
        form.IsActive,
        form.Image,
        form.RemoveImage);

    /// <summary>Turns the service's select records into the view's option records.</summary>
    private static IReadOnlyList<ProgramOptionModel> ToOptionModels(
        IReadOnlyList<AdminProgramOption> options) =>
        options.Select(option => new ProgramOptionModel(option.Id, option.Name, option.IsActive)).ToList();

    /// <summary>The option list of a filter select, with the "all" choice first.</summary>
    private static IReadOnlyList<FilterOption> OptionList(
        IReadOnlyList<AdminProgramOption> options,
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
    private static string NameOf(IReadOnlyList<AdminProgramOption> options, int id) =>
        options.FirstOrDefault(option => option.Id == id)?.Name ?? $"#{id}";

    /// <summary>Reads a select value, accepting only an id the bar is actually offering.</summary>
    private static int? ParseOption(string? value, IReadOnlyList<AdminProgramOption> options) =>
        int.TryParse(value, out var id) && options.Any(option => option.Id == id) ? id : null;

    /// <summary>The query-string value of a chosen category, or <c>null</c> for every category.</summary>
    private static string? CategoryValue(int? id) => id?.ToString();

    /// <summary>The query-string value of a chosen NGO, or <c>null</c> for every NGO.</summary>
    private static string? NgoValue(int? id) => id?.ToString();

    /// <summary>"25 Oct 2026" for a single day, otherwise "25 Oct 2026 - 28 Nov 2026".</summary>
    private static string DateRange(DateOnly start, DateOnly? end) =>
        end is not DateOnly endDate || endDate == start
            ? PakistanTime.FormatDate(start)
            : $"{PakistanTime.FormatDate(start)} - {PakistanTime.FormatDate(endDate)}";

    /// <summary>An Admin action destination built from routing, so no route is hard-coded.</summary>
    private string AdminUrl(string action, int id) =>
        Url.Action(action, new { area = "Admin", id }) ?? $"/Admin/Programs/{action}/{id}";

    /// <summary>The POST destination of the status action for one row.</summary>
    private string StatusActionUrl(int id, bool isActive) =>
        Url.Action(isActive ? nameof(Deactivate) : nameof(Activate), new { area = "Admin", id })
            ?? (isActive ? $"/Admin/Programs/Deactivate/{id}" : $"/Admin/Programs/Activate/{id}");

    /// <summary>Maps the query-string status value; an unknown value falls back to All.</summary>
    private static AdminProgramStatusFilter ParseStatus(string? status) => status?.Trim().ToLowerInvariant() switch
    {
        StatusActive => AdminProgramStatusFilter.Active,
        StatusInactive => AdminProgramStatusFilter.Inactive,
        _ => AdminProgramStatusFilter.All
    };

    /// <summary>The query-string value of a status filter.</summary>
    private static string StatusValue(AdminProgramStatusFilter filter) => filter switch
    {
        AdminProgramStatusFilter.Active => StatusActive,
        AdminProgramStatusFilter.Inactive => StatusInactive,
        _ => StatusAll
    };

    /// <summary>The label of a status filter, used on its removable chip.</summary>
    private static string StatusLabel(AdminProgramStatusFilter filter) => filter switch
    {
        AdminProgramStatusFilter.Active => "Active",
        AdminProgramStatusFilter.Inactive => "Inactive",
        _ => "All statuses"
    };

    /// <summary>
    /// Sets the page title and the Admin breadcrumb (DESIGN 9.9). The list page is the module's root, so
    /// it passes no parent and reads Admin > Programmes; the two form pages read Admin > Programmes > action.
    /// </summary>
    private void SetProgramPageMeta(string title, string? parent = null)
    {
        ViewData["Title"] = title;
        ViewData["Breadcrumb"] = parent is null
            ? new[] { new BreadcrumbItem("Admin"), new BreadcrumbItem(title) }
            : new[] { new BreadcrumbItem("Admin"), new BreadcrumbItem(parent), new BreadcrumbItem(title) };
    }
}
