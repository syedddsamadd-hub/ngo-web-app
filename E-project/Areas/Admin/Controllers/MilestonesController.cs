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
/// The Admin milestones under Our Achievements (DESIGN 8.9; TASKS P5-10): the list, the create and edit forms,
/// and the permanent delete. It carries the Admin guard the dashboard established (RULES Section 9.1): a guest
/// is sent to Login and a signed-in non-admin sees the approved 403 page.
/// <para>
/// Our Achievements shows the active milestones as a timeline in the order set here. DESIGN 8.9 allows a
/// permanent delete with the shared confirmation dialog.
/// </para>
/// </summary>
[Area("Admin")]
[Authorize(Roles = DbInitializer.AdminRole)]
public sealed class MilestonesController : Controller
{
    private readonly IAdminContentItemsService _itemsService;

    public MilestonesController(IAdminContentItemsService itemsService)
    {
        _itemsService = itemsService;
    }

    /// <summary>The milestones list (DESIGN 8.9): year, title, order, and status.</summary>
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var milestones = await _itemsService.GetMilestonesAsync(cancellationToken);

        SetPageMeta("Milestones");

        return View(new MilestonesListViewModel
        {
            Milestones = milestones
                .Select(milestone => new MilestoneRowModel(
                    milestone.Id,
                    milestone.Year,
                    milestone.Title,
                    milestone.Description,
                    milestone.DisplayOrder,
                    StatusBadges.ForActive(milestone.IsActive),
                    AdminUrl(nameof(Edit), milestone.Id),
                    AdminUrl(nameof(Delete), milestone.Id)))
                .ToList()
        });
    }

    /// <summary>The empty create form (DESIGN 8.9), with the current year as the starting value.</summary>
    [HttpGet]
    public IActionResult Create()
    {
        SetPageMeta("Add milestone", "Milestones");
        return View("Form", new MilestoneFormViewModel
        {
            Year = DateTime.UtcNow.Year,
            IsActive = true
        });
    }

    /// <summary>Creates one milestone after the server-side rules pass.</summary>
    [HttpPost]
    public async Task<IActionResult> Create(
        MilestoneFormViewModel form,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            SetPageMeta("Add milestone", "Milestones");
            return View("Form", form);
        }

        await _itemsService.CreateMilestoneAsync(ToInput(form), cancellationToken);

        TempData["ContentSaved"] = "The milestone was created.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>The edit form for one milestone, or the friendly 404 page when it does not exist.</summary>
    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var editor = await _itemsService.GetMilestoneAsync(id, cancellationToken);

        if (editor is null)
        {
            return NotFound();
        }

        SetPageMeta("Edit milestone", "Milestones");
        return View("Form", ToForm(editor));
    }

    /// <summary>Saves one milestone; the route id decides which record is written.</summary>
    [HttpPost]
    public async Task<IActionResult> Edit(
        [FromRoute] int id,
        [FromForm] MilestoneFormViewModel form,
        CancellationToken cancellationToken)
    {
        form.Id = id;

        if (!ModelState.IsValid)
        {
            SetPageMeta("Edit milestone", "Milestones");
            return View("Form", form);
        }

        if (!await _itemsService.UpdateMilestoneAsync(id, ToInput(form), cancellationToken))
        {
            return NotFound();
        }

        TempData["ContentSaved"] = "The milestone was updated.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Deletes one milestone permanently (DESIGN 8.9 allows it, with confirmation).</summary>
    [HttpPost]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (!await _itemsService.DeleteMilestoneAsync(id, cancellationToken))
        {
            return NotFound();
        }

        TempData["ContentSaved"] = "The milestone was deleted.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Copies the stored record into the form.</summary>
    private static MilestoneFormViewModel ToForm(AdminMilestoneEditor editor) => new()
    {
        Id = editor.Id,
        Year = editor.Year,
        Title = editor.Title,
        Description = editor.Description,
        DisplayOrder = editor.DisplayOrder,
        IsActive = editor.IsActive
    };

    /// <summary>Copies the form into the service input.</summary>
    private static AdminMilestoneInput ToInput(MilestoneFormViewModel form) => new(
        form.Year,
        form.Title,
        form.Description,
        form.DisplayOrder,
        form.IsActive);

    /// <summary>An Admin action destination built from routing, so no route is hard-coded.</summary>
    private string AdminUrl(string action, int id) =>
        Url.Action(action, new { area = "Admin", id }) ?? $"/Admin/Milestones/{action}/{id}";

    /// <summary>
    /// Sets the page title and the Admin breadcrumb (DESIGN 9.9). The list page is the module's root, so it
    /// passes no parent and reads Admin > Milestones; the forms read Admin > Milestones > action.
    /// </summary>
    private void SetPageMeta(string title, string? parent = null)
    {
        ViewData["Title"] = title;
        ViewData["Breadcrumb"] = parent is null
            ? new[] { new BreadcrumbItem("Admin"), new BreadcrumbItem(title) }
            : new[] { new BreadcrumbItem("Admin"), new BreadcrumbItem(parent), new BreadcrumbItem(title) };
    }
}
