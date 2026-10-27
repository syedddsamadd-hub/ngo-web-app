using E_project.Helpers;

namespace E_project.Services.Newsletter;

/// <summary>
/// The status filter the Admin newsletter list offers (DESIGN 8.17). A subscriber is either Active or
/// Unsubscribed; the address is never deleted, so there is no third stored state.
/// </summary>
public enum AdminNewsletterStatusFilter
{
    /// <summary>Every stored address.</summary>
    All,

    /// <summary>Addresses that still receive the newsletter.</summary>
    Active,

    /// <summary>Addresses that opted out, through the emailed link or the Admin action.</summary>
    Unsubscribed
}

/// <summary>
/// One Admin newsletter read (DESIGN 8.17): the email search, the status filter, and the requested page.
/// </summary>
/// <param name="Search">The email search text, or <c>null</c> when the box is empty.</param>
/// <param name="Status">The Active / Unsubscribed filter.</param>
/// <param name="Page">The requested page, one-based.</param>
public sealed record AdminNewsletterQuery(
    string? Search,
    AdminNewsletterStatusFilter Status,
    int Page);

/// <summary>
/// One row of the Admin newsletter list (DESIGN 8.17): the address, when it subscribed, and its state.
/// It carries no unsubscribe token, so the token can never reach the page (the same rule DESIGN 8.11
/// sets for query replies).
/// </summary>
/// <param name="Id">The subscriber key; it is not shown, it only builds the row's action.</param>
/// <param name="Email">The stored address, already lower-cased by the subscribe flow.</param>
/// <param name="SubscribedAtUtc">When the address subscribed, in UTC; the page shows Pakistan time.</param>
/// <param name="IsActive">True while the address still receives the newsletter.</param>
public sealed record AdminNewsletterRow(
    int Id,
    string Email,
    DateTimeOffset SubscribedAtUtc,
    bool IsActive);

/// <summary>The newsletter list: one page plus the two counts the page shows above the table.</summary>
/// <param name="Page">The paged rows, newest subscription first.</param>
/// <param name="Search">The normalised search text, or <c>null</c>, so the toolbar can echo it back.</param>
/// <param name="ActiveSubscriberCount">Every active address, regardless of the current filter (DESIGN 8.17).</param>
/// <param name="TotalSubscriberCount">Every stored address, so the page can tell "none yet" from "no matches".</param>
public sealed record AdminNewsletterListing(
    PagedResult<AdminNewsletterRow> Page,
    string? Search,
    int ActiveSubscriberCount,
    int TotalSubscriberCount);
