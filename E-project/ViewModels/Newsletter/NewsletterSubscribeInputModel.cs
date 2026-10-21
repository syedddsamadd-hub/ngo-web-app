namespace E_project.ViewModels.Newsletter;

/// <summary>
/// The footer newsletter form exactly as it posts (PRD 12.5; DESIGN 2.5). The values are validated by
/// <see cref="E_project.Services.INewsletterService"/>, never by the view.
/// </summary>
public sealed class NewsletterSubscribeInputModel
{
    /// <summary>The email field; the only value the form asks for.</summary>
    public string? Email { get; set; }

    /// <summary>The honeypot field; a real visitor leaves it empty.</summary>
    public string? Website { get; set; }

    /// <summary>
    /// The page the form was submitted from, so the band shows its message on the same page. It is only
    /// accepted when it is a local URL (ARCHITECTURE Section 30).
    /// </summary>
    public string? ReturnUrl { get; set; }
}
