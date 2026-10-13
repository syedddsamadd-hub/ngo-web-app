using System.Text.Encodings.Web;

namespace E_project.Helpers;

/// <summary>
/// The one place Admin-entered and user-entered text is turned into markup. All such text is plain text,
/// never HTML, and is always HTML-encoded; raw HTML is never emitted (ARCHITECTURE Section 30; RULES 16).
/// <para>
/// Two forms are needed because the line-break rule has one mechanism per context:
/// <see cref="Encode"/> keeps line breaks as real newlines for containers styled with
/// <c>white-space: pre-line</c> (the site's documented approach), and
/// <see cref="EncodeWithLineBreaks"/> converts them to <c>&lt;br /&gt;</c> where no stylesheet applies
/// (email bodies, headings, table cells).
/// </para>
/// </summary>
public static class PlainText
{
    private const string LineBreak = "<br />";
    private const string Newline = "\n";

    /// <summary>
    /// Encodes plain text for a container styled with <c>white-space: pre-line</c>. Windows line endings
    /// are normalised, the outer whitespace is trimmed, and line breaks stay as real newlines.
    /// <para>
    /// Every line is encoded on its own, because the encoder escapes a newline into a numeric reference
    /// (<c>&amp;#xA;</c>) that no longer reads as a line break in the markup.
    /// </para>
    /// </summary>
    public static string Encode(string? value) =>
        string.Join(Newline, EncodeLines(value));

    /// <summary>
    /// Encodes plain text and renders its line breaks as <c>&lt;br /&gt;</c>, for places where CSS is not
    /// available or not applied (email bodies, single-line elements, table cells).
    /// </summary>
    public static string EncodeWithLineBreaks(string? value) =>
        string.Join(LineBreak, EncodeLines(value));

    /// <summary>Encodes each normalised line of the text separately.</summary>
    private static IEnumerable<string> EncodeLines(string? value) =>
        Normalize(value).Split('\n').Select(HtmlEncoder.Default.Encode);

    /// <summary>
    /// Normalises text before encoding: a null value becomes empty, Windows and old Mac line endings
    /// become newlines, and outer whitespace is removed.
    /// </summary>
    private static string Normalize(string? value) =>
        (value ?? string.Empty).Replace("\r\n", "\n").Replace('\r', '\n').Trim();
}
