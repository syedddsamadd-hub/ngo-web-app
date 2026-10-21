using System.Security.Claims;
using E_project.Models;
using E_project.Options;
using E_project.Services;
using E_project.Services.Contact;
using E_project.ViewModels.Contact;
using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace E_project.Controllers;

/// <summary>
/// The Contact Us page (DESIGN 6.3; ARCHITECTURE Sections 24.5 and 24.6). The page shows the message form,
/// the Admin-editable Get In Touch details, and the closing Raise a Query band. Both forms post here and
/// share <see cref="IContactQueryService"/>; a successful post redirects to the anchor of the form that
/// was used, so only that form shows the confirmation.
/// </summary>
public class ContactController : Controller
{
    private readonly IContactQueryService _queryService;
    private readonly ISiteContactService _siteContactService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SupportOptions _supportOptions;

    public ContactController(
        IContactQueryService queryService,
        ISiteContactService siteContactService,
        UserManager<ApplicationUser> userManager,
        IOptions<SupportOptions> supportOptions)
    {
        _queryService = queryService;
        _siteContactService = siteContactService;
        _userManager = userManager;
        _supportOptions = supportOptions.Value;
    }

    /// <summary>
    /// The Contact Us page. Signed-in visitors see their name and email prefilled in both forms
    /// (PRD 12.3); after a successful post the redirect returns here with the confirmation state for the
    /// form that was used only (DESIGN 6.3).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
        var submittedForm = TempData["QuerySubmittedForm"] as string;
        var submittedEmail = TempData["QuerySubmittedEmail"] as string;

        var user = await CurrentUserAsync();
        var contact = await _siteContactService.GetAsync(cancellationToken);

        var defaultState = new ContactFormState(user?.FullName, user?.Email);

        return View(BuildPage(
            submittedForm == ContactFormKeys.Contact ? defaultState with { SubmittedEmail = submittedEmail } : defaultState,
            submittedForm == ContactFormKeys.Cta ? defaultState with { SubmittedEmail = submittedEmail } : defaultState,
            contact));
    }

    /// <summary>
    /// Receives the message form and the closing band (ARCHITECTURE Section 24.6). The hidden form
    /// identifier selects the anchor of the redirect; it is never a URL. On validation errors the page is
    /// re-rendered with the entered values and an error summary on the form that failed.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Index(
        ContactQueryInputModel input,
        CancellationToken cancellationToken = default)
    {
        var formKey = ContactFormKeys.Normalize(input.Form);
        var outcome = await _queryService.SubmitAsync(ToSubmission(input, formKey), cancellationToken);

        if (outcome.Succeeded)
        {
            TempData["QuerySubmittedForm"] = formKey;
            TempData["QuerySubmittedEmail"] = outcome.Values.Email;

            return Redirect(UrlForForm(formKey));
        }

        // A form key that does not belong to this page can only arrive from a tampered post; it goes back
        // to the page that owns it rather than showing a mismatched form.
        if (string.Equals(formKey, ContactFormKeys.Help, StringComparison.Ordinal))
        {
            return RedirectToAction(nameof(HelpController.Index), "Help");
        }

        var user = await CurrentUserAsync();
        var contact = await _siteContactService.GetAsync(cancellationToken);
        var defaultState = new ContactFormState(user?.FullName, user?.Email);
        var failedState = new ContactFormState(
            outcome.Values.Name,
            outcome.Values.Email,
            outcome.Values.Phone,
            outcome.Values.Subject,
            outcome.Values.Message,
            outcome.Errors,
            outcome.FormMessage);

        return View(BuildPage(
            string.Equals(formKey, ContactFormKeys.Contact, StringComparison.Ordinal) ? failedState : defaultState,
            string.Equals(formKey, ContactFormKeys.Cta, StringComparison.Ordinal) ? failedState : defaultState,
            contact));
    }

    /// <summary>
    /// Builds one page from the two form states. The reply target comes from the single configured value
    /// so the pill, the subtitle, the band, and both confirmations agree (DESIGN 6.3).
    /// </summary>
    private ContactPageViewModel BuildPage(
        ContactFormState messageState,
        ContactFormState ctaState,
        SiteContact? contact)
    {
        // One read feeds the page and the layout: the navbar and footer reuse this record through
        // ViewData instead of querying it again, so all three places always show the same details
        // (TASKS P3-14; DESIGN 2.4, 2.5, 6.3).
        ViewData["SiteContact"] = contact;

        var pageUrl = Url.Action(nameof(Index), "Contact") ?? "/Contact";
        var hours = _supportOptions.ReplyTargetHours;
        var replyPhrase = hours == 1 ? "within 1 hour" : $"within {hours} hours";

        return new ContactPageViewModel
        {
            MessageForm = new ContactMessageFormModel
            {
                ActionUrl = pageUrl,
                FormId = ContactFormKeys.Contact,
                FormKey = ContactFormKeys.Contact,
                Name = messageState.Name,
                Email = messageState.Email,
                Phone = messageState.Phone,
                Subject = messageState.Subject,
                Message = messageState.Message,
                SubjectOptions = ContactSubjectOptions.All,
                ReplyTargetHours = hours,
                Submitted = messageState.SubmittedEmail is not null,
                SubmittedEmail = messageState.SubmittedEmail,
                Errors = messageState.Errors ?? new Dictionary<string, string>(),
                FormMessage = messageState.FormMessage,
                AnotherUrl = $"{pageUrl}#contact"
            },
            Contact = contact,
            Band = new CtaBandModel(
                "Still Have Questions?",
                $"Raise a query and our team will reply {replyPhrase}.",
                QueryForm: new QueryFormModel(
                    ActionUrl: pageUrl,
                    FormId: "cta",
                    Name: ctaState.Name,
                    Email: ctaState.Email,
                    Subject: ctaState.Subject,
                    Message: ctaState.Message,
                    ReplyTargetHours: hours,
                    Submitted: ctaState.SubmittedEmail is not null,
                    SubmittedEmail: ctaState.SubmittedEmail,
                    Anchor: "raise-query")
                {
                    FormKey = ContactFormKeys.Cta,
                    Errors = ctaState.Errors ?? new Dictionary<string, string>(),
                    FormMessage = ctaState.FormMessage,
                    AnotherLink = $"{pageUrl}#raise-query"
                },
                Id: "raise-query")
        };
    }

    /// <summary>
    /// The post/redirect/get destination of the form that was used (ARCHITECTURE Section 24.6): the Help
    /// Centre for <c>help</c>, the message form's anchor for <c>contact</c>, and the band's anchor for
    /// <c>cta</c>. Built from routing, never from the posted value.
    /// </summary>
    private string UrlForForm(string formKey) => formKey switch
    {
        ContactFormKeys.Help => $"{Url.Action(nameof(HelpController.Index), "Help") ?? "/Help"}#raise-query",
        ContactFormKeys.Cta => $"{Url.Action(nameof(Index), "Contact") ?? "/Contact"}#raise-query",
        _ => $"{Url.Action(nameof(Index), "Contact") ?? "/Contact"}#contact"
    };

    private ContactQuerySubmission ToSubmission(ContactQueryInputModel input, string formKey)
    {
        var userId = User.Identity?.IsAuthenticated == true
            ? User.FindFirstValue(ClaimTypes.NameIdentifier)
            : null;

        return new ContactQuerySubmission(
            input.Name,
            input.Email,
            input.Phone,
            input.Subject,
            input.Message,
            input.Website,
            formKey,
            userId,
            HttpContext.Connection.RemoteIpAddress?.ToString());
    }

    /// <summary>The signed-in user for the prefill, or <c>null</c> for a guest.</summary>
    private async Task<ApplicationUser?> CurrentUserAsync() =>
        User.Identity?.IsAuthenticated == true ? await _userManager.GetUserAsync(User) : null;
}
