using E_project.Helpers;
using E_project.Models;

namespace E_project.Services.Contact;

/// <summary>
/// One query in the signed-in user's own list (DESIGN 7.6): the subject, when it was raised, its status,
/// and whether the team has answered it. Only rows whose <c>UserId</c> is the current account are read, so
/// a guest query and another user's query can never appear.
/// </summary>
/// <param name="Id">The query key, used for the thread link.</param>
/// <param name="Subject">The subject exactly as it was submitted (plain text).</param>
/// <param name="Status">New, Replied, or Closed (DESIGN 9.4).</param>
/// <param name="CreatedAtUtc">When the query was raised, in UTC.</param>
/// <param name="IsAnswered">
/// True when the Admin's reply text is present. A query can be Closed without a reply, so this is read
/// from the reply itself rather than from the status.
/// </param>
public sealed record MyQueryListItem(
    int Id,
    string Subject,
    ContactQueryStatus Status,
    DateTimeOffset CreatedAtUtc,
    bool IsAnswered);

/// <summary>
/// The signed-in user's own queries, one page at a time, newest first (ARCHITECTURE Section 29: My
/// Queries holds 10 per page).
/// </summary>
/// <param name="Items">The rows on the requested page, newest first.</param>
public sealed record MyQueryListing(PagedResult<MyQueryListItem> Items);

/// <summary>
/// One query as its conversation view shows it (DESIGN 7.6): the user's own message with the name and
/// date it was submitted under, the status, and the team's reply when one exists. It is loaded for the
/// signed-in owner only, so another user's query answers 404 (RULES Section 9.2).
/// </summary>
/// <param name="Id">The query key.</param>
/// <param name="Subject">The subject exactly as it was submitted (plain text).</param>
/// <param name="Status">New, Replied, or Closed (DESIGN 9.4).</param>
/// <param name="Name">The name the query was submitted under.</param>
/// <param name="Message">The message body, plain text; it is never logged.</param>
/// <param name="CreatedAtUtc">When the query was raised, in UTC.</param>
/// <param name="ReplyText">The Admin's reply, or <c>null</c> while the query is unanswered.</param>
/// <param name="RepliedAtUtc">When the reply was sent, or <c>null</c> while the query is unanswered.</param>
public sealed record MyQueryThread(
    int Id,
    string Subject,
    ContactQueryStatus Status,
    string Name,
    string Message,
    DateTimeOffset CreatedAtUtc,
    string? ReplyText,
    DateTimeOffset? RepliedAtUtc);
