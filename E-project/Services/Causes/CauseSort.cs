namespace E_project.Services.Causes;

/// <summary>
/// The four approved sort orders of the Causes page (DESIGN 6.10; ARCHITECTURE Section 27).
/// </summary>
public enum CauseSort
{
    /// <summary>Highest share of the target raised first (the design's first option and the default).</summary>
    ClosestToGoal,

    /// <summary>Most recently created first.</summary>
    Newest,

    /// <summary>Largest raised amount first.</summary>
    MostRaised,

    /// <summary>Largest target amount first.</summary>
    TargetHighToLow
}

/// <summary>
/// The query-string values for <see cref="CauseSort"/> (ARCHITECTURE Section 27 lists
/// "closest to goal, newest, raised, target") and the approved labels shown in the sort select.
/// </summary>
public static class CauseSortValues
{
    public const string ClosestToGoal = "closest";
    public const string Newest = "newest";
    public const string MostRaised = "raised";
    public const string TargetHighToLow = "target";

    /// <summary>The default order, used when the query string is missing or unknown.</summary>
    public const CauseSort Default = CauseSort.ClosestToGoal;

    /// <summary>Reads the <c>sort</c> query value; anything unrecognised falls back to the default.</summary>
    public static CauseSort Parse(string? value) => value?.Trim().ToLowerInvariant() switch
    {
        Newest => CauseSort.Newest,
        MostRaised => CauseSort.MostRaised,
        TargetHighToLow => CauseSort.TargetHighToLow,
        _ => Default
    };

    /// <summary>The canonical query-string value for a sort order.</summary>
    public static string ToValue(CauseSort sort) => sort switch
    {
        CauseSort.Newest => Newest,
        CauseSort.MostRaised => MostRaised,
        CauseSort.TargetHighToLow => TargetHighToLow,
        _ => ClosestToGoal
    };

    /// <summary>The approved label (DESIGN 6.10).</summary>
    public static string ToLabel(CauseSort sort) => sort switch
    {
        CauseSort.Newest => "Newest",
        CauseSort.MostRaised => "Most raised",
        CauseSort.TargetHighToLow => "Target: high to low",
        _ => "Closest to goal"
    };
}
