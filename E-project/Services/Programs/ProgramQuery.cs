using E_project.Helpers;

namespace E_project.Services.Programs;

/// <summary>
/// The three status choices of the Programmes page (DESIGN 6.8; ARCHITECTURE Section 27). "Upcoming"
/// means the start date is today or later in Pakistan time; it is the default.
/// </summary>
public enum ProgramStatus
{
    Upcoming,
    Completed,
    All
}

/// <summary>
/// The query-string values and approved labels for <see cref="ProgramStatus"/> (DESIGN 6.8).
/// </summary>
public static class ProgramStatusValues
{
    public const string Upcoming = "upcoming";
    public const string Completed = "completed";
    public const string All = "all";

    /// <summary>The default status, used when the query string is missing or unknown.</summary>
    public const ProgramStatus Default = ProgramStatus.Upcoming;

    /// <summary>Reads the <c>status</c> query value; anything unrecognised falls back to upcoming.</summary>
    public static ProgramStatus Parse(string? value) => value?.Trim().ToLowerInvariant() switch
    {
        Completed => ProgramStatus.Completed,
        All => ProgramStatus.All,
        _ => Default
    };

    /// <summary>The canonical query-string value for a status.</summary>
    public static string ToValue(ProgramStatus status) => status switch
    {
        ProgramStatus.Completed => Completed,
        ProgramStatus.All => All,
        _ => Upcoming
    };

    /// <summary>The approved label (DESIGN 6.8).</summary>
    public static string ToLabel(ProgramStatus status) => status switch
    {
        ProgramStatus.Completed => "Completed",
        ProgramStatus.All => "All",
        _ => "Upcoming"
    };
}

/// <summary>The two approved sort orders of the Programmes page (DESIGN 6.8; ARCHITECTURE 22.3).</summary>
public enum ProgramSort
{
    /// <summary>Upcoming first by soonest start, then completed by newest start.</summary>
    Soonest,

    /// <summary>Most recently created first.</summary>
    Newest
}

/// <summary>The query-string values and approved labels for <see cref="ProgramSort"/> (DESIGN 6.8).</summary>
public static class ProgramSortValues
{
    public const string Soonest = "soonest";
    public const string Newest = "newest";

    /// <summary>The default order, used when the query string is missing or unknown.</summary>
    public const ProgramSort Default = ProgramSort.Soonest;

    /// <summary>Reads the <c>sort</c> query value; anything unrecognised falls back to soonest.</summary>
    public static ProgramSort Parse(string? value) => value?.Trim().ToLowerInvariant() switch
    {
        Newest => ProgramSort.Newest,
        _ => Default
    };

    /// <summary>The canonical query-string value for a sort order.</summary>
    public static string ToValue(ProgramSort sort) => sort switch
    {
        ProgramSort.Newest => Newest,
        _ => Soonest
    };

    /// <summary>The approved label (DESIGN 6.8).</summary>
    public static string ToLabel(ProgramSort sort) => sort switch
    {
        ProgramSort.Newest => "Newest first",
        _ => "Soonest first"
    };
}

/// <summary>
/// The already-trimmed filter, sort, and paging values of the Programmes page (ARCHITECTURE Section 27:
/// <c>status</c>, <c>category</c>, <c>ngo</c>, <c>q</c>, <c>sort</c>, <c>page</c>). The category arrives
/// as a programme-category name and the NGO as its id; the service resolves both against the active
/// records, so an unknown or deactivated value simply means "all" (DESIGN 6.8).
/// </summary>
/// <param name="CategoryName">The selected programme category name, or <c>null</c>/blank for all.</param>
/// <param name="NgoId">The selected active NGO, or <c>null</c> for all NGOs.</param>
/// <param name="Search">The trimmed search term (2 to 100 characters), or <c>null</c>.</param>
/// <param name="Status">Upcoming, completed, or all programmes.</param>
/// <param name="Sort">The requested order.</param>
/// <param name="Page">The one-based page number; the service clamps it to the real range.</param>
public sealed record ProgramQuery(
    string? CategoryName = null,
    int? NgoId = null,
    string? Search = null,
    ProgramStatus Status = ProgramStatusValues.Default,
    ProgramSort Sort = ProgramSortValues.Default,
    int Page = 1);

/// <summary>
/// Everything the Programmes page needs in one call: the filter options, the resolved selection (so the
/// page can highlight a tile and show chips), the per-area counts, and the paged programmes.
/// </summary>
/// <param name="Categories">The active programme categories, in the Admin's display order.</param>
/// <param name="Ngos">The active NGOs that have at least one active programme, in name order.</param>
/// <param name="Areas">The three approved area tiles with their counts for the current status/search/NGO filters.</param>
/// <param name="SelectedCategory">The resolved category name, or <c>null</c> when all are shown.</param>
/// <param name="SelectedNgoId">The resolved NGO id, or <c>null</c> when all are shown.</param>
/// <param name="Programs">The requested page of programmes.</param>
public sealed record ProgramListing(
    IReadOnlyList<string> Categories,
    IReadOnlyList<ProgramNgoOption> Ngos,
    IReadOnlyList<ProgramAreaSummary> Areas,
    string? SelectedCategory,
    int? SelectedNgoId,
    PagedResult<ProgramListItem> Programs);
