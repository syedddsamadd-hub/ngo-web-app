using System.Globalization;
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
/// The Admin Content module (DESIGN 8.9; TASKS P5-09): the seven editable About pages and the single contact
/// record the navbar, footer, and Contact Us page share. It carries the Admin guard the dashboard
/// established (RULES Section 9.1): a guest is sent to Login and a signed-in non-admin sees the approved 403
/// page.
/// <para>
/// The pages are the seeded <see cref="E_project.Models.ContentPage"/> rows with fixed slugs, so this module
/// edits them but never creates or deletes one. The three structured pages (Our Team, Career With Us, and Our
/// Achievements) also list their items under the body; the items themselves are edited on their own modules
/// (P5-10), so one page holds the text and the rows side by side.
/// </para>
/// </summary>
[Area("Admin")]
[Authorize(Roles = DbInitializer.AdminRole)]
public sealed class ContentController : Controller
{
    /// <summary>The fixed names DESIGN 8.9 lists, so a renamed title still has a recognisable row.</summary>
    private static readonly IReadOnlyDictionary<string, string> PageNames =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["what-we-do"] = "What We Do",
            ["our-mission"] = "Our Mission",
            ["our-team"] = "Our Team",
            ["career-with-us"] = "Career With Us",
            ["our-achievements"] = "Our Achievements",
            ["our-supporters"] = "Our Supporters",
            ["read-about-us"] = "Read About Us"
        };

    private readonly IAdminContentService _contentService;
    private readonly IAdminContentItemsService _itemsService;

    public ContentController(
        IAdminContentService contentService,
        IAdminContentItemsService itemsService)
    {
        _contentService = contentService;
        _itemsService = itemsService;
    }

    /// <summary>
    /// The content list (DESIGN 8.9): the seven About pages with their last-edited date and the contact
    /// record the public layout reads.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var pages = await _contentService.GetPagesAsync(cancellationToken);
        var contact = await _contentService.GetContactAsync(cancellationToken);

        SetPageMeta("Content");

        var rows = pages
            .Select(page => new ContentPageRowModel(
                page.Slug,
                PageName(page.Slug, page.Title),
                page.Title,
                page.Slug,
                PakistanTime.FormatDateTime(page.UpdatedAtUtc),
                EditUrl(page.Slug),
                PreviewUrl(page.Slug)))
            .ToList();

        return View(new ContentListViewModel
        {
            Pages = rows,
            Contact = new SiteContactSummaryModel(
                contact.Address,
                contact.Email,
                contact.Phone,
                contact.OfficeHours,
                contact.UpdatedAtUtc is DateTimeOffset updatedAt
                    ? PakistanTime.FormatDateTime(updatedAt)
                    : "Not saved yet",
                Url.Action(nameof(Contact), "Content", new { area = "Admin" }) ?? "/Admin/Content/Contact",
                ContactUrl())
        });
    }

    /// <summary>
    /// The editor for one About page, or the friendly 404 page when the slug is not editable. The page is
    /// addressed by its slug through the area route's id segment (<c>/Admin/Content/Edit/what-we-do</c>);
    /// the service only accepts the seven approved slugs, so the segment can never reach another row.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Edit(string id, CancellationToken cancellationToken)
    {
        var editor = await _contentService.GetPageForEditAsync(id, cancellationToken);

        if (editor is null)
        {
            return NotFound();
        }

        var form = ToForm(editor);
        await FillItemsAsync(form, cancellationToken);

        SetPageMeta($"Edit {PageName(editor.Slug, editor.Title)}", "Content");
        return View(form);
    }

    /// <summary>
    /// Saves one About page as plain text. The route slug decides which page is written, and the service
    /// refuses anything outside the seven seeded pages, so a crafted route can never reach another row.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Edit(
        string id,
        [FromForm] ContentPageFormViewModel form,
        CancellationToken cancellationToken)
    {
        form.Slug = id;

        if (!ModelState.IsValid)
        {
            return await EditPageAsync(form, cancellationToken);
        }

        if (!await _contentService.UpdatePageAsync(id, new AdminContentPageInput(
                form.Title,
                form.Summary,
                form.Body), cancellationToken))
        {
            return NotFound();
        }

        TempData["ContentSaved"] = "The page was updated.";
        return RedirectToAction(nameof(Index), new { area = "Admin" });
    }

    /// <summary>The contact-details form (DESIGN 8.9): address, email, phone, and office hours.</summary>
    [HttpGet]
    public async Task<IActionResult> Contact(CancellationToken cancellationToken)
    {
        var contact = await _contentService.GetContactAsync(cancellationToken);

        SetPageMeta("Contact details", "Content");
        return View(ToForm(contact));
    }

    /// <summary>
    /// Saves the contact record. These four values feed the navbar, the footer, and the Contact Us page, so
    /// one save changes all three on their next request (the P3-14 contract).
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Contact(
        [FromForm] SiteContactFormViewModel form,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return await ContactPageAsync(form, cancellationToken);
        }

        await _contentService.UpdateContactAsync(new AdminSiteContactInput(
            form.Address,
            form.Email,
            form.Phone,
            form.OfficeHours), cancellationToken);

        TempData["ContentSaved"] = "The contact details were updated.";
        return RedirectToAction(nameof(Index), new { area = "Admin" });
    }

    /// <summary>
    /// Fills the repeating-items panel DESIGN 8.9 puts under the body of a structured page: team members for
    /// Our Team, open positions for Career With Us, and milestones for Our Achievements. The panel lists the
    /// stored items; adding and editing still happens on the module that owns them, so each row links there.
    /// </summary>
    private async Task FillItemsAsync(ContentPageFormViewModel form, CancellationToken cancellationToken)
    {
        switch (form.Slug)
        {
            case "our-team":
            {
                var members = await _itemsService.GetTeamAsync(cancellationToken);

                form.Items = new StructuredItemsPanelModel(
                    "Team members",
                    "Our Team groups these members by their group name and shows the active ones in order.",
                    "Add team member",
                    ModuleUrl("TeamMembers", "Create"),
                    ModuleUrl("TeamMembers", "Index"),
                    members.Select(member => new ContentItemRowModel(
                        member.Id,
                        member.Name,
                        member.Role,
                        $"{member.GroupName} · Order {member.DisplayOrder}",
                        StatusBadges.ForActive(member.IsActive),
                        ModuleUrl("TeamMembers", "Edit", member.Id),
                        ModuleUrl("TeamMembers", "Delete", member.Id))).ToList());
                break;
            }

            case "career-with-us":
            {
                var positions = await _itemsService.GetPositionsAsync(cancellationToken);

                form.Items = new StructuredItemsPanelModel(
                    "Open positions",
                    "Career With Us lists these roles, and visitors see the active ones in order.",
                    "Add open position",
                    ModuleUrl("Positions", "Create"),
                    ModuleUrl("Positions", "Index"),
                    positions.Select(position => new ContentItemRowModel(
                        position.Id,
                        position.Title,
                        position.EmploymentType,
                        $"{position.Location} · Order {position.DisplayOrder}",
                        StatusBadges.ForActive(position.IsActive),
                        ModuleUrl("Positions", "Edit", position.Id),
                        ModuleUrl("Positions", "Delete", position.Id))).ToList());
                break;
            }

            case "our-achievements":
            {
                var milestones = await _itemsService.GetMilestonesAsync(cancellationToken);

                form.Items = new StructuredItemsPanelModel(
                    "Milestones",
                    "Our Achievements shows these entries as a timeline, and visitors see the active ones in order.",
                    "Add milestone",
                    ModuleUrl("Milestones", "Create"),
                    ModuleUrl("Milestones", "Index"),
                    milestones.Select(milestone => new ContentItemRowModel(
                        milestone.Id,
                        milestone.Title,
                        milestone.Year.ToString("D4", CultureInfo.InvariantCulture),
                        $"Order {milestone.DisplayOrder}",
                        StatusBadges.ForActive(milestone.IsActive),
                        ModuleUrl("Milestones", "Edit", milestone.Id),
                        ModuleUrl("Milestones", "Delete", milestone.Id))).ToList());
                break;
            }
        }
    }

    /// <summary>An Admin destination on one of the item modules, built from routing.</summary>
    private string ModuleUrl(string controller, string action, int? id = null) =>
        Url.Action(action, controller, new { area = "Admin", id })
            ?? (id is null ? $"/Admin/{controller}/{action}" : $"/Admin/{controller}/{action}/{id}");

    /// <summary>Re-renders the editor after a failed submit, with what the Admin entered.</summary>
    private async Task<IActionResult> EditPageAsync(
        ContentPageFormViewModel form,
        CancellationToken cancellationToken)
    {
        var editor = await _contentService.GetPageForEditAsync(form.Slug, cancellationToken);

        if (editor is null)
        {
            return NotFound();
        }

        form.PageName = PageName(editor.Slug, editor.Title);
        form.LastEditedText = PakistanTime.FormatDateTime(editor.UpdatedAtUtc);
        form.PreviewUrl = PreviewUrl(editor.Slug);
        await FillItemsAsync(form, cancellationToken);

        SetPageMeta($"Edit {form.PageName}", "Content");
        return View(nameof(Edit), form);
    }

    /// <summary>Re-renders the contact form after a failed submit, with what the Admin entered.</summary>
    private async Task<IActionResult> ContactPageAsync(
        SiteContactFormViewModel form,
        CancellationToken cancellationToken)
    {
        await FillContactMetaAsync(form, cancellationToken);

        SetPageMeta("Contact details", "Content");
        return View(nameof(Contact), form);
    }

    /// <summary>Fills the contact form's read-only lines from the stored record.</summary>
    private async Task FillContactMetaAsync(
        SiteContactFormViewModel form,
        CancellationToken cancellationToken)
    {
        var contact = await _contentService.GetContactAsync(cancellationToken);

        form.LastEditedText = contact.UpdatedAtUtc is DateTimeOffset updatedAt
            ? PakistanTime.FormatDateTime(updatedAt)
            : "Not saved yet";
        form.PreviewUrl = ContactUrl();
    }

    /// <summary>Copies the stored page into the editor.</summary>
    private ContentPageFormViewModel ToForm(AdminContentPageEditor editor) => new()
    {
        Slug = editor.Slug,
        PageName = PageName(editor.Slug, editor.Title),
        Title = editor.Title,
        Summary = editor.Summary,
        Body = editor.Body,
        LastEditedText = PakistanTime.FormatDateTime(editor.UpdatedAtUtc),
        PreviewUrl = PreviewUrl(editor.Slug)
    };

    /// <summary>Copies the stored contact record into its form.</summary>
    private SiteContactFormViewModel ToForm(AdminSiteContactEditor contact) => new()
    {
        Address = contact.Address,
        Email = contact.Email,
        Phone = contact.Phone,
        OfficeHours = contact.OfficeHours,
        LastEditedText = contact.UpdatedAtUtc is DateTimeOffset updatedAt
            ? PakistanTime.FormatDateTime(updatedAt)
            : "Not saved yet",
        PreviewUrl = ContactUrl()
    };

    /// <summary>The fixed page name, falling back to the stored title for an unexpected slug.</summary>
    private static string PageName(string slug, string title) =>
        PageNames.TryGetValue(slug, out var name) ? name : title;

    /// <summary>The editor destination of one page.</summary>
    private string EditUrl(string slug) =>
        Url.Action(nameof(Edit), "Content", new { area = "Admin", id = slug })
            ?? $"/Admin/Content/Edit/{slug}";

    /// <summary>
    /// The public page an editor's text appears on. Read About Us also opens at bare <c>/About</c>, but the
    /// explicit slug form is the one every page uses, so the preview always names it.
    /// </summary>
    private string PreviewUrl(string slug) =>
        Url.Action("Index", "About", new { area = string.Empty, page = slug })
            ?? $"/About?page={slug}";

    /// <summary>The public Contact Us page the contact record appears on.</summary>
    private string ContactUrl() =>
        Url.Action("Index", "Contact", new { area = string.Empty }) ?? "/Contact";

    /// <summary>
    /// Sets the page title and the Admin breadcrumb (DESIGN 9.9). The list page is the module's root, so it
    /// passes no parent and reads Admin > Content; the editors read Admin > Content > action.
    /// </summary>
    private void SetPageMeta(string title, string? parent = null)
    {
        ViewData["Title"] = title;
        ViewData["Breadcrumb"] = parent is null
            ? new[] { new BreadcrumbItem("Admin"), new BreadcrumbItem(title) }
            : new[] { new BreadcrumbItem("Admin"), new BreadcrumbItem(parent), new BreadcrumbItem(title) };
    }
}
