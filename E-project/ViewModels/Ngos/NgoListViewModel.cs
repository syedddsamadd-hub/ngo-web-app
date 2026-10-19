using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Ngos;

/// <summary>
/// The NGO listing page (DESIGN 6.6): page header, filter bar, results line, NGO Cards, pagination or the
/// empty state, and the "List your NGO" band. Every URL is built by the controller from routing, so the
/// view guesses nothing.
/// </summary>
public sealed class NgoListViewModel
{
    public required PageHeaderModel Header { get; init; }

    public required FilterBarModel Filters { get; init; }

    /// <summary>The muted "Showing 12 of 24 NGOs" line above the grid.</summary>
    public required string ResultsLine { get; init; }

    /// <summary>The NGOs on this page; empty only when <see cref="EmptyState"/> is set instead.</summary>
    public required IReadOnlyList<NgoCardModel> Ngos { get; init; }

    /// <summary>The pagination control; <c>null</c> when there is a single page.</summary>
    public PaginationModel? Pagination { get; init; }

    /// <summary>Shown instead of the card grid when nothing matches (DESIGN 9.5).</summary>
    public EmptyStateModel? EmptyState { get; init; }

    /// <summary>The "Raise a query" destination of the List your NGO band (DESIGN 6.6).</summary>
    public required string RaiseQueryUrl { get; init; }
}
