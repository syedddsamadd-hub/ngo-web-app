namespace E_project.ViewModels.Shared;

/// <summary>
/// One step in a breadcrumb trail (DESIGN 9.9). A <c>null</c> <see cref="Url"/> marks the current page,
/// which the partial renders as plain text with <c>aria-current="page"</c>.
/// </summary>
/// <param name="Text">The visible label.</param>
/// <param name="Url">The destination, or <c>null</c> for the current page.</param>
public sealed record BreadcrumbItem(string Text, string? Url = null);
