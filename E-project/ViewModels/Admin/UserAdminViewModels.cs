using E_project.Helpers;
using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Admin;

/// <summary>
/// One row of the read-only Admin Users list (DESIGN 8.12): name, email, phone, registered date, donations
/// count, and whether the profile is complete. There is no action column: this page never edits or deletes
/// an account.
/// </summary>
/// <param name="FullName">The registered full name.</param>
/// <param name="Email">The account email, or "Not provided" when the account has none.</param>
/// <param name="PhoneLabel">The phone number, or "Not provided" while the profile is incomplete.</param>
/// <param name="HasPhone">False when the phone is missing, so the page can mute the placeholder.</param>
/// <param name="RegisteredDateText">The registration date in Pakistan time, "12 Oct 2026".</param>
/// <param name="DonationCount">Every donation record the account holds.</param>
/// <param name="ProfileCompleteLabel">"Yes" or "No", so the state never relies on colour alone.</param>
public sealed record UserListRowModel(
    string FullName,
    string Email,
    string PhoneLabel,
    bool HasPhone,
    string RegisteredDateText,
    int DonationCount,
    string ProfileCompleteLabel);

/// <summary>
/// The Admin Users page (DESIGN 8.12): the shared filter bar with its search and registered date range, the
/// paged rows, the result count, and the pagination, all built by the controller from one service read.
/// </summary>
public sealed class UserListViewModel
{
    /// <summary>The toolbar filters (search, registered from, registered to).</summary>
    public required FilterBarModel FilterBar { get; init; }

    /// <summary>The requested page of accounts.</summary>
    public required PagedResult<UserListRowModel> Page { get; init; }

    /// <summary>The pagination links, built from the current filters.</summary>
    public required PaginationModel Pagination { get; init; }

    /// <summary>The result count line, in the listing pages' shared wording.</summary>
    public required string ResultCountLabel { get; init; }

    /// <summary>The Clear filters destination; the bar shows the link only while a filter is active.</summary>
    public string? ClearFiltersUrl { get; init; }

    /// <summary>True when at least one account exists, so the page can tell "none yet" from "no matches".</summary>
    public bool HasAnyUser { get; init; }
}
