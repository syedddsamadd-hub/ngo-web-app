using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Programs;

/// <summary>
/// The Programmes page (DESIGN 6.8): page header, the three area tiles, the status control, the filter
/// bar, the horizontal programme cards, pagination or the empty state, and the closing CTA band. Every
/// URL is built by the controller from routing, so the view guesses nothing.
/// </summary>
public sealed class ProgramListViewModel
{
    public required PageHeaderModel Header { get; init; }

    /// <summary>The three approved area tiles, in the design's order.</summary>
    public required IReadOnlyList<ProgramAreaTileModel> Areas { get; init; }

    /// <summary>Upcoming, Completed, and All, with the current choice marked.</summary>
    public required IReadOnlyList<ProgramStatusOption> StatusOptions { get; init; }

    public required FilterBarModel Filters { get; init; }

    /// <summary>The programmes on this page; empty only when <see cref="EmptyState"/> is set instead.</summary>
    public required IReadOnlyList<ProgramCardModel> Programs { get; init; }

    /// <summary>The pagination control; <c>null</c> when there is a single page.</summary>
    public PaginationModel? Pagination { get; init; }

    /// <summary>Shown instead of the card grid when nothing matches (DESIGN 6.8 and 9.5).</summary>
    public EmptyStateModel? EmptyState { get; init; }

    /// <summary>The closing CTA band that invites visitors to explore causes (DESIGN 4 and 6.8).</summary>
    public required CtaBandModel Cta { get; init; }
}

/// <summary>
/// One of the three area tiles (DESIGN 6.8): icon, name, the approved one-line description, the count
/// under the current filters, and the destination that selects this area. The selected tile is
/// highlighted and marked with <c>aria-current</c>, so the choice is not colour-only.
/// </summary>
/// <param name="Name">The programme category name.</param>
/// <param name="Tagline">The approved one-line description.</param>
/// <param name="Count">Eligible programmes in this area.</param>
/// <param name="Url">The destination that selects this area.</param>
/// <param name="IsSelected">True when this area is the current category filter.</param>
public sealed record ProgramAreaTileModel(
    string Name,
    string Tagline,
    int Count,
    string Url,
    bool IsSelected)
{
    /// <summary>"12 programmes" / "1 programme".</summary>
    public string CountLabel => Count == 1 ? "1 programme" : $"{Count} programmes";
}

/// <summary>
/// One choice of the status segmented control (DESIGN 6.8). A link, so it works without JavaScript and
/// keeps the other filters in its destination.
/// </summary>
/// <param name="Label">The approved label.</param>
/// <param name="Url">The destination that selects this status.</param>
/// <param name="IsSelected">True for the current status.</param>
public sealed record ProgramStatusOption(string Label, string Url, bool IsSelected);
