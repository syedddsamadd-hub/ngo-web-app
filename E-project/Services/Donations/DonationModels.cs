using E_project.Helpers;
using E_project.Models;

namespace E_project.Services.Donations;

/// <summary>
/// The Admin donation settings the form uses (ARCHITECTURE Section 9; PRD Section 9). The presets are
/// already parsed and ascending, and an unreadable stored value is skipped rather than shown.
/// </summary>
/// <param name="MinAmount">The smallest accepted amount.</param>
/// <param name="MaxAmount">The largest accepted amount.</param>
/// <param name="PresetAmounts">The quick amount buttons, ascending; empty when none are usable.</param>
public sealed record DonationSettingsSnapshot(
    decimal MinAmount,
    decimal MaxAmount,
    IReadOnlyList<decimal> PresetAmounts);

/// <summary>
/// One active cause of an active NGO that can be donated to (ARCHITECTURE Section 27). It carries the
/// category so the no-cause form can group the choices and filter them by category.
/// </summary>
/// <param name="Id">The cause key.</param>
/// <param name="CategoryId">The cause category key.</param>
/// <param name="CategoryName">The category name, used as the option group.</param>
/// <param name="Name">The cause title.</param>
/// <param name="NgoName">The NGO that runs the cause.</param>
/// <param name="ImagePath">The stored relative image path, when one was uploaded.</param>
public sealed record DonationCauseOption(
    int Id,
    int CategoryId,
    string CategoryName,
    string Name,
    string NgoName,
    string? ImagePath);

/// <summary>
/// The submitted donation form (PRD Section 9; ARCHITECTURE Section 14). Card values are validated and
/// then discarded: nothing here is stored or logged.
/// </summary>
/// <param name="CauseId">The chosen cause, or <c>null</c> when none was selected.</param>
/// <param name="Amount">The chosen amount.</param>
/// <param name="PaymentMethod">Credit or debit (demo only).</param>
/// <param name="CardNumber">The card number as typed; spaces and dashes are stripped before validation.</param>
/// <param name="CardholderName">The name on the card.</param>
/// <param name="Expiry">The expiry as <c>MM/YY</c> or <c>MM/YYYY</c>.</param>
/// <param name="Cvv">Three or four digits.</param>
/// <param name="IsAnonymous">The stored anonymous preference (PRD Section 9).</param>
/// <param name="UserId">The signed-in donor, taken from the cookie by the controller, never from the form.</param>
public sealed record DonationRequest(
    int? CauseId,
    decimal Amount,
    PaymentMethod PaymentMethod,
    string CardNumber,
    string CardholderName,
    string Expiry,
    string Cvv,
    bool IsAnonymous,
    string UserId);

/// <summary>Whether a donation was created or rejected before anything was written.</summary>
public enum DonationAttemptStatus
{
    /// <summary>A donation row was stored; <see cref="DonationAttemptResult.DonationId"/> is set.</summary>
    Created,

    /// <summary>Nothing was stored; the errors explain which fields to fix.</summary>
    Rejected
}

/// <summary>
/// The outcome of one donation attempt. A rejected attempt never writes a row, so a failed Luhn check,
/// an expired card, or an out-of-range amount cannot create a donation (RULES Section 15).
/// </summary>
/// <param name="Status">Created or rejected.</param>
/// <param name="DonationId">The stored donation key when created, otherwise 0.</param>
/// <param name="Errors">Field name to message for a rejected attempt; empty when created.</param>
public sealed record DonationAttemptResult(
    DonationAttemptStatus Status,
    int DonationId,
    IReadOnlyDictionary<string, string> Errors)
{
    public static DonationAttemptResult Created(int donationId) =>
        new(DonationAttemptStatus.Created, donationId, new Dictionary<string, string>());

    public static DonationAttemptResult Rejected(IReadOnlyDictionary<string, string> errors) =>
        new(DonationAttemptStatus.Rejected, 0, errors);
}

/// <summary>
/// One donation as its result page shows it (DESIGN 6.12; ARCHITECTURE Section 14). It is loaded for the
/// signed-in owner only, and it stays readable after the cause or NGO is deactivated, because historical
/// donations must remain meaningful (ARCHITECTURE Section 14).
/// </summary>
public sealed record DonationReceipt(
    int Id,
    string Reference,
    DonationStatus Status,
    decimal Amount,
    PaymentMethod PaymentMethod,
    bool IsAnonymous,
    DateTimeOffset CreatedAtUtc,
    int CauseId,
    string CauseName,
    int NgoId,
    string NgoName,
    string? UserEmail,
    string UserFullName);

/// <summary>
/// The My Donations filters (DESIGN 7.3): the status, the year, and the page from the query string. An
/// unknown status or a year with no donations is ignored, so a hand-edited URL shows the full history
/// instead of an empty page, the way the public listings behave.
/// </summary>
/// <param name="Status">The chosen status, or <c>null</c> for All.</param>
/// <param name="Year">The chosen Pakistan-time year, or <c>null</c> for All years.</param>
/// <param name="Page">The requested page; the service clamps it.</param>
public sealed record DonationHistoryQuery(DonationStatus? Status, int? Year, int Page);

/// <summary>
/// One row of the signed-in user's donation history (DESIGN 7.3). The cause and NGO names are read even
/// after either is deactivated, because a past donation must stay meaningful (ARCHITECTURE Section 14).
/// </summary>
public sealed record DonationHistoryItem(
    int Id,
    string Reference,
    DonationStatus Status,
    decimal Amount,
    PaymentMethod PaymentMethod,
    DateTimeOffset CreatedAtUtc,
    int CauseId,
    string CauseName,
    int NgoId,
    string NgoName);

/// <summary>
/// The My Donations page (DESIGN 7.3): the filtered page of rows, the summary figures, and the years the
/// year filter offers. The summary is account-wide (it does not move with the filters), matching My
/// Profile's "Total donated" and "Donations made".
/// </summary>
/// <param name="Items">The rows on the requested page, newest first.</param>
/// <param name="TotalDonated">The sum of successful donations only (PRD Section 9).</param>
/// <param name="DonationsMade">Every donation row, including pending and failed attempts.</param>
/// <param name="CausesSupported">The distinct causes that received a successful donation.</param>
/// <param name="Years">The Pakistan-time years that hold a donation, newest first.</param>
public sealed record DonationHistoryPage(
    PagedResult<DonationHistoryItem> Items,
    decimal TotalDonated,
    int DonationsMade,
    int CausesSupported,
    IReadOnlyList<int> Years);
