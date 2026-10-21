namespace E_project.ViewModels.Shared;

/// <summary>
/// The state of the footer newsletter band after the post/redirect/get round trip (DESIGN 2.5). The
/// controller stores it in <c>TempData</c>, and <c>_Footer</c> renders the success message instead of the
/// form, or the approved inline error under the field with the entered address kept.
/// </summary>
public sealed class NewsletterBandModel
{
    /// <summary>True when the address is subscribed, so the band shows the success message.</summary>
    public bool Submitted { get; init; }

    /// <summary>The address to show again after a rejected attempt, or <c>null</c>.</summary>
    public string? Email { get; init; }

    /// <summary>The approved inline message ("Enter a valid email address." or the limit), or <c>null</c>.</summary>
    public string? Error { get; init; }

    public bool HasError => !string.IsNullOrWhiteSpace(Error);
}
