namespace E_project.ViewModels.Shared;

/// <summary>
/// The reusable CTA Band (DESIGN 4, "CTA Band component (shared rules)"): a full-width dark band with
/// centered content, used at the end of the Home page, on the About Us page, and around the Query Form
/// on the Help Centre and Contact Us pages. One variant shows optional buttons; the other embeds the
/// Query Form. All text is approved copy supplied by the caller.
/// </summary>
/// <param name="Heading">The band heading (<c>h2</c>).</param>
/// <param name="Text">One or two lines under the heading, or <c>null</c>.</param>
/// <param name="ImageUrl">
/// An optional owner-supplied background photo, dimmed by the overlay so the text stays readable
/// (DESIGN 4); when <c>null</c> the band uses the solid dark surface.
/// </param>
/// <param name="Actions">The buttons shown in the action row (for example Donate Now and Explore causes).</param>
/// <param name="QueryForm">
/// The Query Form card shown inside the band instead of buttons (Help Centre and Contact Us).
/// </param>
/// <param name="Id">An optional anchor id (for example <c>raise-query</c>).</param>
public sealed record CtaBandModel(
    string Heading,
    string? Text = null,
    string? ImageUrl = null,
    IReadOnlyList<CtaBandAction>? Actions = null,
    QueryFormModel? QueryForm = null,
    string? Id = null)
{
    public IReadOnlyList<CtaBandAction> Buttons => Actions ?? Array.Empty<CtaBandAction>();

    public bool HasImage => !string.IsNullOrWhiteSpace(ImageUrl);
}

/// <summary>The approved button styles of a CTA band (DESIGN 1.5 / DESIGN 4).</summary>
public enum CtaBandActionStyle
{
    /// <summary>Primary green fill; the default non-donation action.</summary>
    Primary,

    /// <summary>Orange fill reserved for Donate actions.</summary>
    Donate,

    /// <summary>White fill for dark surfaces (Explore causes).</summary>
    Light,

    /// <summary>Transparent green-outline action.</summary>
    Outline
}

/// <summary>
/// One button of a CTA band. The URL is built by the caller, so the component never guesses a route.
/// </summary>
/// <param name="Label">The visible button label.</param>
/// <param name="Url">The destination, built by the caller.</param>
/// <param name="Style">The approved button style.</param>
/// <param name="IconKey">
/// An optional decorative icon before the label: <c>heart</c>, <c>chevron</c>, or <c>send</c>; anything
/// else shows no icon.
/// </param>
public sealed record CtaBandAction(
    string Label,
    string Url,
    CtaBandActionStyle Style = CtaBandActionStyle.Primary,
    string? IconKey = null);
