using E_project.Helpers;
using E_project.Models;

namespace E_project.Services.Contact;

/// <summary>
/// The three DESIGN 8.11 status tabs. A Closed query is reachable through All, because the design lists
/// only New, Replied, and All.
/// </summary>
public enum AdminQueryFilter
{
    New,
    Replied,
    All
}

/// <summary>One Admin inbox read (DESIGN 8.11): the search text, the status tab, and the page.</summary>
/// <param name="Search">The search text, or <c>null</c> when the box is empty.</param>
/// <param name="Filter">The selected status tab.</param>
/// <param name="Page">The requested page, one-based.</param>
public sealed record AdminQueryQuery(string? Search, AdminQueryFilter Filter, int Page);

/// <summary>
/// One row of the Admin inbox (DESIGN 8.11). The age and the Overdue state are computed by the service, so
/// the list and the query page read the same rule (ARCHITECTURE Section 24.5).
/// </summary>
/// <param name="Id">The query key, used for the query page link.</param>
/// <param name="Subject">The subject exactly as submitted (plain text).</param>
/// <param name="Name">The sender's name.</param>
/// <param name="Email">The sender's email address.</param>
/// <param name="CreatedAtUtc">When the query was raised, in UTC.</param>
/// <param name="Status">New, Replied, or Closed (DESIGN 9.4).</param>
/// <param name="IsOverdue">
/// True only for a New query older than the configured reply target (DESIGN 8.11).
/// </param>
public sealed record AdminQueryRow(
    int Id,
    string Subject,
    string Name,
    string Email,
    DateTimeOffset CreatedAtUtc,
    ContactQueryStatus Status,
    bool IsOverdue);

/// <summary>
/// The Admin inbox, one page at a time (DESIGN 8.11; ARCHITECTURE Section 29: Admin lists hold 15 rows).
/// </summary>
/// <param name="Page">The rows on the requested page, newest first.</param>
/// <param name="Search">The normalized search text, or <c>null</c>.</param>
/// <param name="Filter">The selected status tab.</param>
/// <param name="TotalQueryCount">Every stored query, so the page can tell "none yet" from "no matches".</param>
public sealed record AdminQueryListing(
    PagedResult<AdminQueryRow> Page,
    string? Search,
    AdminQueryFilter Filter,
    int TotalQueryCount);

/// <summary>
/// One query as the Admin query page shows it (DESIGN 8.11): the sender, the message, the reply when one
/// exists, and the status. Passwords and tokens are never part of this record (DESIGN 8.11).
/// </summary>
/// <param name="Id">The query key.</param>
/// <param name="Subject">The subject exactly as submitted (plain text).</param>
/// <param name="Name">The sender's name.</param>
/// <param name="Email">The sender's email address, used for the reply and the mailto link.</param>
/// <param name="Phone">The optional phone number from the Contact Us form.</param>
/// <param name="Message">The message body, plain text; it is never logged.</param>
/// <param name="CreatedAtUtc">When the query was raised, in UTC.</param>
/// <param name="Status">New, Replied, or Closed (DESIGN 9.4).</param>
/// <param name="IsOverdue">True only for a New query older than the configured reply target.</param>
/// <param name="ReplyText">The stored reply, or <c>null</c> while the query is unanswered.</param>
/// <param name="RepliedAtUtc">When the reply was sent, or <c>null</c> while unanswered.</param>
public sealed record AdminQueryDetails(
    int Id,
    string Subject,
    string Name,
    string Email,
    string? Phone,
    string Message,
    DateTimeOffset CreatedAtUtc,
    ContactQueryStatus Status,
    bool IsOverdue,
    string? ReplyText,
    DateTimeOffset? RepliedAtUtc);

/// <summary>The result of a reply attempt (DESIGN 8.11).</summary>
public enum AdminQueryReplyStatus
{
    /// <summary>The reply was stored; <see cref="AdminQueryReplyOutcome.EmailSent"/> says whether it was emailed.</summary>
    Sent,

    /// <summary>The reply text is empty or longer than the stored column; <see cref="AdminQueryReplyOutcome.Error"/> explains.</summary>
    Invalid,

    /// <summary>The id does not exist.</summary>
    NotFound,

    /// <summary>A reply is already stored; the composer is not offered again.</summary>
    AlreadyReplied,

    /// <summary>The query is Closed, so it cannot be answered (DESIGN 8.11).</summary>
    Closed
}

/// <summary>
/// The outcome of one reply (DESIGN 8.11). A failed email never undoes the stored reply, matching the
/// acknowledgment rule (ARCHITECTURE Sections 24.5 and 30).
/// </summary>
/// <param name="Status">What happened.</param>
/// <param name="EmailSent">True when the reply email was accepted by the SMTP server.</param>
/// <param name="Error">The message to show under the reply field for <see cref="AdminQueryReplyStatus.Invalid"/>.</param>
public sealed record AdminQueryReplyOutcome(
    AdminQueryReplyStatus Status,
    bool EmailSent = false,
    string? Error = null)
{
    public static AdminQueryReplyOutcome Sent(bool emailSent) =>
        new(AdminQueryReplyStatus.Sent, emailSent);

    public static AdminQueryReplyOutcome Invalid(string error) =>
        new(AdminQueryReplyStatus.Invalid, Error: error);

    public static AdminQueryReplyOutcome NotFound() => new(AdminQueryReplyStatus.NotFound);

    public static AdminQueryReplyOutcome AlreadyReplied() => new(AdminQueryReplyStatus.AlreadyReplied);

    public static AdminQueryReplyOutcome Closed() => new(AdminQueryReplyStatus.Closed);
}

/// <summary>The result of marking a query Closed (DESIGN 8.11).</summary>
public enum AdminQueryCloseStatus
{
    Closed,
    NotFound,
    AlreadyClosed
}
