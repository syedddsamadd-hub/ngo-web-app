namespace E_project.ViewModels.Shared;

/// <summary>
/// Inner page header (DESIGN 9.1): breadcrumb, heading, an optional subtitle, and an optional
/// right-aligned action. Pages that have their own hero (Help Centre, Contact Us, Gallery) do not use it.
/// </summary>
/// <param name="Title">The page heading, rendered as <c>h1</c>.</param>
/// <param name="Subtitle">An optional one-line description (about 640px wide in the design).</param>
/// <param name="Breadcrumbs">An optional trail; the last item is the current page (DESIGN 9.9).</param>
/// <param name="Action">An optional right-aligned action.</param>
/// <param name="Meta">An optional small muted line under the subtitle, such as the total count ("24 NGOs").</param>
public sealed record PageHeaderModel(
    string Title,
    string? Subtitle = null,
    IReadOnlyList<BreadcrumbItem>? Breadcrumbs = null,
    PageHeaderAction? Action = null,
    string? Meta = null);

/// <summary>The optional right-aligned action in a page header (DESIGN 9.1).</summary>
/// <param name="Label">The button label.</param>
/// <param name="Url">The destination, built by the caller so no route is guessed here.</param>
/// <param name="CssClass">Extra button classes, for example <c>ga-btn--primary</c> or <c>ga-btn--outline</c>.</param>
public sealed record PageHeaderAction(string Label, string Url, string? CssClass = null);
