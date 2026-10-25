using System.ComponentModel.DataAnnotations;
using E_project.Helpers;
using E_project.Models;
using E_project.Services.Contact;
using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Admin;

/// <summary>One status tab of the inbox (DESIGN 8.11): New, Replied, or All.</summary>
/// <param name="Label">The tab text.</param>
/// <param name="Url">The tab destination, keeping the current search.</param>
/// <param name="IsCurrent">True for the selected tab; it carries <c>aria-current</c>.</param>
public sealed record QueryTabModel(string Label, string Url, bool IsCurrent);

/// <summary>
/// One row of the Admin inbox (DESIGN 8.11): subject, sender, received time, age, and status. A New query
/// older than the reply target also carries the Overdue badge.
/// </summary>
/// <param name="Id">The query key.</param>
/// <param name="Subject">The subject exactly as submitted (plain text).</param>
/// <param name="Name">The sender's name.</param>
/// <param name="Email">The sender's email address.</param>
/// <param name="ReceivedText">The received time in Pakistan time (DESIGN 9.8).</param>
/// <param name="AgeText">How long ago the query arrived.</param>
/// <param name="Status">The New, Replied, or Closed badge (DESIGN 9.4).</param>
/// <param name="IsOverdue">True for a New query older than the reply target.</param>
/// <param name="DetailsUrl">The query page destination.</param>
public sealed record QueryListRowModel(
    int Id,
    string Subject,
    string Name,
    string Email,
    string ReceivedText,
    string AgeText,
    StatusBadgeModel Status,
    bool IsOverdue,
    string DetailsUrl);

/// <summary>
/// The Admin inbox page (DESIGN 8.11): the status tabs, the search box, the paged table, and the result
/// count.
/// </summary>
public sealed class QueryListViewModel
{
    public required IReadOnlyList<QueryTabModel> Tabs { get; init; }

    /// <summary>The search bar; it submits as a normal GET so the inbox works without JavaScript.</summary>
    public required FilterBarModel FilterBar { get; init; }

    public required PagedResult<QueryListRowModel> Page { get; init; }

    public required PaginationModel Pagination { get; init; }

    public required string ResultCountLabel { get; init; }

    /// <summary>The Clear filters destination; the bar shows the link only while a filter is active.</summary>
    public string? ClearFiltersUrl { get; init; }

    /// <summary>True when at least one query exists, so the page can tell "none yet" from "no matches".</summary>
    public bool HasAnyQuery { get; init; }
}

/// <summary>
/// The Admin reply composer (DESIGN 8.11). The reply is plain text and is never rendered as HTML.
/// </summary>
public sealed class QueryReplyFormViewModel
{
    /// <summary>The stored reply length (ARCHITECTURE Section 28.4).</summary>
    public const int ReplyMaxLength = 4000;

    /// <summary>Required; up to 4,000 characters.</summary>
    [Required(ErrorMessage = "Enter your reply.")]
    [StringLength(ReplyMaxLength, ErrorMessage = "Please keep the reply to 4,000 characters or fewer.")]
    [Display(Name = "Reply")]
    public string ReplyText { get; set; } = string.Empty;
}

/// <summary>
/// The Admin query page (DESIGN 8.11): the subject and sender, the message, the stored reply, and the
/// composer while the query can still be answered. The secondary action marks it Closed.
/// </summary>
public sealed class QueryDetailsViewModel
{
    public required AdminQueryDetails Details { get; init; }

    public required StatusBadgeModel Status { get; init; }

    /// <summary>The text the Admin typed in the composer, kept when the form is re-rendered after an error.</summary>
    public string ReplyText { get; set; } = string.Empty;

    /// <summary>The message time in Pakistan time (DESIGN 9.8).</summary>
    public required string ReceivedText { get; init; }

    /// <summary>How long ago the query arrived.</summary>
    public required string AgeText { get; init; }

    /// <summary>The reply time in Pakistan time, or <c>null</c> while unanswered.</summary>
    public string? RepliedText { get; init; }

    /// <summary>The reply POST destination.</summary>
    public required string ReplyUrl { get; init; }

    /// <summary>The Close POST destination.</summary>
    public required string CloseUrl { get; init; }

    /// <summary>The inbox destination.</summary>
    public required string BackUrl { get; init; }

    /// <summary>True while the query is New or Replied and holds no reply.</summary>
    public bool CanReply =>
        Details.Status != ContactQueryStatus.Closed
        && string.IsNullOrWhiteSpace(Details.ReplyText);

    /// <summary>True while the query is not already Closed.</summary>
    public bool CanClose => Details.Status != ContactQueryStatus.Closed;
}
