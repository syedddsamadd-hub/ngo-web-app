namespace E_project.ViewModels.Shared;

/// <summary>
/// The empty state shown instead of a blank area (DESIGN 9.5): an icon tile, a short heading, one
/// explanatory line, and at most one action.
/// </summary>
/// <param name="Heading">The short heading.</param>
/// <param name="Text">One explanatory line.</param>
/// <param name="IconKey">
/// The icon to show in the tile. Supported keys: <c>search</c>, <c>cause</c>, <c>programme</c>, <c>ngo</c>,
/// <c>query</c>, <c>users</c>; anything else (or <c>null</c>) shows the neutral list icon.
/// </param>
/// <param name="Action">An optional primary or outline action.</param>
public sealed record EmptyStateModel(
    string Heading,
    string? Text = null,
    string? IconKey = null,
    EmptyStateAction? Action = null);

/// <summary>The optional action of an empty state (DESIGN 9.5), for example "Clear filters".</summary>
public sealed record EmptyStateAction(string Label, string Url, string? CssClass = null);
