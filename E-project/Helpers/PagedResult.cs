namespace E_project.Helpers;

/// <summary>
/// One page of a server-side paged list, shaped for the pagination pattern in DESIGN Section 9.3
/// (a list with Previous, page numbers with ellipsis, and Next, plus "Page X of Y" on mobile).
/// <para>
/// Page sizes are the approved values from ARCHITECTURE Section 29 and stay with the page that lists
/// the data (NGOs 12, programmes 8, causes 9, gallery cards 9, account lists 10, Admin lists 15).
/// The page number comes from the query string; this type only describes the result.
/// </para>
/// </summary>
/// <typeparam name="T">The item type shown on the page.</typeparam>
public sealed class PagedResult<T>
{
    public PagedResult(IReadOnlyList<T> items, int page, int pageSize, int totalCount)
    {
        Items = items ?? Array.Empty<T>();
        Page = Math.Max(1, page);
        PageSize = Math.Max(1, pageSize);
        TotalCount = Math.Max(0, totalCount);
        TotalPages = TotalCount == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
    }

    /// <summary>An empty page, used when a listing has no results and shows the empty state (DESIGN 9.5).</summary>
    public static PagedResult<T> Empty(int pageSize) => new(Array.Empty<T>(), 1, pageSize, 0);

    public IReadOnlyList<T> Items { get; }

    /// <summary>The requested page, normalised to 1 or higher.</summary>
    public int Page { get; }

    public int PageSize { get; }

    public int TotalCount { get; }

    /// <summary>Total pages; 0 when there are no items. Hide the pagination control when it is 1 or less.</summary>
    public int TotalPages { get; }

    public bool HasPrevious => Page > 1;

    public bool HasNext => Page < TotalPages;


    /// <summary>1-based number of the first item on this page, or 0 when the page is empty.</summary>
    public int FirstItemNumber => TotalCount == 0 ? 0 : ((Page - 1) * PageSize) + 1;

    /// <summary>1-based number of the last item on this page, or 0 when the page is empty.</summary>
    public int LastItemNumber => Math.Min(Page * PageSize, TotalCount);
}
