using E_project.Helpers;
using E_project.Models;

namespace E_project.Services.Invitations;

/// <summary>
/// One invitation as it arrives from the form (PRD Section 13; RULES Section 12). Nothing here is
/// trusted: the service trims, validates, and limits it before any row or email exists.
/// </summary>
/// <param name="SenderUserId">The signed-in sender, taken from the cookie by the controller.</param>
/// <param name="SenderFullName">The sender's name, used in the email and the preview.</param>
/// <param name="RecipientEmail">The friend's address as typed.</param>
/// <param name="PersonalMessage">The optional plain-text message, up to 300 characters.</param>
public sealed record InvitationRequest(
    string SenderUserId,
    string SenderFullName,
    string? RecipientEmail,
    string? PersonalMessage);

/// <summary>
/// What one invitation attempt did (PRD Section 13). Every outcome except <see cref="Sent"/> writes no
/// row and sends no email, so a rejected attempt cannot mail an address.
/// </summary>
public enum InvitationOutcomeKind
{
    /// <summary>The email was handed to the mail service and the row records Sent or Failed.</summary>
    Sent,

    /// <summary>The address is empty, too long, or not a valid email address.</summary>
    InvalidRecipient,

    /// <summary>The same sender already invited this address inside the last 7 days.</summary>
    AlreadyInvited,

    /// <summary>The sender already used the 5 invitations allowed in 24 hours.</summary>
    LimitReached
}

/// <summary>
/// The outcome of one invitation attempt. A rejection is a normal result, so the form can show its
/// message and keep what the sender typed.
/// </summary>
/// <param name="Kind">What happened.</param>
/// <param name="RecipientEmail">The trimmed, lower-cased address, shown again on a rejection.</param>
/// <param name="ErrorMessage">The message for the form, or <c>null</c> when the invitation was sent.</param>
public sealed record InvitationOutcome(
    InvitationOutcomeKind Kind,
    string RecipientEmail,
    string? ErrorMessage = null)
{
    public static InvitationOutcome Sent(string recipientEmail) =>
        new(InvitationOutcomeKind.Sent, recipientEmail);

    public static InvitationOutcome Rejected(InvitationOutcomeKind kind, string recipientEmail, string message) =>
        new(kind, recipientEmail, message);
}

/// <summary>One row of the sender's sent invitations (DESIGN 7.5): address, date, and status.</summary>
/// <param name="Id">The invitation key.</param>
/// <param name="RecipientEmail">The address the invitation went to.</param>
/// <param name="CreatedAtUtc">When it was recorded, shown in Pakistan time.</param>
/// <param name="Status">Sent or Failed (DESIGN 9.4 badge).</param>
public sealed record InvitationListItem(
    int Id,
    string RecipientEmail,
    DateTimeOffset CreatedAtUtc,
    InvitationStatus Status);

/// <summary>The sent-invitations list: the sender's own rows, 10 per page (ARCHITECTURE Section 29).</summary>
/// <param name="Items">The rows on the requested page, newest first.</param>
public sealed record InvitationListing(PagedResult<InvitationListItem> Items);

/// <summary>
/// The invitation email as the sender previews it and as it is sent (DESIGN 7.5's "Preview the email").
/// One source keeps the preview and the real message identical.
/// </summary>
/// <param name="Subject">The email subject.</param>
/// <param name="Heading">The heading inside the branded shell.</param>
/// <param name="Paragraphs">The body paragraphs, already plain text.</param>
/// <param name="ActionLabel">The button label of the register link.</param>
/// <param name="ActionUrl">The safe public register link, built from <c>App:PublicBaseUrl</c>.</param>
/// <param name="Note">The small-print line under the action.</param>
public sealed record InvitationPreview(
    string Subject,
    string Heading,
    IReadOnlyList<string> Paragraphs,
    string ActionLabel,
    string ActionUrl,
    string Note);
