using E_project.Data;
using E_project.Helpers;
using E_project.Services;
using E_project.Services.Content;
using E_project.ViewModels.Admin;
using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Areas.Admin.Controllers;

/// <summary>
/// The Admin open positions under Career With Us (DESIGN 8.9; TASKS P5-10): the list, the create and edit
/// forms, and the permanent delete. It carries the Admin guard the dashboard established (RULES Section 9.1):
/// a guest is sent to Login and a signed-in non-admin sees the approved 403 page.
/// <para>
/// Career With Us shows the active positions in the order set here, and members who are interested apply
/// through the programme-interest flow the public page links to. DESIGN 8.9 allows a permanent delete with
/// the shared confirmation dialog.
/// </para>
/// </summary>
[Area("Admin")]
[Authorize(Roles = DbInitializer.AdminRole)]
public sealed class PositionsController : Controller
{
    private readonly IAdminContentItemsService _itemsService;

    public PositionsController(IAdminContentItemsService itemsService)
    {
        _itemsService = itemsService;
    }

    /// <summary>The open-positions list (DESIGN 8.9): title, type, location, order, and status.</summary>
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var positions = await _itemsService.GetPositionsAsync(cancellationToken);

        SetPageMeta("Open positions");

        return View(new PositionsListViewModel
        {
            Positions = positions
                .Select(position => new PositionRowModel(
                    position.Id,
                    position.Title,
                    position.EmploymentType,
                    position.Location,
                    position.DisplayOrder,
                    StatusBadges.ForActive(position.IsActive),
                    AdminUrl(nameof(Edit), position.Id),
                    AdminUrl(nameof(Delete), position.Id)))
                .ToList()
        });
    }

    /// <summary>The empty create form (DESIGN 8.9).</summary>
    [HttpGet]
    public IActionResult Create()
    {
        SetPageMeta("Add open position", "Open positions");
        return View("Form", new PositionFormViewModel { IsActive = true });
    }

    /// <summary>Creates one open position after the server-side rules pass.</summary>
    [HttpPost]
    public async Task<IActionResult> Create(
        PositionFormViewModel form,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            SetPageMeta("Add open position", "Open positions");
            return View("Form", form);
        }

        await _itemsService.CreatePositionAsync(ToInput(form), cancellationToken);

        TempData["ContentSaved"] = "The open position was created.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>The edit form for one position, or the friendly 404 page when it does not exist.</summary>
    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var editor = await _itemsService.GetPositionAsync(id, cancellationToken);

        if (editor is null)
        {
            return NotFound();
        }

        SetPageMeta("Edit open position", "Open positions");
        return View("Form", ToForm(editor));
    }

    /// <summary>Saves one position; the route id decides which record is written.</summary>
    [HttpPost]
    public async Task<IActionResult> Edit(
        [FromRoute] int id,
        [FromForm] PositionFormViewModel form,
        CancellationToken cancellationToken)
    {
        form.Id = id;

        if (!ModelState.IsValid)
        {
            SetPageMeta("Edit open position", "Open positions");
            return View("Form", form);
        }

        if (!await _itemsService.UpdatePositionAsync(id, ToInput(form), cancellationToken))
        {
            return NotFound();
        }

        TempData["ContentSaved"] = "The open position was updated.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Deletes one position permanently (DESIGN 8.9 allows it, with confirmation).</summary>
    [HttpPost]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (!await _itemsService.DeletePositionAsync(id, cancellationToken))
        {
            return NotFound();
        }

        TempData["ContentSaved"] = "The open position was deleted.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Copies the stored record into the form.</summary>
    private static PositionFormViewModel ToForm(AdminPositionEditor editor) => new()
    {
        Id = editor.Id,
        Title = editor.Title,
        EmploymentType = editor.EmploymentType,
        Location = editor.Location,
        Summary = editor.Summary,
        DisplayOrder = editor.DisplayOrder,
        IsActive = editor.IsActive
    };

    /// <summary>Copies the form into the service input.</summary>
    private static AdminPositionInput ToInput(PositionFormViewModel form) => new(
        form.Title,
        form.EmploymentType,
        form.Location,
        form.Summary,
        form.DisplayOrder,
        form.IsActive);

    /// <summary>An Admin action destination built from routing, so no route is hard-coded.</summary>
    private string AdminUrl(string action, int id) =>
        Url.Action(action, new { area = "Admin", id }) ?? $"/Admin/Positions/{action}/{id}";

    /// <summary>
    /// Sets the page title and the Admin breadcrumb (DESIGN 9.9). The list page is the module's root, so it
    /// passes no parent and reads Admin > Open positions; the forms read Admin > Open positions > action.
    /// </summary>
    private void SetPageMeta(string title, string? parent = null)
    {
        ViewData["Title"] = title;
        ViewData["Breadcrumb"] = parent is null
            ? new[] { new BreadcrumbItem("Admin"), new BreadcrumbItem(title) }
            : new[] { new BreadcrumbItem("Admin"), new BreadcrumbItem(parent), new BreadcrumbItem(title) };
    }
}
