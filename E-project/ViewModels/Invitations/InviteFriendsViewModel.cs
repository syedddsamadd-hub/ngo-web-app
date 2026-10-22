using System.ComponentModel.DataAnnotations;
using E_project.ViewModels.MyAccount;
using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Invitations;

/// <summary>
/// The Invite a friend form (DESIGN 7.5; PRD Section 13). One recipient per submission, plus an optional
/// plain-text message of up to 300 characters; the service applies the same limits again server-side.
/// </summary>
public sealed class InviteFriendFormModel
{
    /// <summary>The friend's address; validated on the server before anything is sent.</summary>
    [Required(ErrorMessage = "Please enter your friend's email address.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(254, ErrorMessage = "The email address cannot be longer than 254 characters.")]
    [Display(Name = "Friend's email")]
    public string RecipientEmail { get; set; } = string.Empty;

    /// <summary>The optional personal message, plain text and HTML-encoded in the email (RULES 12).</summary>
    [StringLength(300, ErrorMessage = "Your message cannot be longer than 300 characters.")]
    [Display(Name = "Personal message")]
    public string? PersonalMessage { get; set; }
}

/// <summary>
/// The invitation email exactly as the page previews it (DESIGN 7.5). It is built by the same service
/// method that builds the real message, so the two cannot drift apart.
/// </summary>
/// <param name="Subject">The email subject.</param>
/// <param name="Paragraphs">The body paragraphs, plain text.</param>
/// <param name="ActionLabel">The register button label.</param>
/// <param name="ActionUrl">The register destination.</param>
/// <param name="Note">The small-print line under the action.</param>
public sealed record InvitePreviewModel(
    string Subject,
    IReadOnlyList<string> Paragraphs,
    string ActionLabel,
    string ActionUrl,
    string Note);

/// <summary>One sent invitation (DESIGN 7.5): the address, the date, and the Sent or Failed badge.</summary>
public sealed record InvitationRowModel(
    string RecipientEmail,
    string DateLabel,
    StatusBadgeModel Status);

/// <summary>
/// Invite Friends (DESIGN 7.5): the form card with its notes and preview, the success alert, and the
/// sender's recorded invitations.
/// </summary>
public sealed class InviteFriendsViewModel
{
    /// <summary>The shared account navigation's user summary.</summary>
    public required AccountNavViewModel Navigation { get; init; }

    /// <summary>The form values (kept after a rejected attempt).</summary>
    public required InviteFriendFormModel Form { get; init; }

    /// <summary>The invitation email, shown by the "Preview the email" toggle.</summary>
    public required InvitePreviewModel Preview { get; init; }

    /// <summary>The sender's recorded invitations on this page, newest first.</summary>
    public required IReadOnlyList<InvitationRowModel> Invitations { get; init; }

    /// <summary>Pagination for the sent list (10 per page).</summary>
    public required PaginationModel Pagination { get; init; }

    /// <summary>True when no invitation was recorded yet, which shows the list's empty state.</summary>
    public required bool HasInvitations { get; init; }

    /// <summary>The address just invited, shown in the approved status alert after the redirect.</summary>
    public string? SentTo { get; init; }

    /// <summary>The personal-message limit, shown by the character counter.</summary>
    public int MessageMaxLength => 300;

    /// <summary>DESIGN 7.5's sending-limit note.</summary>
    public string LimitNote =>
        "You can send up to 5 invitations per day, and the same friend only once every 7 days.";
}
