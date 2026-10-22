using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Admin;

/// <summary>
/// One stat card on the Admin dashboard (DESIGN 8.15): the label, the figure, and an optional small line
/// under it (the overdue count on the Open queries card).
/// </summary>
/// <param name="Label">The card label, for example "Active causes".</param>
/// <param name="Value">The figure, already formatted.</param>
/// <param name="Meta">An optional small line under the figure.</param>
public sealed record AdminStatCardModel(string Label, string Value, string? Meta = null);

/// <summary>
/// One row of the Recent donations panel (DESIGN 8.15): the date, the donor (or "Anonymous"), the cause,
/// the amount, and the status badge.
/// </summary>
/// <param name="DateLabel">The donation date in Pakistan time ("22 Oct 2026").</param>
/// <param name="DonorLabel">The donor's name, or "Anonymous" when the donation is anonymous.</param>
/// <param name="CauseName">The cause the donation was made to.</param>
/// <param name="AmountLabel">The formatted amount ("Rs. 1,250").</param>
/// <param name="Status">The approved Success, Pending, or Failed badge (DESIGN 9.4).</param>
public sealed record AdminRecentDonationRowModel(
    string DateLabel,
    string DonorLabel,
    string CauseName,
    string AmountLabel,
    StatusBadgeModel Status);

/// <summary>
/// One row of the Recent queries panel (DESIGN 8.15), which carries the "Reply" link.
/// </summary>
/// <param name="Subject">The query subject (plain text).</param>
/// <param name="FromLabel">The name the query was submitted under.</param>
/// <param name="ReceivedLabel">When it was received in Pakistan time ("22 Oct 2026, 3:45 PM").</param>
/// <param name="ReplyUrl">The query page that holds the reply composer (P5-13).</param>
public sealed record AdminRecentQueryRowModel(
    string Subject,
    string FromLabel,
    string ReceivedLabel,
    string ReplyUrl);

/// <summary>One quick action button (DESIGN 8.15).</summary>
/// <param name="Label">The button label.</param>
/// <param name="Url">The destination, built by the controller from routing.</param>
public sealed record AdminQuickActionModel(string Label, string Url);

/// <summary>
/// The Admin dashboard (DESIGN 8.15): the six stat cards, the recent donations and queries panels, and the
/// four quick actions. Every value comes from <c>IAdminDashboardService</c> on each request.
/// </summary>
public sealed class AdminDashboardViewModel
{
    /// <summary>NGOs, Active causes, Programmes, Registered users, Donations, and Open queries.</summary>
    public required IReadOnlyList<AdminStatCardModel> Stats { get; init; }

    /// <summary>The five newest donations, newest first.</summary>
    public required IReadOnlyList<AdminRecentDonationRowModel> RecentDonations { get; init; }

    /// <summary>The five newest queries, newest first.</summary>
    public required IReadOnlyList<AdminRecentQueryRowModel> RecentQueries { get; init; }

    /// <summary>Add NGO, Add programme, Add cause, and Upload gallery photo.</summary>
    public required IReadOnlyList<AdminQuickActionModel> QuickActions { get; init; }
}
