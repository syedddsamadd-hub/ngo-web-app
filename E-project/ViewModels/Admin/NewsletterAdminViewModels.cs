using E_project.Helpers;
using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Admin;

/// <summary>
/// One row of the Admin newsletter subscribers list (DESIGN 8.17): the address, when it subscribed, its
/// state, and the one action that flips it. The row never carries the unsubscribe token.
/// </summary>
/// <param name="Id">The subscriber key, used only to build the row's action.</param>
/// <param name="Email">The stored address.</param>
/// <param name="SubscribedOnText">When the address subscribed, in Pakistan time (DESIGN 9.8).</param>
/// <param name="IsActive">True while the address still receives the newsletter.</param>
/// <param name="Status">The Active or Unsubscribed badge (DESIGN 9.4).</param>
/// <param name="StatusActionUrl">The POST destination that deactivates or reactivates this address.</param>
public sealed record NewsletterListRowModel(
    int Id,
    string Email,
    string SubscribedOnText,
    bool IsActive,
    StatusBadgeModel Status,
    string StatusActionUrl);

/// <summary>
/// The Admin newsletter subscribers page (DESIGN 8.17): the active-subscriber count above the table, the
/// shared filter bar with the email search and the status select, the paged table, and the pagination.
/// </summary>
public sealed class NewsletterListViewModel
{
    /// <summary>The search and status toolbar.</summary>
    public required FilterBarModel FilterBar { get; init; }

    /// <summary>The requested page of subscribers, newest subscription first.</summary>
    public required PagedResult<NewsletterListRowModel> Page { get; init; }

    /// <summary>The pagination links, built from the current filters.</summary>
    public required PaginationModel Pagination { get; init; }

    /// <summary>The result count line, in the listing pages' shared wording.</summary>
    public required string ResultCountLabel { get; init; }

    /// <summary>Every active address, regardless of the current filter (DESIGN 8.17).</summary>
    public required int ActiveSubscriberCount { get; init; }

    /// <summary>The muted line under the count, reading "of N stored addresses. Addresses are never deleted."</summary>
    public required string SubscriberTotalsLabel { get; init; }

    /// <summary>The Clear filters destination; the toolbar shows the link only while a filter is active.</summary>
    public string? ClearFiltersUrl { get; init; }

    /// <summary>True when at least one address is stored, so the page can tell "none yet" from "no matches".</summary>
    public bool HasAnySubscriber { get; init; }
}
