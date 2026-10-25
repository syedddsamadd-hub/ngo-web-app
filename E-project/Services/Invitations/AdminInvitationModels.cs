using E_project.Helpers;
using E_project.Models;

namespace E_project.Services.Invitations;

/// <summary>
/// One Admin invitations read (DESIGN 8.14): the requested page. The list is read-only, and the design
/// approves no filter, so the page number is the whole query.
/// </summary>
/// <param name="Page">The requested page, one-based.</param>
public sealed record AdminInvitationQuery(int Page);

/// <summary>
/// One row of the read-only invitations list (DESIGN 8.14): the sender, the recipient email, the date,
/// and the status. It carries no message body, because the design lists only the four columns.
/// </summary>
/// <param name="Id">The invitation key; it is not shown on the page.</param>
/// <param name="SenderName">The sender's full name.</param>
/// <param name="SenderEmail">The sender's email address, or an empty string when the account has none.</param>
/// <param name="RecipientEmail">The invited address exactly as it was recorded.</param>
/// <param name="CreatedAtUtc">When the invitation was attempted, in UTC; the page shows Pakistan time.</param>
/// <param name="Status">Sent or Failed (DESIGN 9.4).</param>
public sealed record AdminInvitationRow(
    int Id,
    string SenderName,
    string SenderEmail,
    string RecipientEmail,
    DateTimeOffset CreatedAtUtc,
    InvitationStatus Status);

/// <summary>The invitations list: one page, newest first (DESIGN 8.14).</summary>
/// <param name="Page">The paged rows.</param>
/// <param name="TotalInvitationCount">Every stored invitation, so the page can show its empty state.</param>
public sealed record AdminInvitationListing(
    PagedResult<AdminInvitationRow> Page,
    int TotalInvitationCount);
