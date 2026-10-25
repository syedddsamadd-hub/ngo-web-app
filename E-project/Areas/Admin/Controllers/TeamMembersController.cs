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
/// The Admin team members under Our Team (DESIGN 8.9; TASKS P5-10): the list, the create and edit forms with
/// the optional photo, and the permanent delete. It carries the Admin guard the dashboard established (RULES
/// Section 9.1): a guest is sent to Login and a signed-in non-admin sees the approved 403 page.
/// <para>
/// Our Team shows the active members grouped by their group name, in the order set here (the P4 contract).
/// Members are entered by the Admin only, and DESIGN 8.9 allows a permanent delete with the shared
/// confirmation dialog; the stored photo is removed with the row.
/// </para>
/// </summary>
[Area("Admin")]
[Authorize(Roles = DbInitializer.AdminRole)]
public sealed class TeamMembersController : Controller
{
    private readonly IAdminContentItemsService _itemsService;

    public TeamMembersController(IAdminContentItemsService itemsService)
    {
        _itemsService = itemsService;
    }

    /// <summary>The team list (DESIGN 8.9): every member with photo, group, order, and status.</summary>
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var members = await _itemsService.GetTeamAsync(cancellationToken);

        SetPageMeta("Team members");

        return View(new TeamMembersListViewModel
        {
            Members = members
                .Select(member => new TeamMemberRowModel(
                    member.Id,
                    member.Name,
                    member.Role,
                    member.GroupName,
                    member.PhotoPath,
                    AdminInitials.From(member.Name, "T"),
                    member.DisplayOrder,
                    StatusBadges.ForActive(member.IsActive),
                    AdminUrl(nameof(Edit), member.Id),
                    AdminUrl(nameof(Delete), member.Id)))
                .ToList()
        });
    }

    /// <summary>The empty create form (DESIGN 8.9).</summary>
    [HttpGet]
    public IActionResult Create()
    {
        SetPageMeta("Add team member", "Team members");
        return View("Form", new TeamMemberFormViewModel { IsActive = true });
    }

    /// <summary>
    /// Creates a team member. The photo is validated by <c>IFileService</c>; a refused upload writes nothing
    /// and its reason appears under that field.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create(
        TeamMemberFormViewModel form,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return CreatePage(form);
        }

        var result = await _itemsService.CreateTeamMemberAsync(ToInput(form), cancellationToken);

        if (!result.Succeeded)
        {
            AddUploadError(result);
            return CreatePage(form);
        }

        TempData["ContentSaved"] = "The team member was created.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>The edit form for one member, or the friendly 404 page when it does not exist.</summary>
    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var editor = await _itemsService.GetTeamMemberAsync(id, cancellationToken);

        if (editor is null)
        {
            return NotFound();
        }

        SetPageMeta("Edit team member", "Team members");
        return View("Form", ToForm(editor));
    }

    /// <summary>Saves one member. A replaced or removed photo is deleted only after the save.</summary>
    [HttpPost]
    public async Task<IActionResult> Edit(
        [FromRoute] int id,
        [FromForm] TeamMemberFormViewModel form,
        CancellationToken cancellationToken)
    {
        // The route id is authoritative, so a tampered field in the body can never change which record is
        // written (the defect P5-04 fixed for causes).
        form.Id = id;

        if (!ModelState.IsValid)
        {
            return await EditPageAsync(form, cancellationToken);
        }

        var result = await _itemsService.UpdateTeamMemberAsync(id, ToInput(form), cancellationToken);

        if (result.NotFound)
        {
            return NotFound();
        }

        if (!result.Succeeded)
        {
            AddUploadError(result);
            return await EditPageAsync(form, cancellationToken);
        }

        TempData["ContentSaved"] = "The team member was updated.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Deletes one member permanently (DESIGN 8.9 allows it, with confirmation). The list's confirmation
    /// dialog posts here with its anti-forgery token, and the stored photo is removed.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (!await _itemsService.DeleteTeamMemberAsync(id, cancellationToken))
        {
            return NotFound();
        }

        TempData["ContentSaved"] = "The team member was deleted.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Re-renders the create form after a failed submit, with what the Admin entered.</summary>
    private IActionResult CreatePage(TeamMemberFormViewModel form)
    {
        SetPageMeta("Add team member", "Team members");
        return View("Form", form);
    }

    /// <summary>
    /// Re-renders the edit form after a failed submit. The stored photo comes from the database, so the
    /// preview still shows what is saved while a rejected file is explained under its field.
    /// </summary>
    private async Task<IActionResult> EditPageAsync(
        TeamMemberFormViewModel form,
        CancellationToken cancellationToken)
    {
        var editor = await _itemsService.GetTeamMemberAsync(form.Id, cancellationToken);

        if (editor is null)
        {
            return NotFound();
        }

        form.PhotoPath = editor.PhotoPath;

        SetPageMeta("Edit team member", "Team members");
        return View("Form", form);
    }

    /// <summary>Puts the service's upload rejection under the photo field.</summary>
    private void AddUploadError(AdminTeamSaveResult result)
    {
        if (result.PhotoError is not null)
        {
            ModelState.AddModelError(nameof(TeamMemberFormViewModel.Photo), result.PhotoError);
        }
    }

    /// <summary>Copies the stored record into the form.</summary>
    private static TeamMemberFormViewModel ToForm(AdminTeamMemberEditor editor) => new()
    {
        Id = editor.Id,
        Name = editor.Name,
        Role = editor.Role,
        Bio = editor.Bio,
        GroupName = editor.GroupName,
        DisplayOrder = editor.DisplayOrder,
        IsActive = editor.IsActive,
        PhotoPath = editor.PhotoPath
    };

    /// <summary>Copies the form into the service input.</summary>
    private static AdminTeamMemberInput ToInput(TeamMemberFormViewModel form) => new(
        form.Name,
        form.Role,
        form.Bio,
        form.GroupName,
        form.DisplayOrder,
        form.IsActive,
        form.Photo,
        form.RemovePhoto);

    /// <summary>An Admin action destination built from routing, so no route is hard-coded.</summary>
    private string AdminUrl(string action, int id) =>
        Url.Action(action, new { area = "Admin", id }) ?? $"/Admin/TeamMembers/{action}/{id}";

    /// <summary>
    /// Sets the page title and the Admin breadcrumb (DESIGN 9.9). The list page is the module's root, so it
    /// passes no parent and reads Admin > Team members; the forms read Admin > Team members > action.
    /// </summary>
    private void SetPageMeta(string title, string? parent = null)
    {
        ViewData["Title"] = title;
        ViewData["Breadcrumb"] = parent is null
            ? new[] { new BreadcrumbItem("Admin"), new BreadcrumbItem(title) }
            : new[] { new BreadcrumbItem("Admin"), new BreadcrumbItem(parent), new BreadcrumbItem(title) };
    }
}
