using E_project.Services.Donations;

namespace E_project.Services;

/// <summary>
/// The dummy donation flow (ARCHITECTURE Section 14; PRD Section 9). The service validates the active
/// cause, the amount limits, and the demo card data, creates the transaction reference and status, and
/// never stores or logs card details. A confirmation email goes through <c>IEmailService</c> on success.
/// </summary>
public interface IDonationService
{
    /// <summary>The Admin donation settings, with the approved defaults when no record exists.</summary>
    Task<DonationSettingsSnapshot> GetSettingsAsync(CancellationToken cancellationToken = default);

    /// <summary>Every active cause of an active NGO, grouped-ready by category (DESIGN 6.12).</summary>
    Task<IReadOnlyList<DonationCauseOption>> GetCauseOptionsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Validates and records one dummy donation. Card data that fails validation is rejected before any
    /// row is written; a valid number follows the approved demo rules (0002 fails, 0010 pends, anything
    /// else succeeds). Returns the new donation key, which the controller uses for the result page.
    /// </summary>
    Task<DonationAttemptResult> DonateAsync(
        DonationRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// The result page data for one donation, or <c>null</c> when it does not exist or belongs to another
    /// user (RULES Section 15: users see only their own donations).
    /// </summary>
    Task<DonationReceipt?> GetReceiptAsync(
        int donationId,
        string userId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// One page of the signed-in user's own donation history (DESIGN 7.3; ARCHITECTURE Section 26.2),
    /// newest first, filtered by status and Pakistan-time year, with the account-wide summary figures and
    /// the years the filter offers. Every query is filtered by <paramref name="userId"/>, so no other
    /// user's row can appear (RULES Section 9.2).
    /// </summary>
    Task<DonationHistoryPage> GetHistoryAsync(
        string userId,
        DonationHistoryQuery query,
        CancellationToken cancellationToken = default);
}
