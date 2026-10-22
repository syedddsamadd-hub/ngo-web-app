using E_project.ViewModels.Shared;

namespace E_project.ViewModels.MyAccount;

/// <summary>
/// One query in My Queries (DESIGN 7.6): the subject, the date it was raised, the status badge, and, while
/// the team has not answered it, when a reply is expected (the configured target after submission).
/// </summary>
/// <param name="Id">The query key, used for the thread link.</param>
/// <param name="Subject">The subject exactly as it was submitted (plain text).</param>
/// <param name="RaisedOnText">The date raised in Pakistan time ("22 Oct 2026").</param>
/// <param name="Status">The New, Replied, or Closed badge (DESIGN 9.4).</param>
/// <param name="ReplyExpectedByText">
/// "Reply expected by 23 Oct 2026, 3:45 PM" while the query is unanswered, otherwise <c>null</c> so no
/// line is shown (DESIGN 7.6).
/// </param>
/// <param name="ViewUrl">The owner-only conversation view.</param>
public sealed record MyQueryRowModel(
    int Id,
    string Subject,
    string RaisedOnText,
    StatusBadgeModel Status,
    string? ReplyExpectedByText,
    string ViewUrl);

/// <summary>
/// My Queries (DESIGN 7.6): the paged list of the signed-in user's own queries, newest first, and the
/// empty state. A guest query and another user's query never appear, because the list is read for the
/// owner only (RULES Section 9.2).
/// </summary>
public sealed class MyQueriesViewModel
{
    /// <summary>The shared account navigation's user summary.</summary>
    public required AccountNavViewModel Navigation { get; init; }

    /// <summary>The rows on this page, newest first.</summary>
    public required IReadOnlyList<MyQueryRowModel> Rows { get; init; }

    /// <summary>Pagination for the list (10 per page).</summary>
    public required PaginationModel Pagination { get; init; }

    /// <summary>True when the user has raised no query while signed in, which shows the empty state.</summary>
    public required bool IsEmpty { get; init; }

    /// <summary>The Help Centre form the "Raise a query" action opens.</summary>
    public required string RaiseQueryUrl { get; init; }
}

/// <summary>
/// One query's conversation view (DESIGN 7.6): the user's message with the name and date it was submitted
/// under, the status at the top, and the team's reply when one exists. It is loaded for the signed-in
/// owner only, so another user's query answers 404 (RULES Section 9.2).
/// </summary>
public sealed class MyQueryThreadViewModel
{
    /// <summary>The shared account navigation's user summary.</summary>
    public required AccountNavViewModel Navigation { get; init; }

    /// <summary>The query subject, shown as the page heading.</summary>
    public required string Subject { get; init; }

    /// <summary>The status shown at the top of the conversation (DESIGN 9.4).</summary>
    public required StatusBadgeModel Status { get; init; }

    /// <summary>The name the query was submitted under.</summary>
    public required string AuthorName { get; init; }

    /// <summary>When the query was raised in Pakistan time ("22 Oct 2026, 3:45 PM").</summary>
    public required string RaisedOnText { get; init; }

    /// <summary>The submitted message as plain text (rendered encoded, with its line breaks kept).</summary>
    public required string MessageText { get; init; }

    /// <summary>The team's reply as plain text, or <c>null</c> while the query is unanswered.</summary>
    public string? ReplyText { get; init; }

    /// <summary>When the reply was sent in Pakistan time, presented beside the "Give-AID team" label.</summary>
    public string? ReplyDateText { get; init; }

    /// <summary>The configured reply target from <c>Support:ReplyTargetHours</c>.</summary>
    public required int ReplyTargetHours { get; init; }

    /// <summary>"Back to my queries".</summary>
    public required string BackUrl { get; init; }

    /// <summary>The "Raise another query" destination, the Help Centre form (DESIGN 7.6).</summary>
    public required string RaiseQueryUrl { get; init; }

    /// <summary>True when the team's reply is present, so the second card is shown.</summary>
    public bool HasReply => !string.IsNullOrWhiteSpace(ReplyText);

    /// <summary>DESIGN 7.6's muted line while the query is unanswered.</summary>
    public string WaitingText => ReplyTargetHours == 1
        ? "We reply within 1 hour."
        : $"We reply within {ReplyTargetHours} hours.";
}
