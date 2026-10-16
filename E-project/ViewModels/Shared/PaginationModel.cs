namespace E_project.ViewModels.Shared;

/// <summary>
/// Pagination for a result list (DESIGN 9.3): Previous, page numbers with ellipsis for long ranges, and
/// Next. The caller supplies the URL builder, so the partial never guesses a route; a page that already
/// has a <c>PagedResult&lt;T&gt;</c> builds one from its page, total pages, and route values.
/// </summary>
public sealed class PaginationModel
{
    /// <summary>Longest range that is shown in full before ellipses are used (DESIGN 9.3).</summary>
    private const int FullRangeLimit = 7;

    /// <param name="page">The current page, one-based.</param>
    /// <param name="totalPages">The total number of pages.</param>
    /// <param name="urlFor">Builds the destination for a page number.</param>
    public PaginationModel(int page, int totalPages, Func<int, string> urlFor)
    {
        ArgumentNullException.ThrowIfNull(urlFor);

        TotalPages = Math.Max(1, totalPages);
        Page = Math.Clamp(page, 1, TotalPages);
        UrlFor = urlFor;
        Pages = BuildPages(Page, TotalPages);
    }

    /// <summary>The current page, always between 1 and <see cref="TotalPages"/>.</summary>
    public int Page { get; }

    /// <summary>The total number of pages, at least 1.</summary>
    public int TotalPages { get; }

    /// <summary>Builds the destination for a page number.</summary>
    public Func<int, string> UrlFor { get; }

    /// <summary>The page numbers to show, where <c>null</c> is an ellipsis.</summary>
    public IReadOnlyList<int?> Pages { get; }

    public bool HasPrevious => Page > 1;

    public bool HasNext => Page < TotalPages;

    public int PreviousPage => Math.Max(1, Page - 1);

    public int NextPage => Math.Min(TotalPages, Page + 1);

    /// <summary>True when there is more than one page, so the caller can hide the whole control.</summary>
    public bool IsVisible => TotalPages > 1;

    private static IReadOnlyList<int?> BuildPages(int page, int totalPages)
    {
        if (totalPages <= FullRangeLimit)
        {
            return Enumerable.Range(1, totalPages).Cast<int?>().ToList();
        }

        var pages = new List<int?> { 1 };
        var start = Math.Max(2, page - 1);
        var end = Math.Min(totalPages - 1, page + 1);

        if (start > 2)
        {
            pages.Add(null);
        }

        for (var number = start; number <= end; number++)
        {
            pages.Add(number);
        }

        if (end < totalPages - 1)
        {
            pages.Add(null);
        }

        pages.Add(totalPages);
        return pages;
    }
}
