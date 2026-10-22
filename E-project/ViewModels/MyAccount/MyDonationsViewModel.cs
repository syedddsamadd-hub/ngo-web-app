using E_project.ViewModels.Shared;

namespace E_project.ViewModels.MyAccount;

/// <summary>One option of the status or year select in the filter row (DESIGN 7.3).</summary>
/// <param name="Value">The query-string value; empty for "All".</param>
/// <param name="Text">The visible option text.</param>
/// <param name="Selected">True for the current choice.</param>
public sealed record DonationFilterOption(string Value, string Text, bool Selected);

/// <summary>
/// The filter row above the history (DESIGN 7.3): the status select, the year select, and the Clear link.
/// It is a normal GET form, so the page filters without JavaScript.
/// </summary>
/// <param name="Statuses">All, Success, Pending, and Failed.</param>
/// <param name="Years">All years followed by the Pakistan-time years that hold a donation.</param>
/// <param name="ClearUrl">The unfiltered page; the Clear link appears only while a filter is active.</param>
public sealed record DonationFilterModel(
    IReadOnlyList<DonationFilterOption> Statuses,
    IReadOnlyList<DonationFilterOption> Years,
    string? ClearUrl)
{
    public bool HasActiveFilters => ClearUrl is not null;
}

/// <summary>
/// One donation row (DESIGN 7.3). The desktop table shows every value as its own column; below 768px the
/// same row reflows into a card with the cause and amount first, then the date and status.
/// </summary>
/// <param name="Id">The donation key, used for the receipt link.</param>
/// <param name="DateLabel">The donation date in Pakistan time ("12 Oct 2026").</param>
/// <param name="CauseName">The cause title.</param>
/// <param name="NgoName">The NGO that runs the cause, shown under it in muted text.</param>
/// <param name="AmountLabel">The formatted amount ("Rs. 1,250").</param>
/// <param name="MethodLabel">DESIGN 7.3 shows the demo method as "Card (demo)".</param>
/// <param name="Status">The approved Success, Pending, or Failed badge (DESIGN 9.4).</param>
/// <param name="ReceiptUrl">The owner-only receipt page.</param>
public sealed record DonationRowModel(
    int Id,
    string DateLabel,
    string CauseName,
    string NgoName,
    string AmountLabel,
    string MethodLabel,
    StatusBadgeModel Status,
    string ReceiptUrl);

/// <summary>
/// My Donations (DESIGN 7.3): the summary row, the GET filter row, the paged history, and the two empty
/// states (no donations at all, and no rows for the chosen filters).
/// </summary>
public sealed class MyDonationsViewModel
{
    /// <summary>The shared account navigation's user summary.</summary>
    public required AccountNavViewModel Navigation { get; init; }

    /// <summary>Total donated, number of donations, and causes supported.</summary>
    public required IReadOnlyList<ProfileStatModel> Stats { get; init; }

    /// <summary>The filter row values and destinations.</summary>
    public required DonationFilterModel Filter { get; init; }

    /// <summary>The rows on this page, newest first.</summary>
    public required IReadOnlyList<DonationRowModel> Rows { get; init; }

    /// <summary>Pagination for the filtered history (10 per page).</summary>
    public required PaginationModel Pagination { get; init; }

    /// <summary>True when the user has never donated; the empty state then offers Donate Now.</summary>
    public required bool HasAnyDonations { get; init; }

    /// <summary>The unfiltered GET destination of the filter form.</summary>
    public required string FilterActionUrl { get; init; }

    /// <summary>The Donate Now destination of the empty state.</summary>
    public required string DonateUrl { get; init; }

    /// <summary>The muted demo note every donation page carries (DESIGN 7.3).</summary>
    public string DemoNote => "This is a demo payment. No real money was charged.";
}

/// <summary>
/// One donation receipt (DESIGN 7.3): the reference, the date and time, the cause and NGO links, the
/// amount, the demo method, and the status. It is loaded for the signed-in owner only, so another user's
/// receipt answers 404 (RULES Section 9.2).
/// </summary>
public sealed class DonationReceiptViewModel
{
    /// <summary>The shared account navigation's user summary.</summary>
    public required AccountNavViewModel Navigation { get; init; }

    public required string Reference { get; init; }

    /// <summary>"12 Oct 2026, 3:45 PM" in Pakistan time.</summary>
    public required string DateLabel { get; init; }

    public required string CauseName { get; init; }

    public required string CauseUrl { get; init; }

    public required string NgoName { get; init; }

    public required string NgoUrl { get; init; }

    public required string AmountLabel { get; init; }

    /// <summary>DESIGN 7.3 shows the demo method as "Card (demo)".</summary>
    public string MethodLabel => "Card (demo)";

    public required StatusBadgeModel Status { get; init; }

    /// <summary>"Back to my donations".</summary>
    public required string BackUrl { get; init; }

    /// <summary>The failed-payment retry, which keeps the cause and the amount (DESIGN 7.3).</summary>
    public string? TryAgainUrl { get; init; }

    /// <summary>The muted demo note every donation page carries (DESIGN 7.3).</summary>
    public string DemoNote => "This is a demo payment. No real money was charged.";
}
