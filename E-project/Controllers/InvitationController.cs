using System.Globalization;
using E_project.Helpers;
using E_project.Models;
using E_project.Services;
using E_project.Services.Invitations;
using E_project.ViewModels.Invitations;
using E_project.ViewModels.MyAccount;
using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Controllers;

/// <summary>
/// Invite Friends (DESIGN 7.5; PRD Section 13; RULES Section 12). The route is the one the account
/// navigation and the navbar already link to (<c>/Invitation</c>), and every action requires a signed-in
/// user, so a guest is sent to Login and returned afterwards. Validation, limits, the email, and the
/// recorded row all belong to <see cref="IFriendInvitationService"/>; this class only reads the form and
/// chooses the page.
/// </summary>
[Authorize]
public class InvitationController : Controller
{
    private readonly IFriendInvitationService _invitationService;
    private readonly UserManager<ApplicationUser> _userManager;

    public InvitationController(
        IFriendInvitationService invitationService,
        UserManager<ApplicationUser> userManager)
    {
        _invitationService = invitationService;
        _userManager = userManager;
    }

    /// <summary>
    /// The form, its notes and email preview, and the sender's recorded invitations (DESIGN 7.5). The
    /// success alert comes back from the redirect, so a refresh never re-sends an invitation.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        return View(await BuildPageAsync(user, new InviteFriendFormModel(), page, cancellationToken));
    }

    /// <summary>
    /// Sends one invitation (POST with anti-forgery). A rejected attempt re-renders the form with the
    /// service's message and keeps what the sender typed; a sent one redirects, so the email cannot be
    /// repeated by refreshing.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Index(
        InviteFriendFormModel form,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        form.RecipientEmail = form.RecipientEmail?.Trim() ?? string.Empty;
        form.PersonalMessage = string.IsNullOrWhiteSpace(form.PersonalMessage)
            ? null
            : form.PersonalMessage.Trim();

        if (!ModelState.IsValid)
        {
            return View(await BuildPageAsync(user, form, page, cancellationToken));
        }

        var outcome = await _invitationService.SendAsync(
            new InvitationRequest(user.Id, user.FullName, form.RecipientEmail, form.PersonalMessage),
            cancellationToken);

        if (outcome.Kind == InvitationOutcomeKind.Sent)
        {
            TempData["InvitationSent"] = outcome.RecipientEmail;
            return RedirectToAction(nameof(Index));
        }

        // A duplicate or an invalid address belongs to the email field; a reached limit is about the
        // sender, so it is shown in the summary above the form.
        var field = outcome.Kind == InvitationOutcomeKind.LimitReached
            ? string.Empty
            : nameof(form.RecipientEmail);

        ModelState.AddModelError(
            field,
            outcome.ErrorMessage ?? "The invitation could not be sent. Please try again.");

        return View(await BuildPageAsync(user, form, page, cancellationToken));
    }

    /// <summary>
    /// Builds the page: the account navigation summary, the form, the preview built by the same service
    /// call that builds the email, the success alert, and the paged sent list.
    /// </summary>
    private async Task<InviteFriendsViewModel> BuildPageAsync(
        ApplicationUser user,
        InviteFriendFormModel form,
        int page,
        CancellationToken cancellationToken)
    {
        var listing = await _invitationService.GetHistoryAsync(user.Id, page, cancellationToken);
        var preview = _invitationService.BuildPreview(user.FullName, form.PersonalMessage);

        var rows = listing.Items.Items
            .Select(invitation => new InvitationRowModel(
                invitation.RecipientEmail,
                PakistanTime.FormatDate(invitation.CreatedAtUtc),
                StatusBadges.ForInvitation(invitation.Status)))
            .ToList();

        return new InviteFriendsViewModel
        {
            Navigation = new AccountNavViewModel(
                user.FullName,
                user.Email ?? string.Empty,
                PakistanTime.ToPakistan(user.CreatedAtUtc)
                    .ToString("MMMM yyyy", CultureInfo.InvariantCulture)),
            Form = form,
            Preview = new InvitePreviewModel(
                preview.Subject,
                preview.Paragraphs,
                preview.ActionLabel,
                preview.ActionUrl,
                preview.Note),
            Invitations = rows,
            Pagination = new PaginationModel(
                listing.Items.Page,
                listing.Items.TotalPages,
                number => PageUrl(number)),
            HasInvitations = listing.Items.TotalCount > 0,
            SentTo = TempData["InvitationSent"] as string
        };
    }

    /// <summary>The sent-list URL for a page, with no page value on the first page.</summary>
    private string PageUrl(int page) => page > 1
        ? Url.Action(nameof(Index), "Invitation", new { page }) ?? $"/Invitation?page={page}"
        : Url.Action(nameof(Index), "Invitation") ?? "/Invitation";
}
