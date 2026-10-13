namespace E_project.Services.Email;

/// <summary>
/// Layout and typography values for the email shell. Every value below is an approved design token
/// value from DESIGN Sections 1.3 and 1.4, so the email markup invents nothing.
/// <para>
/// The brand palette is intentionally absent: DESIGN Section 1.1 allows colors only in
/// <c>wwwroot/css/tokens.css</c>, which P1-01 creates. Per the owner's decision the email palette is
/// mirrored from that file afterwards (TASKS P0-07, Section 4). Until then the shell carries no
/// color values, and email clients fall back to their own text and link colors.
/// </para>
/// </summary>
public static class EmailTheme
{
    /// <summary>
    /// Single-column email content width. Email clients have no equivalent of <c>--container-max</c>
    /// (1140px), which is far too wide for email, so the email uses the conventional 600px column.
    /// </summary>
    public const int ContentWidthPx = 600;

    /// <summary><c>--space-5</c> (24px): space around the email card.</summary>
    public const int OuterSpacePx = 24;

    /// <summary><c>--space-6</c> (32px): padding inside the email card.</summary>
    public const int CardPaddingPx = 32;

    /// <summary><c>--space-4</c> (16px): space between body blocks.</summary>
    public const int BlockSpacePx = 16;

    /// <summary><c>--space-5</c> (24px): space above the small-print note.</summary>
    public const int NoteSpacePx = 24;

    /// <summary><c>--radius-md</c> (12px).</summary>
    public const int CardRadiusPx = 12;

    /// <summary><c>--radius-sm</c> (8px).</summary>
    public const int ActionRadiusPx = 8;

    /// <summary><c>--fs-lg</c> (20px): the brand mark at the top of the shell.</summary>
    public const int BrandFontSizePx = 20;

    /// <summary><c>--fs-xl</c> (24px): the email heading (the single <c>h1</c> of the message).</summary>
    public const int HeadingFontSizePx = 24;

    /// <summary><c>--fs-base</c> (16px): body text.</summary>
    public const int BodyFontSizePx = 16;

    /// <summary><c>--fs-sm</c> (14px): the small-print note.</summary>
    public const int NoteFontSizePx = 14;

    /// <summary><c>--fw-semibold</c> (600).</summary>
    public const int SemiboldWeight = 600;

    /// <summary><c>--lh-tight</c>: headings.</summary>
    public const string TightLineHeight = "1.2";

    /// <summary><c>--lh-body</c>: paragraphs.</summary>
    public const string BodyLineHeight = "1.6";

    /// <summary>
    /// <c>--font-heading</c> with its documented system fallbacks. The family names use single quotes
    /// so the value can be placed inside a double-quoted HTML <c>style</c> attribute, where a nested
    /// double quote would end the attribute early.
    /// </summary>
    public const string HeadingFontStack = "'Poppins', system-ui, -apple-system, 'Segoe UI', sans-serif";

    /// <summary>
    /// <c>--font-body</c> with its documented system fallbacks, quoted like
    /// <see cref="HeadingFontStack"/> for the same reason.
    /// </summary>
    public const string BodyFontStack = "'Inter', system-ui, -apple-system, 'Segoe UI', sans-serif";
}
