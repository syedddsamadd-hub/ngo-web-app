using E_project.Helpers;
using E_project.Services;
using E_project.Services.Newsletter;
using E_project.ViewModels.Newsletter;
using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Controllers;

/// <summary>
/// The newsletter endpoints (PRD 12.5; DESIGN 2.5 and 6.15; ARCHITECTURE Section 24.6). The footer form on
/// every public page posts here, and the unsubscribe link inside the welcome email opens the confirmation
/// page. The controller passes the posted values to <see cref="INewsletterService"/> and renders the two
/// approved states; it holds no rules of its own.
/// </summary>
public class NewsletterController : Controller
{
    /// <summary>The band the message belongs to, so the redirect lands on it.</summary>
    private const string BandFragment = "#ga-footer-newsletter-heading";

    private readonly INewsletterService _newsletterService;

    public NewsletterController(INewsletterService newsletterService)
    {
        _newsletterService = newsletterService;
    }

    /// <summary>
    /// Receives the footer signup (POST with anti-forgery and the honeypot field). The result is carried
    /// back through <c>TempData</c> and the visitor returns to the page they used, so the band shows either
    /// the approved success message or the approved inline error under the field.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Subscribe(
        NewsletterSubscribeInputModel input,
        CancellationToken cancellationToken = default)
    {
        var outcome = await _newsletterService.SubscribeAsync(
            new NewsletterSubmission(
                input.Email,
                input.Website,
                HttpContext.Connection.RemoteIpAddress?.ToString()),
            cancellationToken);

        // TempData in this app keeps its default string-only serializer, so the band state is carried as
        // plain values and rebuilt by _Footer; no object graph is stored (and nothing is logged).
        if (outcome.Succeeded)
        {
            TempData["NewsletterSubmitted"] = "1";
        }

        TempData["NewsletterEmail"] = outcome.Email;

        if (!string.IsNullOrWhiteSpace(outcome.ErrorMessage))
        {
            TempData["NewsletterError"] = outcome.ErrorMessage;
        }

        // Only a local page is accepted, so the form can never send a visitor off-site (RULES 9; ARCH 30).
        var returnUrl = Url.LocalOrFallback(input.ReturnUrl);

        return Redirect($"{returnUrl}{BandFragment}");
    }

    /// <summary>
    /// The unsubscribe link target (DESIGN 6.15; ARCHITECTURE Section 24.6). A valid token deactivates the
    /// address and shows the confirmed card; a bad or unknown token shows "This link is not valid".
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Unsubscribe(
        string? token,
        CancellationToken cancellationToken = default)
    {
        var valid = await _newsletterService.UnsubscribeAsync(token, cancellationToken);

        return View(new UnsubscribeModel(valid));
    }
}
