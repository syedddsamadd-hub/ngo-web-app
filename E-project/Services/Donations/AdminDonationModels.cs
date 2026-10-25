using E_project.Helpers;
using E_project.Models;

namespace E_project.Services.Donations;

/// <summary>
/// The DESIGN 8.13 status filter: every donation, or one of the three stored states. An unknown
/// query-string value falls back to <see cref="All"/>.
/// </summary>
public enum AdminDonationFilter
{
    All,
    Success,
    Pending,
    Failed
}

/// <summary>
/// One Admin donations read (DESIGN 8.13): the status, NGO, and cause filters, the optional date range,
/// and the requested page. The dates are Pakistan-time dates, the way the Admin entered them.
/// </summary>
/// <param name="Filter">The selected status filter.</param>
/// <param name="NgoId">The selected NGO, or <c>null</c> for every NGO.</param>
/// <param name="CauseId">The selected cause, or <c>null</c> for every cause.</param>
/// <param name="From">The first donation date to include, or <c>null</c>.</param>
/// <param name="To">The last donation date to include, or <c>null</c>.</param>
/// <param name="Page">The requested page, one-based.</param>
public sealed record AdminDonationQuery(
    AdminDonationFilter Filter,
    int? NgoId,
    int? CauseId,
    DateOnly? From,
    DateOnly? To,
    int Page);

/// <summary>
/// One row of the read-only Admin donations list (DESIGN 8.13): date, donor, cause, NGO, amount, method,
/// status, and reference. No card, CVV, or expiry value exists in storage, so none can appear here.
/// </summary>
/// <param name="Id">The donation key; it is not shown on the page.</param>
/// <param name="CreatedAtUtc">When the donation was made, in UTC; the page shows Pakistan time.</param>
/// <param name="DonorName">The donor's full name from the account.</param>
/// <param name="IsAnonymous">True when the donor chose the anonymous option (DESIGN 8.13).</param>
/// <param name="CauseName">The cause the donation supports.</param>
/// <param name="NgoName">The NGO that owns the cause.</param>
/// <param name="Amount">The donated amount; the page formats it with the money helper.</param>
/// <param name="PaymentMethod">Credit or debit; both are the demo card method.</param>
/// <param name="Status">Success, Pending, or Failed (DESIGN 9.4).</param>
/// <param name="TransactionReference">The unique reference stored with the donation.</param>
public sealed record AdminDonationRow(
    int Id,
    DateTimeOffset CreatedAtUtc,
    string DonorName,
    bool IsAnonymous,
    string CauseName,
    string NgoName,
    decimal Amount,
    PaymentMethod PaymentMethod,
    DonationStatus Status,
    string TransactionReference);

/// <summary>
/// The count and amount of the successful donations in the current read, shown in the totals row above
/// the table (DESIGN 8.13).
/// </summary>
/// <param name="SuccessfulCount">How many matching donations succeeded.</param>
/// <param name="SuccessfulAmount">What those successful donations add up to.</param>
public sealed record AdminDonationTotals(int SuccessfulCount, decimal SuccessfulAmount);

/// <summary>
/// One option of the NGO or cause select (DESIGN 8.13). The list carries every stored NGO and cause,
/// including deactivated ones, so a historical donation stays filterable.
/// </summary>
/// <param name="Value">The stored key.</param>
/// <param name="Text">The name shown to the Admin.</param>
public sealed record AdminDonationOption(int Value, string Text);

/// <summary>
/// The Admin donations list: one page, the filters it was produced from, the totals, and the select
/// options, all from one service read.
/// </summary>
/// <param name="Page">The paged rows, newest first.</param>
/// <param name="Filter">The status filter that produced the page.</param>
/// <param name="NgoId">The NGO filter that produced the page, or <c>null</c>.</param>
/// <param name="CauseId">The cause filter that produced the page, or <c>null</c>.</param>
/// <param name="From">The first date filter that produced the page, or <c>null</c>.</param>
/// <param name="To">The last date filter that produced the page, or <c>null</c>.</param>
/// <param name="Totals">The successful count and amount for the filtered rows (DESIGN 8.13).</param>
/// <param name="TotalDonationCount">Every stored donation, so the page can tell "none yet" from
/// "no matches".</param>
/// <param name="Ngos">Every NGO, for the filter select.</param>
/// <param name="Causes">Every cause, for the filter select.</param>
public sealed record AdminDonationListing(
    PagedResult<AdminDonationRow> Page,
    AdminDonationFilter Filter,
    int? NgoId,
    int? CauseId,
    DateOnly? From,
    DateOnly? To,
    AdminDonationTotals Totals,
    int TotalDonationCount,
    IReadOnlyList<AdminDonationOption> Ngos,
    IReadOnlyList<AdminDonationOption> Causes);
