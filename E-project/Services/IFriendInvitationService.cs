using E_project.Services.Invitations;

namespace E_project.Services;

/// <summary>
/// Friend invitation emails (PRD Section 13; DESIGN 7.5; RULES Section 12). It is the only place an
/// invitation is validated, limited, recorded, or sent: the controller stays a request/response layer and
/// no SMTP code exists outside <see cref="IEmailService"/>.
/// </summary>
public interface IFriendInvitationService
{
    /// <summary>
    /// Sends one invitation: validates the address, applies the 7-day recipient rule and the 5-per-24-hour
    /// limit, sends the email through <see cref="IEmailService"/>, and records the attempt with the Sent or
    /// Failed status. A delivery failure is still recorded, as PRD 13 requires.
    /// </summary>
    Task<InvitationOutcome> SendAsync(
        InvitationRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// The sender's own recorded invitations, newest first, 10 per page (DESIGN 7.5;
    /// ARCHITECTURE Section 29). Only this sender's rows are read.
    /// </summary>
    Task<InvitationListing> GetHistoryAsync(
        string senderUserId,
        int page,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// The invitation email as the page previews it (DESIGN 7.5). The same content is used for the real
    /// message, so the preview cannot drift from what is sent.
    /// </summary>
    InvitationPreview BuildPreview(string senderFullName, string? personalMessage);
}
