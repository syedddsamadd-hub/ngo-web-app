using E_project.Helpers;

namespace E_project.Services.Ngos;

/// <summary>
/// The already-trimmed filter, sort, and paging values of the NGO listing (ARCHITECTURE Section 27:
/// <c>q</c>, <c>category</c>, <c>city</c>, <c>sort</c>, <c>page</c>). The category arrives as a cause
/// category name and the city as the NGO's city text; the service resolves both against the active
/// records, so an unknown or deactivated value simply means "all" (DESIGN 6.6).
/// </summary>
/// <param name="CategoryName">The selected cause category name, or <c>null</c>/blank for all categories.</param>
/// <param name="City">The selected city, or <c>null</c>/blank for all cities.</param>
/// <param name="Search">The trimmed search term (2 to 100 characters), or <c>null</c>.</param>
/// <param name="Sort">The requested order.</param>
/// <param name="Page">The one-based page number; the service clamps it to the real range.</param>
public sealed record NgoQuery(
    string? CategoryName = null,
    string? City = null,
    string? Search = null,
    NgoSort Sort = NgoSortValues.Default,
    int Page = 1);

/// <summary>
/// Everything the NGO listing needs in one call: the filter options, the resolved selection (so the page
/// can show chips), the total for the header count, and the paged NGOs.
/// </summary>
/// <param name="Categories">The cause categories that at least one active NGO's active cause uses.</param>
/// <param name="Cities">The distinct cities of the active NGOs, in name order.</param>
/// <param name="TotalActiveNgos">Active NGOs across every filter, used by the page header count.</param>
/// <param name="SelectedCategory">The resolved category name, or <c>null</c> when all are shown.</param>
/// <param name="SelectedCity">The resolved city, or <c>null</c> when all are shown.</param>
/// <param name="Ngos">The requested page of NGOs.</param>
public sealed record NgoListing(
    IReadOnlyList<string> Categories,
    IReadOnlyList<string> Cities,
    int TotalActiveNgos,
    string? SelectedCategory,
    string? SelectedCity,
    PagedResult<NgoListItem> Ngos);
