using E_project.Helpers;
using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Admin;

/// <summary>One option of the programme filter select (DESIGN 8.14).</summary>
/// <param name="Value">The query-string value.</param>
/// <param name="Text">The label shown to the Admin.</param>
/// <param name="Selected">True for the current choice.</param>
public sealed record InterestFilterChoice(string Value, string Text, bool Selected);

/// <summary>
/// The programme filter row (DESIGN 8.14): one select, Apply, and Clear. It is a normal GET form, so the
/// list works without JavaScript.
/// </summary>
public sealed class InterestFiltersViewModel
{
    public required IReadOnlyList<InterestFilterChoice> Programs { get; init; }

    /// <summary>The Clear link destination; shown only while the filter is active.</summary>
    public string? ClearUrl { get; init; }

    /// <summary>True when a programme is selected, so the Clear link is rendered.</summary>
    public bool HasActiveFilter { get; init; }
}

/// <summary>
/// The programme summary header above the table (DESIGN 8.14): the selected programme (or every
/// programme), its NGO and dates when one is chosen, and the number of interested users.
/// </summary>
/// <param name="ProgramLabel">The programme name, or "All programmes".</param>
/// <param name="NgoName">The NGO of the selected programme, or <c>null</c> without a filter.</param>
/// <param name="DateRangeText">The programme's dates, or <c>null</c> without a filter.</param>
/// <param name="InterestedCount">How many users are interested.</param>
public sealed record InterestSummaryModel(
    string ProgramLabel,
    string? NgoName,
    string? DateRangeText,
    int InterestedCount);

/// <summary>
/// One row of the read-only programme-interests list (DESIGN 8.14): the programme, the user's name and
/// email, the phone, and when the interest was submitted. There is no action column and no approval
/// state to show.
/// </summary>
/// <param name="ProgramName">The programme the interest is for.</param>
/// <param name="NgoName">The NGO that owns the programme.</param>
/// <param name="UserName">The user's full name.</param>
/// <param name="UserEmail">The user's email address, or "Not provided".</param>
/// <param name="PhoneLabel">The phone number, or "Not provided".</param>
/// <param name="HasPhone">False when the phone is missing, so the page can mute the placeholder.</param>
/// <param name="SubmittedText">When the interest was submitted, in Pakistan time.</param>
public sealed record InterestListRowModel(
    string ProgramName,
    string NgoName,
    string UserName,
    string UserEmail,
    string PhoneLabel,
    bool HasPhone,
    string SubmittedText);

/// <summary>
/// The Admin programme-interests page (DESIGN 8.14): the filter, the programme summary header, the paged
/// table, and the pagination, all built by the controller from one service read.
/// </summary>
public sealed class InterestListViewModel
{
    /// <summary>The GET destination of the filter form.</summary>
    public required string FilterActionUrl { get; init; }

    /// <summary>The programme filter.</summary>
    public required InterestFiltersViewModel Filters { get; init; }

    /// <summary>The programme summary header and its interested-user count.</summary>
    public required InterestSummaryModel Summary { get; init; }

    /// <summary>The requested page of interests.</summary>
    public required PagedResult<InterestListRowModel> Page { get; init; }

    /// <summary>The pagination links, built from the current filter.</summary>
    public required PaginationModel Pagination { get; init; }

    /// <summary>The result count line, in the listing pages' shared wording.</summary>
    public required string ResultCountLabel { get; init; }

    /// <summary>The Clear filters destination; the row shows the link only while the filter is active.</summary>
    public string? ClearFiltersUrl { get; init; }

    /// <summary>True when at least one interest exists, so the page can tell "none yet" from "no matches".</summary>
    public bool HasAnyInterest { get; init; }
}
