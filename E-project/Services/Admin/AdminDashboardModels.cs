using E_project.Models;

namespace E_project.Services.Admin;

/// <summary>
/// The counts and recent rows the Admin dashboard shows (DESIGN 8.15): the six stat cards, the five most
/// recent donations, and the five most recent queries. Every figure is computed from the database on each
/// request, so the dashboard never shows a cached or hard-coded number.
/// </summary>
/// <param name="NgoCount">Active NGOs, the ones the public site can show.</param>
/// <param name="ActiveCauseCount">Active causes of active NGOs.</param>
/// <param name="ProgramCount">Active programmes of active NGOs.</param>
/// <param name="UserCount">Every registered account, Admin included.</param>
/// <param name="DemoDonationTotal">The sum of successful demo donations.</param>
/// <param name="OpenQueryCount">Queries still in the New status, i.e. not answered yet.</param>
/// <param name="OverdueQueryCount">
/// New queries older than the configured reply target (<c>Support:ReplyTargetHours</c>), the same rule
/// DESIGN 8.11 uses for its Overdue badge.
/// </param>
/// <param name="RecentDonations">The five newest donations, newest first.</param>
/// <param name="RecentQueries">The five newest queries, newest first.</param>
public sealed record AdminDashboardSnapshot(
    int NgoCount,
    int ActiveCauseCount,
    int ProgramCount,
    int UserCount,
    decimal DemoDonationTotal,
    int OpenQueryCount,
    int OverdueQueryCount,
    IReadOnlyList<AdminRecentDonation> RecentDonations,
    IReadOnlyList<AdminRecentQuery> RecentQueries);

/// <summary>
/// One row of the dashboard's Recent donations panel (DESIGN 8.15). The donor's name is shown to the
/// Admin, except for a donation marked anonymous, which stays "Anonymous" (DESIGN 8.13).
/// </summary>
/// <param name="Id">The donation key.</param>
/// <param name="DonorName">The donor's full name as stored on the account.</param>
/// <param name="IsAnonymous">True when the donor chose to stay anonymous.</param>
/// <param name="CauseName">The cause the donation was made to.</param>
/// <param name="Amount">The donated amount.</param>
/// <param name="Status">Success, Pending, or Failed.</param>
/// <param name="CreatedAtUtc">When the donation was made, in UTC.</param>
public sealed record AdminRecentDonation(
    int Id,
    string DonorName,
    bool IsAnonymous,
    string CauseName,
    decimal Amount,
    DonationStatus Status,
    DateTimeOffset CreatedAtUtc);

/// <summary>
/// One row of the dashboard's Recent queries panel (DESIGN 8.15), which carries a "Reply" link.
/// </summary>
/// <param name="Id">The query key, used for the Reply link.</param>
/// <param name="Subject">The subject exactly as it was submitted (plain text).</param>
/// <param name="Name">The name the query was submitted under.</param>
/// <param name="Status">New, Replied, or Closed.</param>
/// <param name="CreatedAtUtc">When the query was received, in UTC.</param>
public sealed record AdminRecentQuery(
    int Id,
    string Subject,
    string Name,
    ContactQueryStatus Status,
    DateTimeOffset CreatedAtUtc);
