using E_project.Services;
using E_project.Services.Categories;
using E_project.ViewModels.Admin;
using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Areas.Admin.Controllers;

/// <summary>
/// The shared actions of the two category pages (DESIGN 8.5; TASKS P5-03). The concrete controller names
/// the kind and the copy, and inherits these actions, so `/Admin/Causes/Categories` and
/// `/Admin/Programs/Categories` behave identically without a second copy of the code. The views live in
/// each controller's own folder, so the same view names resolve per module.
/// <para>
/// Categories are never deleted (RULES Section 7): the only state change is activate/deactivate, and both
/// are POST with anti-forgery through the shared confirmation dialog.
/// </para>
/// </summary>
public abstract class CategoryAdminController : Controller
{
    protected CategoryAdminController(ICategoryAdminService categoryService)
    {
        CategoryService = categoryService;
    }

    /// <summary>The category service, shared by both kinds.</summary>
    protected ICategoryAdminService CategoryService { get; }

    /// <summary>Which category table this controller edits.</summary>
    protected abstract AdminCategoryKind Kind { get; }

    /// <summary>The module name used in the Admin breadcrumb ("Causes" or "Programmes").</summary>
    protected abstract string ModuleName { get; }

    /// <summary>The page heading and breadcrumb item ("Cause categories" or "Programme categories").</summary>
    protected abstract string PageTitle { get; }

    /// <summary>The usage column header ("Causes" or "Programmes").</summary>
    protected abstract string UsageHeader { get; }

    /// <summary>The tab that is current in the shared Causes tab strip.</summary>
    protected abstract string TabsCurrent { get; }

    /// <summary>The one-line description under the heading.</summary>
    private string Description => Kind == AdminCategoryKind.Cause
        ? "The themes a cause belongs to, as the public category tiles and filters show them. Categories are deactivated, never deleted."
        : "The areas a programme belongs to. Categories are deactivated, never deleted.";

    /// <summary>The category list (DESIGN 8.5): name, icon choice, order, usage count, and status.</summary>
    [HttpGet]
    public async Task<IActionResult> Categories(CancellationToken cancellationToken)
    {
        var list = await CategoryService.GetListAsync(Kind, cancellationToken);
        SetPageMeta(PageTitle);

        return View("Categories", BuildList(list));
    }

    /// <summary>The empty create form, with the next free display order.</summary>
    [HttpGet]
    public async Task<IActionResult> CreateCategory(CancellationToken cancellationToken)
    {
        var list = await CategoryService.GetListAsync(Kind, cancellationToken);
        SetPageMeta("Add category", PageTitle);

        return View("CreateCategory", new CategoryFormViewModel
        {
            Kind = Kind,
            DisplayOrder = list.NextDisplayOrder,
            IsActive = true
        });
    }

    /// <summary>Creates a category; a duplicate name is shown under the name field.</summary>
    [HttpPost]
    public async Task<IActionResult> CreateCategory(
        CategoryFormViewModel form,
        CancellationToken cancellationToken)
    {
        form.Kind = Kind;
        EnsureIconKey(form);

        if (!ModelState.IsValid)
        {
            return CreatePage(form);
        }

        var result = await CategoryService.CreateAsync(Kind, ToInput(form), cancellationToken);

        if (result.DuplicateName)
        {
            ModelState.AddModelError(nameof(CategoryFormViewModel.Name), DuplicateNameMessage);
            return CreatePage(form);
        }

        if (!result.Succeeded)
        {
            return NotFound();
        }

        TempData["CategorySaved"] = "The category was created.";
        return RedirectToAction(nameof(Categories));
    }

    /// <summary>The edit form for one category, or the friendly 404 page when it does not exist.</summary>
    [HttpGet]
    public async Task<IActionResult> EditCategory(int id, CancellationToken cancellationToken)
    {
        var editor = await CategoryService.GetForEditAsync(Kind, id, cancellationToken);

        if (editor is null)
        {
            return NotFound();
        }

        SetPageMeta("Edit category", PageTitle);
        return View("EditCategory", ToForm(editor));
    }

    /// <summary>Saves one category; the route id is authoritative.</summary>
    [HttpPost]
    public async Task<IActionResult> EditCategory(
        int id,
        CategoryFormViewModel form,
        CancellationToken cancellationToken)
    {
        form.Id = id;
        form.Kind = Kind;
        EnsureIconKey(form);

        if (!ModelState.IsValid)
        {
            return EditPage(form);
        }

        var result = await CategoryService.UpdateAsync(Kind, id, ToInput(form), cancellationToken);

        if (result.NotFound)
        {
            return NotFound();
        }

        if (result.DuplicateName)
        {
            ModelState.AddModelError(nameof(CategoryFormViewModel.Name), DuplicateNameMessage);
            return EditPage(form);
        }

        if (!result.Succeeded)
        {
            return NotFound();
        }

        TempData["CategorySaved"] = "The category was updated.";
        return RedirectToAction(nameof(Categories));
    }

    /// <summary>
    /// Deactivates one category (RULES Section 7: soft delete). Its causes or programmes keep their
    /// records; the category simply stops being offered for new ones and leaves the public lists.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> DeactivateCategory(int id, CancellationToken cancellationToken)
    {
        if (!await CategoryService.SetActiveAsync(Kind, id, isActive: false, cancellationToken))
        {
            return NotFound();
        }

        TempData["CategorySaved"] = "The category is now inactive.";
        return RedirectToAction(nameof(Categories));
    }

    /// <summary>Activates one category again, which puts it back on the public pages.</summary>
    [HttpPost]
    public async Task<IActionResult> ActivateCategory(int id, CancellationToken cancellationToken)
    {
        if (!await CategoryService.SetActiveAsync(Kind, id, isActive: true, cancellationToken))
        {
            return NotFound();
        }

        TempData["CategorySaved"] = "The category is now active.";
        return RedirectToAction(nameof(Categories));
    }

    /// <summary>The message shown under the name field when the unique index would be violated.</summary>
    private const string DuplicateNameMessage = "A category with this name already exists.";

    /// <summary>The message shown under the icon key when a cause category leaves it blank.</summary>
    private const string IconKeyMessage = "Enter an icon key, for example children or education.";

    /// <summary>
    /// Enforces the required icon key for a cause category. The model's own rule covers a clean submit,
    /// but MVC skips object-level validation once a property has failed, so the rule is also applied here
    /// to report both errors together on a page with several mistakes.
    /// </summary>
    private void EnsureIconKey(CategoryFormViewModel form)
    {
        if (!form.IsCauseCategory || !string.IsNullOrWhiteSpace(form.IconKey))
        {
            return;
        }

        if (ModelState.TryGetValue(nameof(CategoryFormViewModel.IconKey), out var entry) && entry.Errors.Count > 0)
        {
            return;
        }

        ModelState.AddModelError(nameof(CategoryFormViewModel.IconKey), IconKeyMessage);
    }

    /// <summary>Re-renders the create form after a failed submit.</summary>
    private IActionResult CreatePage(CategoryFormViewModel form)
    {
        SetPageMeta("Add category", PageTitle);
        return View("CreateCategory", form);
    }

    /// <summary>Re-renders the edit form after a failed submit.</summary>
    private IActionResult EditPage(CategoryFormViewModel form)
    {
        SetPageMeta("Edit category", PageTitle);
        return View("EditCategory", form);
    }

    /// <summary>Builds the page model, with every URL from routing.</summary>
    private CategoryListViewModel BuildList(AdminCategoryList list) => new()
    {
        Kind = Kind,
        Title = PageTitle,
        Description = Description,
        CreateUrl = Url.Action(nameof(CreateCategory), new { area = "Admin" })
            ?? $"/Admin/{ControllerContext.RouteData.Values["controller"]}/CreateCategory",
        TabsCurrent = TabsCurrent,
        UsageHeader = UsageHeader,
        HasIcon = Kind == AdminCategoryKind.Cause,
        Rows = list.Rows
            .Select(row => new CategoryRowModel(
                row.Id,
                row.Name,
                row.IconKey,
                row.DisplayOrder,
                row.UsageCount,
                row.IsActive,
                StatusBadges.ForActive(row.IsActive),
                Url.Action(nameof(EditCategory), new { area = "Admin", id = row.Id }) ?? "#",
                Url.Action(
                    row.IsActive ? nameof(DeactivateCategory) : nameof(ActivateCategory),
                    new { area = "Admin", id = row.Id }) ?? "#"))
            .ToList()
    };

    /// <summary>Copies the stored record into the form.</summary>
    private CategoryFormViewModel ToForm(AdminCategoryEditor editor) => new()
    {
        Id = editor.Id,
        Kind = Kind,
        Name = editor.Name,
        IconKey = editor.IconKey,
        DisplayOrder = editor.DisplayOrder,
        IsActive = editor.IsActive
    };

    /// <summary>Copies the form into the service input.</summary>
    private static AdminCategoryInput ToInput(CategoryFormViewModel form) =>
        new(form.Name, form.IconKey, form.DisplayOrder, form.IsActive);

    /// <summary>Sets the page title and the Admin breadcrumb (DESIGN 9.9).</summary>
    private void SetPageMeta(string title, string? parent = null)
    {
        ViewData["Title"] = title;
        ViewData["Breadcrumb"] = parent is null
            ? new[] { new BreadcrumbItem("Admin"), new BreadcrumbItem(ModuleName), new BreadcrumbItem(PageTitle) }
            : new[] { new BreadcrumbItem("Admin"), new BreadcrumbItem(PageTitle), new BreadcrumbItem(title) };
    }
}
