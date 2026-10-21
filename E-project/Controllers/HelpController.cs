using System.Security.Claims;
using E_project.Models;
using E_project.Options;
using E_project.Services;
using E_project.Services.Contact;
using E_project.Services.Help;
using E_project.ViewModels.Contact;
using E_project.ViewModels.Help;
using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace E_project.Controllers;

/// <summary>
/// The public Help Centre (DESIGN 6.2; ARCHITECTURE Sections 24.1 to 24.4). It shows the published FAQ
/// categories and Common Questions, and <c>/Help?q=term</c> replaces them with the server-side search
/// results. The page is a normal GET, so it works without JavaScript; a small script only opens the
/// accordion group and item a deep link points at.
/// <para>
/// The Raise a Query band posts back here (P3-12) through the shared <see cref="IContactQueryService"/>.
/// Keeping the POST on the page that hosts the form means a validation error stays on /Help instead of
/// showing the Help content at the Contact URL; the form identifier and the redirect anchor work exactly
/// as on the Contact Us page (ARCHITECTURE Section 24.6).
/// </para>
/// </summary>
public class HelpController : Controller
{
    /// <summary>ARCHITECTURE Section 24.4: a search term is 2 to 100 characters.</summary>
    private const int MinSearchLength = 2;

    private const int MaxSearchLength = 100;

    /// <summary>The approved snippet length on a Common Question or a search result.</summary>
    private const int SnippetLength = 180;

    /// <summary>The anchor of the Still Have Questions band (DESIGN 6.2 and 6.3).</summary>
    private const string QueryAnchor = "raise-query";

    private readonly IFaqService _faqService;
    private readonly IContactQueryService _queryService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SupportOptions _supportOptions;

    public HelpController(
        IFaqService faqService,
        IContactQueryService queryService,
        UserManager<ApplicationUser> userManager,
        IOptions<SupportOptions> supportOptions)
    {
        _faqService = faqService;
        _queryService = queryService;
        _userManager = userManager;
        _supportOptions = supportOptions.Value;
    }

    /// <summary>
    /// The Help Centre, or its results view when a term is supplied (DESIGN 6.2). A one-character term
    /// shows the gentle "at least two characters" message instead of results, and an unknown term shows
    /// the approved no-results copy with a link to the query form. Signed-in visitors see their name and
    /// email prefilled in the query form, and the redirect after a successful query shows its confirmation
    /// (PRD 12.3).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(string? q, CancellationToken cancellationToken = default)
    {
        var submittedForm = TempData["QuerySubmittedForm"] as string;
        var submittedEmail = TempData["QuerySubmittedEmail"] as string;

        var user = await CurrentUserAsync();

        // The confirmation belongs to this form only; the values are not prefilled while it is shown.
        var state = string.Equals(submittedForm, ContactFormKeys.Help, StringComparison.Ordinal)
            ? new HelpQueryFormState(SubmittedEmail: submittedEmail)
            : new HelpQueryFormState(user?.FullName, user?.Email);

        return View(await BuildPageAsync(q, state, cancellationToken));
    }

    /// <summary>
    /// Receives the Still Have Questions form (P3-12; ARCHITECTURE Sections 24.5 and 24.6). A successful
    /// post redirects to the band's anchor so only this form shows the confirmation; validation errors
    /// re-render the same page with the entered values and an error summary.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Index(
        ContactQueryInputModel input,
        CancellationToken cancellationToken = default)
    {
        var userId = User.Identity?.IsAuthenticated == true
            ? User.FindFirstValue(ClaimTypes.NameIdentifier)
            : null;

        var outcome = await _queryService.SubmitAsync(
            new ContactQuerySubmission(
                input.Name,
                input.Email,
                input.Phone,
                input.Subject,
                input.Message,
                input.Website,
                ContactFormKeys.Help,
                userId,
                HttpContext.Connection.RemoteIpAddress?.ToString()),
            cancellationToken);

        if (outcome.Succeeded)
        {
            TempData["QuerySubmittedForm"] = ContactFormKeys.Help;
            TempData["QuerySubmittedEmail"] = outcome.Values.Email;

            return Redirect($"{PageUrl()}#{QueryAnchor}");
        }

        var state = new HelpQueryFormState(
            outcome.Values.Name,
            outcome.Values.Email,
            outcome.Values.Subject,
            outcome.Values.Message,
            outcome.Errors,
            outcome.FormMessage);

        return View(await BuildPageAsync(null, state, cancellationToken));
    }

    /// <summary>
    /// Builds the page from the search term and the query form state. Used by both the GET and the failed
    /// POST, so an error renders exactly the same page as the first visit.
    /// </summary>
    private async Task<HelpIndexViewModel> BuildPageAsync(
        string? q,
        HelpQueryFormState state,
        CancellationToken cancellationToken)
    {
        var term = NormalizeTerm(q);
        var content = await _faqService.GetContentAsync(cancellationToken);
        var isSearch = term is not null;
        var replyTimeText = ReplyTimeText();

        var groups = content.Groups
            .Select(group => new HelpFaqGroupModel(
                group.Name,
                group.Anchor,
                group.Items
                    .Select(item => new HelpFaqItemModel(item.Id, item.Question, item.Answer))
                    .ToList()))
            .ToList();

        var commonQuestions = content.CommonQuestions
            .Select(item => new HelpCommonQuestionModel(
                item.Question,
                FaqUrl(item.Anchor),
                Snippet(item.Answer)))
            .ToList();

        var cards = BuildCards(content.Groups, replyTimeText);

        var results = new List<HelpSearchResultModel>();
        var tooShort = isSearch && term!.Length < MinSearchLength;

        if (isSearch && !tooShort)
        {
            var matches = await _faqService.SearchAsync(term!, cancellationToken);

            results = matches
                .Select(item => new HelpSearchResultModel(
                    item.Question,
                    FaqUrl(item.Anchor),
                    Snippet(item.Answer)))
                .ToList();
        }

        return new HelpIndexViewModel
        {
            SearchUrl = Url.Action(nameof(Index), "Help") ?? "/Help",
            SearchTerm = term,
            IsSearch = isSearch,
            SearchTooShort = tooShort,
            ResultsCountText = isSearch && !tooShort ? ResultCount(results.Count) : string.Empty,
            Results = results,
            Cards = cards,
            CommonQuestions = commonQuestions,
            Groups = groups,
            // No wording for a Help Centre with no FAQ is approved; the placeholder is recorded in TASKS
            // Section 4, like the earlier listing empty states.
            EmptyState = groups.Count == 0
                ? new EmptyStateModel(
                    "No answers yet",
                    "Our help articles will appear here once they are added.",
                    "query",
                    new EmptyStateAction("Raise a query", $"#{QueryAnchor}", "ga-btn--primary"))
                : null,
            Band = new CtaBandModel(
                "Still Have Questions?",
                $"Our team is here to help. Send us your query and we will reply {ReplyTimePhrase()}.",
                QueryForm: new QueryFormModel(
                    ActionUrl: PageUrl(),
                    FormId: ContactFormKeys.Help,
                    Name: state.Name,
                    Email: state.Email,
                    Subject: state.Subject,
                    Message: state.Message,
                    ReplyTargetHours: _supportOptions.ReplyTargetHours,
                    Submitted: state.SubmittedEmail is not null,
                    SubmittedEmail: state.SubmittedEmail,
                    Anchor: QueryAnchor)
                {
                    FormKey = ContactFormKeys.Help,
                    Errors = state.Errors ?? new Dictionary<string, string>(),
                    FormMessage = state.FormMessage,
                    AnotherLink = $"{PageUrl()}#{QueryAnchor}"
                },
                Id: QueryAnchor),
            PageUrl = PageUrl(),
            RaiseQueryUrl = $"#{QueryAnchor}",
            FaqSectionUrl = "#faqs"
        };
    }

    /// <summary>
    /// The four approved cards (DESIGN 6.2). The three FAQ cards jump to their category group when an
    /// active category with that approved name exists, and otherwise to the FAQ section, so a card never
    /// points at a missing anchor.
    /// </summary>
    private IReadOnlyList<HelpCategoryCardModel> BuildCards(
        IReadOnlyList<FaqGroup> groups,
        string replyTimeText)
    {
        string GroupUrl(string name) =>
            groups.FirstOrDefault(group => string.Equals(group.Name, name, StringComparison.OrdinalIgnoreCase))
                is { } group
                ? FaqUrl(group.Anchor)
                : "#faqs";

        return new[]
        {
            new HelpCategoryCardModel(
                "Donors",
                "Find answers about how to donate, your donation history and inviting friends.",
                GroupUrl("Donors"),
                "donors"),
            new HelpCategoryCardModel(
                "NGOs",
                "Learn how partner NGOs share their causes and programmes on Give-AID.",
                GroupUrl("NGOs"),
                "ngos"),
            new HelpCategoryCardModel(
                "Partners",
                "Discover how companies and organisations can support Give-AID.",
                GroupUrl("Partners"),
                "partners"),
            new HelpCategoryCardModel(
                "Raise a Query",
                $"Can't find what you need? Send us a message and we will reply {ReplyTimePhrase()}.",
                RaiseQueryUrl(),
                "query")
        };
    }

    /// <summary>
    /// The reply-time wording from the one configured value (DESIGN 6.2: the pill, the copy, and the
    /// success message must agree), with a singular hour when it is one.
    /// </summary>
    private string ReplyTimeText()
    {
        var hours = _supportOptions.ReplyTargetHours;
        return hours == 1 ? "We reply within 1 hour" : $"We reply within {hours} hours";
    }

    /// <summary>The same configured reply target as a sentence fragment ("within 24 hours").</summary>
    private string ReplyTimePhrase()
    {
        var hours = _supportOptions.ReplyTargetHours;
        return hours == 1 ? "within 1 hour" : $"within {hours} hours";
    }

    private string RaiseQueryUrl() => $"#{QueryAnchor}";

    /// <summary>The in-page URL of an FAQ item or group on this page.</summary>
    private string FaqUrl(string anchor) => $"{PageUrl()}#{anchor}";

    /// <summary>The Help Centre's own URL, built from routing.</summary>
    private string PageUrl() => Url.Action(nameof(Index), "Help") ?? "/Help";

    /// <summary>The "N results" line shown above the search results (DESIGN 6.2).</summary>
    private static string ResultCount(int count) =>
        count == 1 ? "1 result" : $"{count} results";

    /// <summary>
    /// A shortened plain-text answer for the Common Questions and search results (DESIGN 6.2). Line
    /// breaks become spaces and a cut ends on a word boundary with an ellipsis.
    /// </summary>
    private static string Snippet(string answer)
    {
        var text = string.Join(
            ' ',
            answer.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));

        if (text.Length <= SnippetLength)
        {
            return text;
        }

        var cut = text.LastIndexOf(' ', Math.Min(SnippetLength, text.Length - 1));

        if (cut < SnippetLength / 2)
        {
            cut = SnippetLength;
        }

        return string.Concat(text.AsSpan(0, cut).TrimEnd(), "…");
    }

    /// <summary>
    /// Trims the term, caps it at the approved length, and treats a blank value as no search at all
    /// (ARCHITECTURE Section 24.4). A one-character term is kept so the page can ask for more.
    /// </summary>
    private static string? NormalizeTerm(string? value)
    {
        var trimmed = value?.Trim();

        if (string.IsNullOrEmpty(trimmed))
        {
            return null;
        }

        return trimmed.Length > MaxSearchLength ? trimmed[..MaxSearchLength] : trimmed;
    }

    /// <summary>The signed-in user for the prefill, or <c>null</c> for a guest.</summary>
    private async Task<ApplicationUser?> CurrentUserAsync() =>
        User.Identity?.IsAuthenticated == true ? await _userManager.GetUserAsync(User) : null;
}
