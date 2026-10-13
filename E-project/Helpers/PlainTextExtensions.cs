using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

// The wrapper methods below are named PlainText, which would otherwise hide the PlainText class inside
// this file; an alias keeps the calls readable.
using PlainTextEncoder = E_project.Helpers.PlainText;

namespace E_project.Helpers;

/// <summary>
/// Razor access to <see cref="PlainText"/>, so views render Admin and user text without ever calling
/// <c>Html.Raw</c> (ARCHITECTURE Section 30). Available in views through
/// <c>@using E_project.Helpers</c> in <c>_ViewImports.cshtml</c>.
/// </summary>
public static class PlainTextExtensions
{
    /// <summary>
    /// Renders plain text in a container styled with <c>white-space: pre-line</c>:
    /// <c>@Html.PlainText(item.Body)</c>.
    /// </summary>
    public static IHtmlContent PlainText(this IHtmlHelper htmlHelper, string? value) =>
        new HtmlString(PlainTextEncoder.Encode(value));

    /// <summary>
    /// Renders plain text with its line breaks as <c>&lt;br /&gt;</c>:
    /// <c>@Html.PlainTextWithBreaks(item.Answer)</c>.
    /// </summary>
    public static IHtmlContent PlainTextWithBreaks(this IHtmlHelper htmlHelper, string? value) =>
        new HtmlString(PlainTextEncoder.EncodeWithLineBreaks(value));
}
