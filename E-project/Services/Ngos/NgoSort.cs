namespace E_project.Services.Ngos;

/// <summary>
/// The three approved sort orders of the NGO listing (DESIGN 6.6; ARCHITECTURE Section 27).
/// </summary>
public enum NgoSort
{
    /// <summary>Name A to Z (the design's first option and the default).</summary>
    Name,

    /// <summary>Most recently created first.</summary>
    Newest,

    /// <summary>Largest raised amount first.</summary>
    MostRaised
}

/// <summary>
/// The query-string values for <see cref="NgoSort"/> (ARCHITECTURE Section 27 lists "name, newest,
/// raised") and the approved labels shown in the sort select (DESIGN 6.6).
/// </summary>
public static class NgoSortValues
{
    public const string Name = "name";
    public const string Newest = "newest";
    public const string MostRaised = "raised";

    /// <summary>The default order, used when the query string is missing or unknown.</summary>
    public const NgoSort Default = NgoSort.Name;

    /// <summary>Reads the <c>sort</c> query value; anything unrecognised falls back to the default.</summary>
    public static NgoSort Parse(string? value) => value?.Trim().ToLowerInvariant() switch
    {
        Newest => NgoSort.Newest,
        MostRaised => NgoSort.MostRaised,
        _ => Default
    };

    /// <summary>The canonical query-string value for a sort order.</summary>
    public static string ToValue(NgoSort sort) => sort switch
    {
        NgoSort.Newest => Newest,
        NgoSort.MostRaised => MostRaised,
        _ => Name
    };

    /// <summary>The approved label (DESIGN 6.6).</summary>
    public static string ToLabel(NgoSort sort) => sort switch
    {
        NgoSort.Newest => "Newest",
        NgoSort.MostRaised => "Most raised",
        _ => "Name A to Z"
    };
}
