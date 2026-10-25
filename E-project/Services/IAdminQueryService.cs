using E_project.Services.Contact;

namespace E_project.Services;

/// <summary>
/// The Admin side of the Raise a Query workflow (DESIGN 8.11; TASKS P5-13): the inbox, one query with its
/// reply, the reply composer, and the Closed action.
/// <para>
/// This is the only writer of <c>ContactQuery.ReplyText</c>, <c>RepliedAtUtc</c>,
/// <c>RepliedByUserId</c>, and the Replied and Closed statuses, so My Queries and the Help Centre read
/// exactly what the Admin sent. The reply is stored first and then emailed through
/// <see cref="IEmailService"/>; a delivery failure never undoes the stored reply.
/// </para>
/// </summary>
public interface IAdminQueryService
{
    /// <summary>The inbox: the search, the New or Replied tab, and 15 rows per page, newest first.</summary>
    Task<AdminQueryListing> GetInboxAsync(
        AdminQueryQuery query,
        CancellationToken cancellationToken = default);

    /// <summary>One query with its message and reply, or <c>null</c> when the id does not exist.</summary>
    Task<AdminQueryDetails?> GetDetailsAsync(
        int id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Stores one reply, marks the query Replied, and emails it to the sender. A reply is refused when the
    /// query is Closed or already holds one, so an earlier answer is never silently replaced.
    /// </summary>
    Task<AdminQueryReplyOutcome> ReplyAsync(
        int id,
        string replyText,
        string adminUserId,
        CancellationToken cancellationToken = default);

    /// <summary>Marks a New or Replied query Closed (DESIGN 8.11).</summary>
    Task<AdminQueryCloseStatus> CloseAsync(
        int id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// The count of New queries, for the sidebar badge (DESIGN 8.2). Every Admin page reads it through the
    /// sidebar, so the badge follows a reply on the next page load.
    /// </summary>
    Task<int> GetNewCountAsync(CancellationToken cancellationToken = default);
}
