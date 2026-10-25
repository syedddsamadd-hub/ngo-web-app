using E_project.Data;
using E_project.Helpers;
using E_project.Services;
using E_project.Services.Help;
using E_project.ViewModels.Admin;
using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Areas.Admin.Controllers;

/// <summary>
/// The Admin FAQ module (DESIGN 8.10; TASKS P5-11): the question list with its filters, the FAQ create and
/// edit forms, the category list, and the publish and delete actions. It carries the Admin guard the
/// dashboard established (RULES Section 9.1): a guest is sent to Login and a signed-in non-admin sees the
/// approved 403 page.
/// <para>
/// The Help Centre reads these rows through its own service, so a save, a publish, or a delete here is
/// visible on the public page at its next request. An FAQ may be deleted permanently, but a category only
/// while it has no FAQs (RULES Section 7); otherwise it is unpublished.
/// </para>
/// </summary>
[Area("Admin")]
[Authorize(Roles = DbInitializer.AdminRole)]
public sealed class FaqsController : Controller
{
    /// <summary>The query-string value of each status filter.</summary>
    private const string StatusAll = "all";
    private const string StatusPublished = "published";
    private const string StatusUnpublished = "unpublished";

    /// <summary>The longest Admin search term, matching the other Admin lists.</summary>
    private const int MaxSearchLength = 100;

    private readonly IAdminFaqService _faqService;

    public FaqsController(IAdminFaqService faqService)
    {
        _faqService = faqService;
    }

    /// <summary>
    /// The FAQ list (DESIGN 8.10): the toolbar's search, status, and category filters, the paged table with
    /// question, category, Common flag, order, and status, and the Edit, Publish/Unpublish, and Delete actions.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(
        string? q,
        string? status,
        string? category,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var statusFilter = ParseStatus(status);
        var options = await _faqService.GetFormOptionsAsync(cancellationToken);

        // The selects only offer records that exist, so an unknown value falls back to "all" instead of
        // producing an empty page that no choice in the bar can explain.
        var categoryId = ParseCategory(category, options.Categories);
        var search = NormalizeSearch(q);

        var listing = await _faqService.GetFaqsAsync(
            new AdminFaqQuery(search, statusFilter, categoryId, page),
            cancellationToken);

        SetPageMeta("FAQs");

        var rows = listing.Page.Items
            .Select(row => new FaqListRowModel(
                row.Id,
                row.Question,
                row.CategoryName,
                row.IsCommon,
                row.DisplayOrder,
                row.IsPublished,
                StatusBadges.ForPublished(row.IsPublished),
                AdminUrl(nameof(Edit), row.Id),
                AdminUrl(nameof(Delete), row.Id),
                AdminUrl(row.IsPublished ? nameof(Unpublish) : nameof(Publish), row.Id)))
            .ToList();

        var statusValue = StatusValue(statusFilter);
        var indexUrl = Url.Action(nameof(Index), new { area = "Admin" }) ?? "/Admin/Faqs";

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
                    category = CategoryValue(listing.CategoryId)
                }) ?? indexUrl));
        }

        if (statusFilter != AdminFaqStatusFilter.All)
        {
            activeFilters.Add(new FilterChip(
                $"Status: {StatusLabel(statusFilter)}",
                Url.Action(nameof(Index), new
                {
                    area = "Admin",
                    q = listing.Search,
                    category = CategoryValue(listing.CategoryId)
                }) ?? indexUrl));
        }

        if (listing.CategoryId is int selectedCategory)
        {
            activeFilters.Add(new FilterChip(
                $"Category: {NameOf(options.Categories, selectedCategory)}",
                Url.Action(nameof(Index), new
                {
                    area = "Admin",
                    q = listing.Search,
                    status = statusValue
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
                        new FilterOption(StatusAll, "All FAQs", statusFilter == AdminFaqStatusFilter.All),
                        new FilterOption(StatusPublished, "Published", statusFilter == AdminFaqStatusFilter.Published),
                        new FilterOption(StatusUnpublished, "Unpublished", statusFilter == AdminFaqStatusFilter.Unpublished)
                    },
                    statusValue),
                new FilterSelect(
                    "category",
                    "Category",
                    CategoryOptionList(options.Categories, "All categories", categoryId?.ToString()),
                    CategoryValue(categoryId))
            },
            searchName: "q",
            searchValue: listing.Search,
            searchLabel: "Search FAQs by question",
            searchPlaceholder: "Search by question",
            clearUrl: indexUrl,
            activeFilters: activeFilters);

        var pagination = new PaginationModel(
            listing.Page.Page,
            listing.Page.TotalPages,
            number => Url.Action(nameof(Index), new
            {
                area = "Admin",
                q = listing.Search,
                status = statusValue,
                category = CategoryValue(listing.CategoryId),
                page = number
            }) ?? indexUrl);

        return View(new FaqListViewModel
        {
            FilterBar = filterBar,
            Page = new PagedResult<FaqListRowModel>(
                rows,
                listing.Page.Page,
                listing.Page.PageSize,
                listing.Page.TotalCount),
            Pagination = pagination,
            ResultCountLabel = $"Showing {rows.Count} of {listing.Page.TotalCount} FAQs",
            ClearFiltersUrl = activeFilters.Count > 0 ? indexUrl : null,
            HasAnyItem = listing.TotalItemCount > 0
        });
    }

    /// <summary>The empty create form (DESIGN 8.10), with the next free display order.</summary>
    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var options = await _faqService.GetFormOptionsAsync(cancellationToken);

        SetPageMeta("Add FAQ", "FAQs");
        return View("Form", new FaqFormViewModel
        {
            DisplayOrder = options.NextDisplayOrder,
            IsPublished = true,
            Categories = ToChoices(options.Categories)
        });
    }

    /// <summary>
    /// Creates an FAQ. An empty field or a category that is not in the list writes nothing and its reason
    /// appears under that field.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromForm] FaqFormViewModel form,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return await CreatePageAsync(form, cancellationToken);
        }

        var result = await _faqService.CreateFaqAsync(ToInput(form), cancellationToken);

        if (result.UnknownCategory)
        {
            ModelState.AddModelError(nameof(FaqFormViewModel.FaqCategoryId), UnknownCategoryMessage);
            return await CreatePageAsync(form, cancellationToken);
        }

        if (!result.Succeeded)
        {
            return NotFound();
        }

        TempData["FaqSaved"] = "The FAQ was created.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>The edit form for one FAQ, or the friendly 404 page when it does not exist.</summary>
    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var editor = await _faqService.GetFaqAsync(id, cancellationToken);

        if (editor is null)
        {
            return NotFound();
        }

        var form = ToForm(editor);
        await LoadCategoriesAsync(form, cancellationToken);

        SetPageMeta("Edit FAQ", "FAQs");
        return View("Form", form);
    }

    /// <summary>Saves one FAQ; the route id is authoritative, so a tampered field cannot change the record.</summary>
    [HttpPost]
    public async Task<IActionResult> Edit(
        [FromRoute] int id,
        [FromForm] FaqFormViewModel form,
        CancellationToken cancellationToken)
    {
        form.Id = id;

        if (!ModelState.IsValid)
        {
            return await EditPageAsync(form, cancellationToken);
        }

        var result = await _faqService.UpdateFaqAsync(id, ToInput(form), cancellationToken);

        if (result.NotFound)
        {
            return NotFound();
        }

        if (result.UnknownCategory)
        {
            ModelState.AddModelError(nameof(FaqFormViewModel.FaqCategoryId), UnknownCategoryMessage);
            return await EditPageAsync(form, cancellationToken);
        }

        if (!result.Succeeded)
        {
            return NotFound();
        }

        TempData["FaqSaved"] = "The FAQ was updated.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Deletes one FAQ permanently (RULES Section 7), behind the shared confirmation dialog.</summary>
    [HttpPost]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (!await _faqService.DeleteFaqAsync(id, cancellationToken))
        {
            return NotFound();
        }

        TempData["FaqSaved"] = "The FAQ was deleted.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Publishes one FAQ, which puts it back on the Help Centre.</summary>
    [HttpPost]
    public Task<IActionResult> Publish(int id, CancellationToken cancellationToken) =>
        SetFaqPublishedAsync(id, isPublished: true, "The FAQ is now published.", cancellationToken);

    /// <summary>Unpublishes one FAQ, which hides it from the Help Centre without deleting it.</summary>
    [HttpPost]
    public Task<IActionResult> Unpublish(int id, CancellationToken cancellationToken) =>
        SetFaqPublishedAsync(id, isPublished: false, "The FAQ is now unpublished.", cancellationToken);

    /// <summary>The FAQ category list (DESIGN 8.10): name, order, FAQ count, and status.</summary>
    [HttpGet]
    public async Task<IActionResult> Categories(CancellationToken cancellationToken)
    {
        var listing = await _faqService.GetCategoriesAsync(cancellationToken);

        SetPageMeta("FAQ categories", "FAQs");

        return View(new FaqCategoryListViewModel
        {
            Rows = listing.Rows
                .Select(row => new FaqCategoryListRowModel(
                    row.Id,
                    row.Name,
                    row.DisplayOrder,
                    row.FaqCount,
                    row.IsPublished,
                    StatusBadges.ForPublished(row.IsPublished),
                    AdminUrl(nameof(EditCategory), row.Id),
                    AdminUrl(nameof(DeleteCategory), row.Id),
                    AdminUrl(row.IsPublished ? nameof(UnpublishCategory) : nameof(PublishCategory), row.Id),
                    row.CanDelete))
                .ToList(),
            CreateUrl = AdminUrl(nameof(CreateCategory), null)
        });
    }

    /// <summary>The empty category form (DESIGN 8.10), with the next free display order.</summary>
    [HttpGet]
    public async Task<IActionResult> CreateCategory(CancellationToken cancellationToken)
    {
        var listing = await _faqService.GetCategoriesAsync(cancellationToken);

        SetPageMeta("Add category", "FAQ categories");
        return View("CategoryForm", new FaqCategoryFormViewModel
        {
            DisplayOrder = listing.NextDisplayOrder,
            IsPublished = true
        });
    }

    /// <summary>Creates a category. Two categories may share a name; the owner decides their groups.</summary>
    [HttpPost]
    public async Task<IActionResult> CreateCategory(
        [FromForm] FaqCategoryFormViewModel form,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            SetPageMeta("Add category", "FAQ categories");
            return View("CategoryForm", form);
        }

        await _faqService.CreateCategoryAsync(ToInput(form), cancellationToken);

        TempData["FaqSaved"] = "The category was created.";
        return RedirectToAction(nameof(Categories));
    }

    /// <summary>The edit form for one category, or the friendly 404 page when it does not exist.</summary>
    [HttpGet]
    public async Task<IActionResult> EditCategory(int id, CancellationToken cancellationToken)
    {
        var editor = await _faqService.GetCategoryAsync(id, cancellationToken);

        if (editor is null)
        {
            return NotFound();
        }

        SetPageMeta("Edit category", "FAQ categories");
        return View("CategoryForm", new FaqCategoryFormViewModel
        {
            Id = editor.Id,
            Name = editor.Name,
            DisplayOrder = editor.DisplayOrder,
            IsPublished = editor.IsPublished
        });
    }

    /// <summary>Saves one category; the route id is authoritative.</summary>
    [HttpPost]
    public async Task<IActionResult> EditCategory(
        [FromRoute] int id,
        [FromForm] FaqCategoryFormViewModel form,
        CancellationToken cancellationToken)
    {
        form.Id = id;

        if (!ModelState.IsValid)
        {
            SetPageMeta("Edit category", "FAQ categories");
            return View("CategoryForm", form);
        }

        if (!await _faqService.UpdateCategoryAsync(id, ToInput(form), cancellationToken))
        {
            return NotFound();
        }

        TempData["FaqSaved"] = "The category was updated.";
        return RedirectToAction(nameof(Categories));
    }

    /// <summary>Publishes one category, which puts its questions back on the Help Centre.</summary>
    [HttpPost]
    public Task<IActionResult> PublishCategory(int id, CancellationToken cancellationToken) =>
        SetCategoryPublishedAsync(id, isPublished: true, "The category is now published.", cancellationToken);

    /// <summary>Unpublishes one category, which hides it and its questions from the Help Centre.</summary>
    [HttpPost]
    public Task<IActionResult> UnpublishCategory(int id, CancellationToken cancellationToken) =>
        SetCategoryPublishedAsync(id, isPublished: false, "The category is now unpublished.", cancellationToken);

    /// <summary>
    /// Deletes one category permanently, but only while it has no FAQs (RULES Section 7). A category that
    /// still holds questions is kept and the page explains that it should be unpublished instead.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> DeleteCategory(int id, CancellationToken cancellationToken)
    {
        var outcome = await _faqService.DeleteCategoryAsync(id, cancellationToken);

        switch (outcome)
        {
            case AdminFaqCategoryDeleteOutcome.NotFound:
                return NotFound();

            case AdminFaqCategoryDeleteOutcome.NotEmpty:
                TempData["FaqWarning"] =
                    "This category still has FAQs. Move or delete them first, or unpublish the category.";
                return RedirectToAction(nameof(Categories));

            default:
                TempData["FaqSaved"] = "The category was deleted.";
                return RedirectToAction(nameof(Categories));
        }
    }

    /// <summary>Re-renders the create form after a failed submit, with what the Admin entered.</summary>
    private async Task<IActionResult> CreatePageAsync(
        FaqFormViewModel form,
        CancellationToken cancellationToken)
    {
        await LoadCategoriesAsync(form, cancellationToken);

        SetPageMeta("Add FAQ", "FAQs");
        return View("Form", form);
    }

    /// <summary>Re-renders the edit form after a failed submit, with what the Admin entered.</summary>
    private async Task<IActionResult> EditPageAsync(
        FaqFormViewModel form,
        CancellationToken cancellationToken)
    {
        await LoadCategoriesAsync(form, cancellationToken);

        SetPageMeta("Edit FAQ", "FAQs");
        return View("Form", form);
    }

    /// <summary>Fills the form's category select from the service.</summary>
    private async Task LoadCategoriesAsync(FaqFormViewModel form, CancellationToken cancellationToken)
    {
        var options = await _faqService.GetFormOptionsAsync(cancellationToken);
        form.Categories = ToChoices(options.Categories);
    }

    /// <summary>Saves a published state and returns to the list with the right toast.</summary>
    private async Task<IActionResult> SetFaqPublishedAsync(
        int id,
        bool isPublished,
        string message,
        CancellationToken cancellationToken)
    {
        if (!await _faqService.SetFaqPublishedAsync(id, isPublished, cancellationToken))
        {
            return NotFound();
        }

        TempData["FaqSaved"] = message;
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Saves a category's published state and returns to its list with the right toast.</summary>
    private async Task<IActionResult> SetCategoryPublishedAsync(
        int id,
        bool isPublished,
        string message,
        CancellationToken cancellationToken)
    {
        if (!await _faqService.SetCategoryPublishedAsync(id, isPublished, cancellationToken))
        {
            return NotFound();
        }

        TempData["FaqSaved"] = message;
        return RedirectToAction(nameof(Categories));
    }

    /// <summary>Maps the stored category options to the form's select choices.</summary>
    private static IReadOnlyList<FaqCategoryChoiceModel> ToChoices(
        IReadOnlyList<AdminFaqCategoryOption> categories) =>
        categories
            .Select(category => new FaqCategoryChoiceModel(
                category.Id,
                category.Name,
                category.IsPublished))
            .ToList();

    /// <summary>Copies the stored record into the form.</summary>
    private static FaqFormViewModel ToForm(AdminFaqEditor editor) => new()
    {
        Id = editor.Id,
        Question = editor.Question,
        Answer = editor.Answer,
        FaqCategoryId = editor.FaqCategoryId,
        DisplayOrder = editor.DisplayOrder,
        IsPublished = editor.IsPublished,
        IsCommon = editor.IsCommon
    };

    /// <summary>Copies the form into the service input.</summary>
    private static AdminFaqInput ToInput(FaqFormViewModel form) => new(
        form.Question,
        form.Answer,
        form.FaqCategoryId,
        form.DisplayOrder,
        form.IsPublished,
        form.IsCommon);

    /// <summary>Copies the category form into the service input.</summary>
    private static AdminFaqCategoryInput ToInput(FaqCategoryFormViewModel form) => new(
        form.Name,
        form.DisplayOrder,
        form.IsPublished);

    /// <summary>The option list of the category filter select, with the "all" choice first.</summary>
    private static IReadOnlyList<FilterOption> CategoryOptionList(
        IReadOnlyList<AdminFaqCategoryOption> options,
        string allLabel,
        string? selectedId)
    {
        var items = new List<FilterOption> { new(string.Empty, allLabel, selectedId is null) };

        items.AddRange(options.Select(option => new FilterOption(
            option.Id.ToString(),
            option.IsPublished ? option.Name : $"{option.Name} (unpublished)",
            selectedId == option.Id.ToString())));

        return items;
    }

    /// <summary>The name of a chosen category, or a readable fallback when it is no longer offered.</summary>
    private static string NameOf(IReadOnlyList<AdminFaqCategoryOption> options, int id) =>
        options.FirstOrDefault(option => option.Id == id)?.Name ?? $"#{id}";

    /// <summary>Reads a select value, accepting only an id the bar is actually offering.</summary>
    private static int? ParseCategory(string? value, IReadOnlyList<AdminFaqCategoryOption> options) =>
        int.TryParse(value, out var id) && options.Any(option => option.Id == id) ? id : null;

    /// <summary>The query-string value of a chosen category, or <c>null</c> for every category.</summary>
    private static string? CategoryValue(int? id) => id?.ToString();

    /// <summary>Maps the query-string status value; an unknown value falls back to All.</summary>
    private static AdminFaqStatusFilter ParseStatus(string? status) =>
        status?.Trim().ToLowerInvariant() switch
        {
            StatusPublished => AdminFaqStatusFilter.Published,
            StatusUnpublished => AdminFaqStatusFilter.Unpublished,
            _ => AdminFaqStatusFilter.All
        };

    /// <summary>The query-string value of a status filter.</summary>
    private static string StatusValue(AdminFaqStatusFilter filter) => filter switch
    {
        AdminFaqStatusFilter.Published => StatusPublished,
        AdminFaqStatusFilter.Unpublished => StatusUnpublished,
        _ => StatusAll
    };

    /// <summary>The label of a status filter, used on its removable chip.</summary>
    private static string StatusLabel(AdminFaqStatusFilter filter) => filter switch
    {
        AdminFaqStatusFilter.Published => "Published",
        AdminFaqStatusFilter.Unpublished => "Unpublished",
        _ => "All FAQs"
    };

    /// <summary>The trimmed search text, capped at the Admin limit, or <c>null</c> when empty.</summary>
    private static string? NormalizeSearch(string? search)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return null;
        }

        var trimmed = search.Trim();
        return trimmed.Length <= MaxSearchLength ? trimmed : trimmed[..MaxSearchLength];
    }

    /// <summary>The message shown under the category field when a crafted value is refused.</summary>
    private const string UnknownCategoryMessage = "Choose a category from the list.";

    /// <summary>An Admin action destination built from routing, so no route is hard-coded.</summary>
    private string AdminUrl(string action, int? id) =>
        Url.Action(action, new { area = "Admin", id }) ?? $"/Admin/Faqs/{action}";

    /// <summary>
    /// Sets the page title and the Admin breadcrumb (DESIGN 9.9). The list page is the module's root, so it
    /// passes no parent and reads Admin > FAQs; the forms read Admin > FAQs > action.
    /// </summary>
    private void SetPageMeta(string title, string? parent = null)
    {
        ViewData["Title"] = title;
        ViewData["Breadcrumb"] = parent is null
            ? new[] { new BreadcrumbItem("Admin"), new BreadcrumbItem(title) }
            : new[] { new BreadcrumbItem("Admin"), new BreadcrumbItem(parent), new BreadcrumbItem(title) };
    }
}
