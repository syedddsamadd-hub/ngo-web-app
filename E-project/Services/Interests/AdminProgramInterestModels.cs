using E_project.Helpers;

namespace E_project.Services.Interests;

/// <summary>
/// One Admin programme-interests read (DESIGN 8.14): the optional programme filter and the requested
/// page. The list is read-only and there is no approval workflow.
/// </summary>
/// <param name="ProgramId">The selected programme, or <c>null</c> for every programme.</param>
/// <param name="Page">The requested page, one-based.</param>
public sealed record AdminInterestQuery(int? ProgramId, int Page);

/// <summary>
/// One row of the read-only programme-interests list (DESIGN 8.14): the programme, the user's name and
/// email, the phone, and when the interest was submitted. The record carries no approval field.
/// </summary>
/// <param name="Id">The interest key; it is not shown on the page.</param>
/// <param name="ProgramName">The programme the interest is for.</param>
/// <param name="NgoName">The NGO that owns the programme.</param>
/// <param name="UserName">The user's full name.</param>
/// <param name="UserEmail">The user's email address, or an empty string when the account has none.</param>
/// <param name="PhoneNumber">The phone number, or <c>null</c> while the profile is incomplete.</param>
/// <param name="CreatedAtUtc">When the interest was submitted, in UTC; the page shows Pakistan time.</param>
public sealed record AdminInterestRow(
    int Id,
    string ProgramName,
    string NgoName,
    string UserName,
    string UserEmail,
    string? PhoneNumber,
    DateTimeOffset CreatedAtUtc);

/// <summary>
/// The programme summary header above the table (DESIGN 8.14): the selected programme and how many
/// users are interested in it, or every programme when no filter is chosen.
/// </summary>
/// <param name="ProgramId">The selected programme, or <c>null</c> when every programme is shown.</param>
/// <param name="ProgramLabel">The programme name, or "All programmes".</param>
/// <param name="NgoName">The NGO of the selected programme, or <c>null</c> without a filter.</param>
/// <param name="StartDate">The selected programme's start date, or <c>null</c> without a filter.</param>
/// <param name="EndDate">The selected programme's end date, or <c>null</c> without a filter.</param>
/// <param name="InterestedCount">How many active interests the summary covers.</param>
public sealed record AdminInterestSummary(
    int? ProgramId,
    string ProgramLabel,
    string? NgoName,
    DateOnly? StartDate,
    DateOnly? EndDate,
    int InterestedCount);

/// <summary>One option of the programme filter select (DESIGN 8.14).</summary>
/// <param name="Value">The stored programme key.</param>
/// <param name="Text">The programme name shown to the Admin.</param>
public sealed record AdminInterestProgramOption(int Value, string Text);

/// <summary>
/// The Admin programme-interests list: one page of active interests, the summary for the selected
/// programme, and the programme select options, all from one service read.
/// </summary>
/// <param name="Page">The paged rows, newest first.</param>
/// <param name="ProgramId">The programme filter that produced the page, or <c>null</c>.</param>
/// <param name="Summary">The programme summary header.</param>
/// <param name="TotalInterestCount">Every stored interest, including withdrawn rows, so the page can
/// tell "none yet" from "no matches".</param>
/// <param name="Programs">Every programme, for the filter select.</param>
public sealed record AdminInterestListing(
    PagedResult<AdminInterestRow> Page,
    int? ProgramId,
    AdminInterestSummary Summary,
    int TotalInterestCount,
    IReadOnlyList<AdminInterestProgramOption> Programs);
