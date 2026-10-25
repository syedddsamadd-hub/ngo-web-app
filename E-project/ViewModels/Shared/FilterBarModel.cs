namespace E_project.ViewModels.Shared;

/// <summary>
/// The filter bar above a result list (DESIGN 9.2): search field, selects, sort select, a Clear filters
/// link, and the active filters as removable chips. It is a normal GET form, so the results work without
/// JavaScript; below 768px the search stays visible and the other controls sit in a panel opened by the
/// Filters button.
/// </summary>
public sealed class FilterBarModel
{
    /// <param name="actionUrl">The GET destination of the form, built by the caller.</param>
    /// <param name="selects">The selects (category, city, sort, and so on).</param>
    /// <param name="searchName">The query-string name of the search field.</param>
    /// <param name="searchValue">The current search text, or <c>null</c>.</param>
    /// <param name="searchLabel">The field label; it is visible in the design's markup but may be visually hidden.</param>
    /// <param name="searchPlaceholder">The placeholder hint.</param>
    /// <param name="clearUrl">The Clear filters destination; shown only while a filter is active.</param>
    /// <param name="activeFilters">The active filters as removable chips.</param>
    /// <param name="hiddenFields">
    /// Values the page controls outside the form (for example a status segmented control) that the GET
    /// submission must keep, rendered as hidden inputs.
    /// </param>
    /// <param name="dateFields">
    /// Date controls in the Filters panel (for example a registered date range), so a list that narrows by
    /// date still uses the shared bar instead of a page-specific copy.
    /// </param>
    public FilterBarModel(
        string actionUrl,
        IReadOnlyList<FilterSelect>? selects = null,
        string searchName = "q",
        string? searchValue = null,
        string searchLabel = "Search",
        string searchPlaceholder = "Search",
        string? clearUrl = null,
        IReadOnlyList<FilterChip>? activeFilters = null,
        IReadOnlyList<FilterHiddenField>? hiddenFields = null,
        IReadOnlyList<FilterDateField>? dateFields = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(actionUrl);

        ActionUrl = actionUrl;
        Selects = selects ?? Array.Empty<FilterSelect>();
        SearchName = searchName;
        SearchValue = searchValue;
        SearchLabel = searchLabel;
        SearchPlaceholder = searchPlaceholder;
        ClearUrl = clearUrl;
        ActiveFilters = activeFilters ?? Array.Empty<FilterChip>();
        HiddenFields = hiddenFields ?? Array.Empty<FilterHiddenField>();
        DateFields = dateFields ?? Array.Empty<FilterDateField>();
    }

    /// <summary>The GET destination of the form (the partial adds no query string of its own).</summary>
    public string ActionUrl { get; }

    public IReadOnlyList<FilterSelect> Selects { get; }

    /// <summary>The optional date controls, shown in the Filters panel (DESIGN 9.2).</summary>
    public IReadOnlyList<FilterDateField> DateFields { get; }

    public string SearchName { get; }

    public string? SearchValue { get; }

    public string SearchLabel { get; }

    public string SearchPlaceholder { get; }

    /// <summary>Shown as the Clear filters link while at least one filter is active.</summary>
    public string? ClearUrl { get; }

    public IReadOnlyList<FilterChip> ActiveFilters { get; }

    /// <summary>Inputs submitted with the form even though their control sits outside it.</summary>
    public IReadOnlyList<FilterHiddenField> HiddenFields { get; }

    /// <summary>True when the panel carries controls, so the mobile Filters button and Apply are shown.</summary>
    public bool HasPanelFields => Selects.Count > 0 || DateFields.Count > 0;

    /// <summary>The count shown on the mobile Filters button.</summary>
    public int ActiveFilterCount => ActiveFilters.Count;

    /// <summary>The Clear filters link appears only when there is something to clear.</summary>
    public bool HasActiveFilters => ClearUrl is not null && ActiveFilters.Count > 0;
}

/// <summary>One select in the filter bar (DESIGN 9.2).</summary>
public sealed record FilterSelect(
    string Name,
    string Label,
    IReadOnlyList<FilterOption> Options,
    string? SelectedValue = null);

/// <summary>One option of a filter select.</summary>
public sealed record FilterOption(string Value, string Text, bool Selected = false);

/// <summary>
/// One date control in the filter bar (DESIGN 9.2). The value is the HTML date value (yyyy-MM-dd) that the
/// page read from the query string, or null while the filter is unset.
/// </summary>
public sealed record FilterDateField(string Name, string Label, string? Value = null);

/// <summary>One active filter, shown as a removable chip (DESIGN 9.2).</summary>
public sealed record FilterChip(string Text, string RemoveUrl);

/// <summary>A value the filter form must keep but does not own a visible control for (DESIGN 9.2).</summary>
public sealed record FilterHiddenField(string Name, string Value);
