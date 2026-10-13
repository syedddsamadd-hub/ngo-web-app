using System.Text;
using System.Text.Encodings.Web;
using E_project.Helpers;

namespace E_project.Services.Email;

/// <summary>
/// Builds the branded HTML and plain-text bodies for one <see cref="EmailMessage"/>.
/// Everything the caller supplies is plain text and is HTML-encoded here; no raw HTML is ever accepted
/// (ARCHITECTURE Section 30). Styling is inline only, because most email clients strip
/// <c>&lt;style&gt;</c> blocks, and no external stylesheet, font, or image is referenced.
/// </summary>
public static class EmailTemplates
{
    private const string NewLine = "\r\n";

    private static readonly HtmlEncoder Encoder = HtmlEncoder.Default;

    /// <summary>Builds the branded HTML body.</summary>
    /// <param name="message">The approved message parts.</param>
    /// <param name="senderName">Configured sender name used for the brand mark.</param>
    public static string BuildHtml(EmailMessage message, string senderName)
    {
        ArgumentNullException.ThrowIfNull(message);

        var html = new StringBuilder();
        html.Append("<!DOCTYPE html>").Append(NewLine);
        html.Append("<html lang=\"en\">").Append(NewLine);
        html.Append("<head>").Append(NewLine);
        html.Append("<meta charset=\"utf-8\" />").Append(NewLine);
        html.Append("<meta name=\"viewport\" content=\"width=device-width, initial-scale=1\" />").Append(NewLine);
        html.Append("<title>").Append(EncodeLine(message.Subject)).Append("</title>").Append(NewLine);
        html.Append("</head>").Append(NewLine);
        html.Append("<body style=\"margin:0;padding:").Append(EmailTheme.OuterSpacePx)
            .Append("px;font-family:").Append(EmailTheme.BodyFontStack)
            .Append(";font-size:").Append(EmailTheme.BodyFontSizePx)
            .Append("px;line-height:").Append(EmailTheme.BodyLineHeight)
            .Append(";\">").Append(NewLine);

        // Table-based single-column shell: the layout that email clients render reliably.
        html.Append("<table role=\"presentation\" cellpadding=\"0\" cellspacing=\"0\" border=\"0\" width=\"100%\" ")
            .Append("style=\"max-width:").Append(EmailTheme.ContentWidthPx)
            .Append("px;margin:0 auto;\">").Append(NewLine);
        html.Append("<tr><td style=\"padding:").Append(EmailTheme.CardPaddingPx)
            .Append("px;border:1px solid;border-radius:").Append(EmailTheme.CardRadiusPx)
            .Append("px;\">").Append(NewLine);

        // Brand mark: the configured sender name, not new copy.
        html.Append("<p style=\"margin:0 0 ").Append(EmailTheme.BlockSpacePx)
            .Append("px;font-family:").Append(EmailTheme.HeadingFontStack)
            .Append(";font-size:").Append(EmailTheme.BrandFontSizePx)
            .Append("px;font-weight:").Append(EmailTheme.SemiboldWeight)
            .Append(";line-height:").Append(EmailTheme.TightLineHeight)
            .Append(";\">").Append(EncodeLine(senderName)).Append("</p>").Append(NewLine);

        html.Append("<h1 style=\"margin:0 0 ").Append(EmailTheme.CardPaddingPx)
            .Append("px;font-family:").Append(EmailTheme.HeadingFontStack)
            .Append(";font-size:").Append(EmailTheme.HeadingFontSizePx)
            .Append("px;font-weight:").Append(EmailTheme.SemiboldWeight)
            .Append(";line-height:").Append(EmailTheme.TightLineHeight)
            .Append(";\">").Append(EncodeLine(message.Heading)).Append("</h1>").Append(NewLine);

        foreach (var paragraph in Normalize(message.Paragraphs))
        {
            html.Append("<p style=\"margin:0 0 ").Append(EmailTheme.BlockSpacePx)
                .Append("px;\">").Append(EncodeBlock(paragraph)).Append("</p>").Append(NewLine);
        }

        if (message.Action is { } action)
        {
            html.Append("<p style=\"margin:0 0 ").Append(EmailTheme.BlockSpacePx)
                .Append("px;\"><a href=\"").Append(Encoder.Encode(action.Url))
                .Append("\" style=\"display:inline-block;padding:").Append(EmailTheme.BlockSpacePx)
                .Append("px ").Append(EmailTheme.OuterSpacePx)
                .Append("px;border:1px solid;border-radius:").Append(EmailTheme.ActionRadiusPx)
                .Append("px;font-weight:").Append(EmailTheme.SemiboldWeight)
                .Append(";\">").Append(EncodeLine(action.Label))
                .Append("</a></p>").Append(NewLine);
        }

        if (!string.IsNullOrWhiteSpace(message.Note))
        {
            html.Append("<p style=\"margin:").Append(EmailTheme.NoteSpacePx)
                .Append("px 0 0;font-size:").Append(EmailTheme.NoteFontSizePx)
                .Append("px;line-height:").Append(EmailTheme.BodyLineHeight)
                .Append(";\">").Append(EncodeBlock(message.Note)).Append("</p>").Append(NewLine);
        }

        html.Append("</td></tr>").Append(NewLine);
        html.Append("</table>").Append(NewLine);
        html.Append("</body>").Append(NewLine);
        html.Append("</html>").Append(NewLine);

        return html.ToString();
    }

    /// <summary>Builds the plain-text alternative of the same message.</summary>
    public static string BuildText(EmailMessage message, string senderName)
    {
        ArgumentNullException.ThrowIfNull(message);

        var blocks = new List<string>
        {
            NormalizeBlock(senderName),
            NormalizeBlock(message.Heading),
        };

        blocks.AddRange(Normalize(message.Paragraphs).Select(NormalizeBlock));

        if (message.Action is { } action)
        {
            // The raw link is always visible in the text version so it works with a plain-text client.
            blocks.Add($"{NormalizeLine(action.Label)}:{NewLine}{action.Url.Trim()}");
        }

        if (!string.IsNullOrWhiteSpace(message.Note))
        {
            blocks.Add(NormalizeBlock(message.Note));
        }

        return string.Join(NewLine + NewLine, blocks) + NewLine;
    }

    private static IEnumerable<string> Normalize(IEnumerable<string>? values) =>
        (values ?? Array.Empty<string>())
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Select(value => value.TrimEnd());

    private static string NormalizeBlock(string value) =>
        value.Replace("\r\n", "\n").Replace('\r', '\n').Trim();

    private static string NormalizeLine(string value) =>
        NormalizeBlock(value).Replace('\n', ' ');

    /// <summary>Encodes one line of caller text for an HTML attribute or a single-line element.</summary>
    private static string EncodeLine(string value) => Encoder.Encode(NormalizeLine(value));

    /// <summary>
    /// Encodes a block of caller text and keeps its line breaks as HTML line breaks, through the shared
    /// plain-text helper (plain text only, never raw HTML; ARCHITECTURE Section 30).
    /// </summary>
    private static string EncodeBlock(string value) => PlainText.EncodeWithLineBreaks(value);
}
