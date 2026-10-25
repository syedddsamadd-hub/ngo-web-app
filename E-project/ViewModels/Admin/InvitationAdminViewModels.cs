using E_project.Helpers;
using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Admin;

/// <summary>
/// One row of the read-only invitations list (DESIGN 8.14): the sender, the recipient email, the date,
/// and the status. There is no action column: an invitation record is never edited or deleted.
/// </summary>
/// <param name="SenderName">The sender's full name.</param>
/// <param name="SenderEmail">The sender's email address, or "Not provided".</param>
/// <param name="RecipientEmail">The invited address exactly as it was recorded.</param>
/// <param name="DateText">When the invitation was attempted, in Pakistan time (DESIGN 9.8).</param>
/// <param name="Status">The Sent or Failed badge (DESIGN 9.4).</param>
public sealed record InvitationListRowModel(
    string SenderName,
    string SenderEmail,
    string RecipientEmail,
    string DateText,
    StatusBadgeModel Status);

/// <summary>
/// The Admin invitations page (DESIGN 8.14): the paged table, its result count, and the pagination. The
/// design approves no filter, so the page has no toolbar.
/// </summary>
public sealed class InvitationListViewModel
{
    /// <summary>The requested page of invitations, newest first.</summary>
    public required PagedResult<InvitationListRowModel> Page { get; init; }

    /// <summary>The pagination links.</summary>
    public required PaginationModel Pagination { get; init; }

    /// <summary>The result count line, in the listing pages' shared wording.</summary>
    public required string ResultCountLabel { get; init; }

    /// <summary>True when at least one invitation exists, so the page shows its empty state.</summary>
    public bool HasAnyInvitation { get; init; }
}
