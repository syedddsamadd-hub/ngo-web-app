using E_project.Helpers;

namespace E_project.Services.Causes;

/// <summary>
/// The already-trimmed filter, sort, and paging values of the Causes page (ARCHITECTURE Section 27:
/// <c>category</c>, <c>ngo</c>, <c>q</c>, <c>sort</c>, <c>page</c>). The category arrives as the name the
/// design's URLs use (<c>/Causes?category=Health+Care</c>) and the service resolves it against the active
/// categories, so an unknown or inactive name simply means "all categories".
/// </summary>
/// <param name="CategoryName">The selected category name, or <c>null</c>/blank for all categories.</param>
/// <param name="NgoId">The selected active NGO, or <c>null</c> for all NGOs.</param>
/// <param name="Search">The trimmed search term (2 to 100 characters), or <c>null</c>.</param>
/// <param name="Sort">The requested order.</param>
/// <param name="Page">The one-based page number; the service clamps it to the real range.</param>
public sealed record CauseQuery(
    string? CategoryName = null,
    int? NgoId = null,
    string? Search = null,
    CauseSort Sort = CauseSortValues.Default,
    int Page = 1);

/// <summary>
/// Everything the Causes page needs in one call: the category tiles, the NGO options, the resolved
/// selection (so the page can highlight a tile and show chips), and the paged causes.
/// </summary>
/// <param name="Categories">The active categories with their active-cause counts.</param>
/// <param name="Ngos">The active NGOs that have at least one active cause.</param>
/// <param name="TotalActiveCauses">Active causes of active NGOs across every category.</param>
/// <param name="SelectedCategory">The resolved category, or <c>null</c> when all are shown.</param>
/// <param name="SelectedNgoId">The resolved NGO id, or <c>null</c> when all are shown.</param>
/// <param name="Causes">The requested page of causes.</param>
public sealed record CauseListing(
    IReadOnlyList<CauseCategorySummary> Categories,
    IReadOnlyList<NgoFilterOption> Ngos,
    int TotalActiveCauses,
    CauseCategorySummary? SelectedCategory,
    int? SelectedNgoId,
    PagedResult<CauseListItem> Causes);
