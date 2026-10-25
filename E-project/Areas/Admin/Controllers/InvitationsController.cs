using E_project.Data;
using E_project.Helpers;
using E_project.Services;
using E_project.Services.Invitations;
using E_project.ViewModels.Admin;
using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Areas.Admin.Controllers;

/// <summary>
/// The read-only Admin invitations list (DESIGN 8.14; TASKS P5-17): the sender, recipient, date, and
/// status of every invitation email, newest first, with paging. The Admin guard is the same as the other
/// modules: a guest is sent to Login and a signed-in non-admin sees the approved 403 page.
/// <para>
/// There is no create, edit, delete, resend, or filter action: DESIGN 8.14 approves a read-only list with
/// no filter, and an invitation record is never changed after the email attempt is recorded.
/// </para>
/// </summary>
[Area("Admin")]
[Authorize(Roles = DbInitializer.AdminRole)]
public sealed class InvitationsController : Controller
{
    private readonly IAdminInvitationService _invitationService;

    public InvitationsController(IAdminInvitationService invitationService)
    {
        _invitationService = invitationService;
    }

    /// <summary>The invitation list (DESIGN 8.14), one page at a time and newest first.</summary>
    [HttpGet]
    public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationToken = default)
    {
        var listing = await _invitationService.GetListingAsync(
            new AdminInvitationQuery(page),
            cancellationToken);

        SetPageMeta("Invitations");

        var rows = listing.Page.Items
            .Select(row => new InvitationListRowModel(
                row.SenderName,
                string.IsNullOrWhiteSpace(row.SenderEmail) ? "Not provided" : row.SenderEmail,
                row.RecipientEmail,
                PakistanTime.FormatDateTime(row.CreatedAtUtc),
                StatusBadges.ForInvitation(row.Status)))
            .ToList();

        var indexUrl = Url.Action(nameof(Index), new { area = "Admin" }) ?? "/Admin/Invitations";

        var pagination = new PaginationModel(
            listing.Page.Page,
            listing.Page.TotalPages,
            number => Url.Action(nameof(Index), new { area = "Admin", page = number }) ?? indexUrl);

        return View(new InvitationListViewModel
        {
            Page = new PagedResult<InvitationListRowModel>(
                rows,
                listing.Page.Page,
                listing.Page.PageSize,
                listing.Page.TotalCount),
            Pagination = pagination,
            ResultCountLabel = $"Showing {rows.Count} of {listing.Page.TotalCount} invitations",
            HasAnyInvitation = listing.TotalInvitationCount > 0
        });
    }

    /// <summary>Sets the page title and the Admin breadcrumb (DESIGN 9.9).</summary>
    private void SetPageMeta(string title)
    {
        ViewData["Title"] = title;
        ViewData["Breadcrumb"] = new[] { new BreadcrumbItem("Admin"), new BreadcrumbItem(title) };
    }
}
