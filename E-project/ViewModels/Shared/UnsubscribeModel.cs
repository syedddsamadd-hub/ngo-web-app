namespace E_project.ViewModels.Shared;

/// <summary>
/// The newsletter unsubscribe result page (DESIGN 6.15): the confirmed "You have been unsubscribed"
/// card, or the "This link is not valid" card for a bad or expired link. The token check and the
/// deactivation belong to P3-13 (the NewsletterController); this is the page shell only.
/// </summary>
/// <param name="Valid">True when the link was valid and the address has been unsubscribed.</param>
public sealed record UnsubscribeModel(bool Valid)
{
    /// <summary>The text after the page title in the document head.</summary>
    public string DocumentTitle => Valid ? "Unsubscribed" : "Invalid link";
}
