using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Causes;

/// <summary>
/// The Causes page (DESIGN 6.10): page header, category tiles, filter bar, the cards, and pagination or the
/// empty state. Every URL is built by the controller from routing, so the view guesses nothing.
/// </summary>
public sealed class CauseListViewModel
{
    public required PageHeaderModel Header { get; init; }

    public required FilterBarModel Filters { get; init; }

    /// <summary>The "All causes" tile, first in the grid.</summary>
    public required CauseCategoryTileModel AllTile { get; init; }

    /// <summary>One tile per active category, in the Admin's display order.</summary>
    public required IReadOnlyList<CauseCategoryTileModel> CategoryTiles { get; init; }

    /// <summary>The causes on this page; empty only when <see cref="EmptyState"/> is set instead.</summary>
    public required IReadOnlyList<CauseCardModel> Causes { get; init; }

    /// <summary>The pagination control; <c>null</c> when there is a single page.</summary>
    public PaginationModel? Pagination { get; init; }

    /// <summary>Shown instead of the card grid when nothing matches (DESIGN 9.5).</summary>
    public EmptyStateModel? EmptyState { get; init; }
}

/// <summary>
/// One category tile (DESIGN 6.10): icon, name, and the number of active causes it holds. The selected
/// tile is highlighted and marked with <c>aria-current</c>, so the choice is not colour-only.
/// </summary>
/// <param name="Name">The category name, or "All causes" for the first tile.</param>
/// <param name="IconKey">The seeded icon key; the page currently draws one shared icon for every tile.</param>
/// <param name="Count">Active causes of active NGOs in this tile.</param>
/// <param name="Url">The destination that selects this tile.</param>
/// <param name="IsSelected">True for the tile matching the current filter (or "All causes" with none).</param>
public sealed record CauseCategoryTileModel(
    string Name,
    string IconKey,
    int Count,
    string Url,
    bool IsSelected);
