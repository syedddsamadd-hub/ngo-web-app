using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Help;

/// <summary>
/// The Help Centre page (DESIGN 6.2): the hero with its search, the four category cards, the Common
/// Questions, the FAQ accordion by category, or the search results view that replaces the last two. Every
/// URL is built by the controller from routing, so the view guesses nothing.
/// </summary>
public sealed class HelpIndexViewModel
{
    /// <summary>The search form's GET destination.</summary>
    public required string SearchUrl { get; init; }

    /// <summary>The current search term, or <c>null</c> on the normal page.</summary>
    public string? SearchTerm { get; init; }

    /// <summary>True for any non-empty search, including a term that is too short.</summary>
    public bool IsSearch { get; init; }

    /// <summary>True when the term is shorter than the approved two characters.</summary>
    public bool SearchTooShort { get; init; }

    /// <summary>The "N results" line, empty when the page is not showing results.</summary>
    public required string ResultsCountText { get; init; }

    /// <summary>The matching FAQs (at most 20); empty when there is no match.</summary>
    public required IReadOnlyList<HelpSearchResultModel> Results { get; init; }

    /// <summary>The four approved category cards (DESIGN 6.2).</summary>
    public required IReadOnlyList<HelpCategoryCardModel> Cards { get; init; }

    /// <summary>The Common Questions set (at most three).</summary>
    public required IReadOnlyList<HelpCommonQuestionModel> CommonQuestions { get; init; }

    /// <summary>The published FAQ categories and their questions.</summary>
    public required IReadOnlyList<HelpFaqGroupModel> Groups { get; init; }

    /// <summary>Shown instead of the accordion when no FAQ is published (DESIGN 9.5).</summary>
    public EmptyStateModel? EmptyState { get; init; }

    /// <summary>The "Still Have Questions?" band with the shared Query Form (DESIGN 6.2).</summary>
    public required CtaBandModel Band { get; init; }

    /// <summary>The normal Help Centre page, used by "Clear search" and the result links.</summary>
    public required string PageUrl { get; init; }

    /// <summary>The "Raise a query below" target.</summary>
    public required string RaiseQueryUrl { get; init; }

    /// <summary>The FAQ section heading anchor, used when an approved category has no group yet.</summary>
    public required string FaqSectionUrl { get; init; }

    public bool HasCommonQuestions => CommonQuestions.Count > 0;

    public bool HasGroups => Groups.Count > 0;
}

/// <summary>
/// The current state of the Help Centre's Raise a Query form (P3-12): the prefilled or re-entered values,
/// any field errors, a form-level message, and the confirmation address after a successful post.
/// </summary>
/// <param name="Name">The current name, or <c>null</c>.</param>
/// <param name="Email">The current email, or <c>null</c>.</param>
/// <param name="Subject">The current subject, or <c>null</c>.</param>
/// <param name="Message">The current message, or <c>null</c>.</param>
/// <param name="Errors">Field errors keyed by <c>name</c>, <c>email</c>, <c>subject</c>, <c>message</c>.</param>
/// <param name="FormMessage">A form-level message, for example the reached submission limit.</param>
/// <param name="SubmittedEmail">The address the confirmation refers to; set only after a successful post.</param>
public sealed record HelpQueryFormState(
    string? Name = null,
    string? Email = null,
    string? Subject = null,
    string? Message = null,
    IReadOnlyDictionary<string, string>? Errors = null,
    string? FormMessage = null,
    string? SubmittedEmail = null);

/// <summary>One approved category card (DESIGN 6.2): the whole card is a link to its FAQ group.</summary>
/// <param name="Title">The card title, also its <c>h2</c>.</param>
/// <param name="Description">The approved short description.</param>
/// <param name="Url">The destination, built by the controller.</param>
/// <param name="IconKey">The decorative icon: <c>donors</c>, <c>ngos</c>, <c>partners</c>, or <c>query</c>.</param>
public sealed record HelpCategoryCardModel(string Title, string Description, string Url, string IconKey);

/// <summary>One Common Question: the question link and its shortened answer (DESIGN 6.2).</summary>
public sealed record HelpCommonQuestionModel(string Question, string Url, string Snippet);

/// <summary>One FAQ group of the accordion (DESIGN 6.2).</summary>
public sealed record HelpFaqGroupModel(
    string Title,
    string Anchor,
    IReadOnlyList<HelpFaqItemModel> Items);

/// <summary>One FAQ inside a group: the question summary and the plain-text answer.</summary>
public sealed record HelpFaqItemModel(int Id, string Question, string Answer)
{
    public string Anchor => $"faq-{Id}";
}

/// <summary>One search result: the question as a link back to its accordion item and a short snippet.</summary>
public sealed record HelpSearchResultModel(string Question, string Url, string Snippet);
