using E_project.Helpers;
using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Admin;

/// <summary>One option of a donations filter select (DESIGN 8.13).</summary>
/// <param name="Value">The query-string value.</param>
/// <param name="Text">The label shown to the Admin.</param>
/// <param name="Selected">True for the current choice.</param>
public sealed record DonationFilterChoice(string Value, string Text, bool Selected);

/// <summary>
/// The donations filter row (DESIGN 8.13): status, NGO, cause, and the date range. It is a normal GET
/// form, so the list works without JavaScript.
/// </summary>
public sealed class DonationFiltersViewModel
{
    public required IReadOnlyList<DonationFilterChoice> Statuses { get; init; }

    public required IReadOnlyList<DonationFilterChoice> Ngos { get; init; }

    public required IReadOnlyList<DonationFilterChoice> Causes { get; init; }

    /// <summary>The HTML date value of the first day, or <c>null</c> while the filter is unset.</summary>
    public string? FromValue { get; init; }

    /// <summary>The HTML date value of the last day, or <c>null</c> while the filter is unset.</summary>
    public string? ToValue { get; init; }

    /// <summary>The Clear link destination; shown only while a filter is active.</summary>
    public string? ClearUrl { get; init; }

    /// <summary>
    /// The active filters as removable chips (DESIGN 9.2). Each chip's link keeps the other filters, so
    /// removing one never resets the rest.
    /// </summary>
    public IReadOnlyList<FilterChip> Chips { get; init; } = Array.Empty<FilterChip>();

    /// <summary>True when at least one filter is active, so the chips and Clear link are rendered.</summary>
    public bool HasActiveFilters => Chips.Count > 0;
}

/// <summary>
/// The totals row above the donations table (DESIGN 8.13): the count and amount of the successful
/// donations in the current read, each labelled as demo data.
/// </summary>
/// <param name="SuccessfulCount">How many matching donations succeeded.</param>
/// <param name="SuccessfulAmountText">The amount, in the shared "Rs. 1,250,000" format.</param>
public sealed record DonationTotalsModel(int SuccessfulCount, string SuccessfulAmountText);

/// <summary>
/// One row of the read-only Admin donations list (DESIGN 8.13): date, donor, cause, NGO, amount, method,
/// status, and reference. There is no action column: this page never edits or deletes a donation.
/// </summary>
/// <param name="DateText">The donation time in Pakistan time (DESIGN 9.8).</param>
/// <param name="DonorLabel">The donor's name, or the approved "Anonymous" label (DESIGN 8.13).</param>
/// <param name="IsAnonymous">True when the anonymous label is shown, so the page can mute it.</param>
/// <param name="CauseName">The cause the donation supports.</param>
/// <param name="NgoName">The NGO that owns the cause.</param>
/// <param name="AmountText">The amount in the shared format.</param>
/// <param name="MethodLabel">"Card (demo)", the same label the receipt and My Donations use.</param>
/// <param name="Status">The Success, Pending, or Failed badge (DESIGN 9.4).</param>
/// <param name="Reference">The stored transaction reference.</param>
public sealed record DonationListRowModel(
    string DateText,
    string DonorLabel,
    bool IsAnonymous,
    string CauseName,
    string NgoName,
    string AmountText,
    string MethodLabel,
    StatusBadgeModel Status,
    string Reference);

/// <summary>
/// The Admin donations page (DESIGN 8.13): the filter row, the totals, the paged table, and the
/// pagination, all built by the controller from one service read.
/// </summary>
public sealed class DonationListViewModel
{
    /// <summary>The GET destination of the filter form.</summary>
    public required string FilterActionUrl { get; init; }

    /// <summary>The status, NGO, cause, and date filters.</summary>
    public required DonationFiltersViewModel Filters { get; init; }

    /// <summary>The successful count and amount for the current filters.</summary>
    public required DonationTotalsModel Totals { get; init; }

    /// <summary>The requested page of donations.</summary>
    public required PagedResult<DonationListRowModel> Page { get; init; }

    /// <summary>The pagination links, built from the current filters.</summary>
    public required PaginationModel Pagination { get; init; }

    /// <summary>The result count line, in the listing pages' shared wording.</summary>
    public required string ResultCountLabel { get; init; }

    /// <summary>The Clear filters destination; the row shows the link only while a filter is active.</summary>
    public string? ClearFiltersUrl { get; init; }

    /// <summary>True when at least one donation exists, so the page can tell "none yet" from "no matches".</summary>
    public bool HasAnyDonation { get; init; }
}
