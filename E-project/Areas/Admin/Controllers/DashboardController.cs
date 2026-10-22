using System.Globalization;
using E_project.Data;
using E_project.Helpers;
using E_project.Services;
using E_project.ViewModels.Admin;
using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Areas.Admin.Controllers;

/// <summary>
/// The Admin dashboard (DESIGN 8.15; TASKS P5-01). It is the first Admin page, so it also establishes the
/// area's guard: the controller requires the Admin role, which is the only thing that decides Admin access
/// (RULES Section 9.1). A guest is sent to Login; a signed-in non-admin is refused with the approved 403
/// page (the cookie's access-denied event answers 403 and Program.cs re-executes the system page).
/// </summary>
[Area("Admin")]
[Authorize(Roles = DbInitializer.AdminRole)]
public sealed class DashboardController : Controller
{
    /// <summary>DESIGN 8.13: an anonymous donation is shown as "Anonymous" even to the Admin.</summary>
    private const string AnonymousDonor = "Anonymous";

    private readonly IAdminDashboardService _dashboardService;

    public DashboardController(IAdminDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    /// <summary>
    /// The six stat cards, the five most recent donations and queries, and the four quick actions. Every
    /// figure is read from the database on each request (DESIGN 8.15).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
        var snapshot = await _dashboardService.GetAsync(cancellationToken);

        ViewData["Title"] = "Dashboard";
        // The Admin layout renders the top bar's breadcrumb from this value (DESIGN 8.2 and 9.9).
        ViewData["Breadcrumb"] = new[]
        {
            new BreadcrumbItem("Admin"),
            new BreadcrumbItem("Dashboard")
        };

        return View(new AdminDashboardViewModel
        {
            Stats = new List<AdminStatCardModel>
            {
                new("NGOs", Count(snapshot.NgoCount)),
                new("Active causes", Count(snapshot.ActiveCauseCount)),
                new("Programmes", Count(snapshot.ProgramCount)),
                new("Registered users", Count(snapshot.UserCount)),
                // DESIGN 8.15 asks for the demo total in rupees; no real money moves (PRD Section 9).
                new("Donations", Money.Format(snapshot.DemoDonationTotal), "Demo total"),
                // The overdue count sits on the card, as DESIGN 8.15 shows it.
                new("Open queries", Count(snapshot.OpenQueryCount), $"{Count(snapshot.OverdueQueryCount)} overdue")
            },
            RecentDonations = snapshot.RecentDonations
                .Select(donation => new AdminRecentDonationRowModel(
                    PakistanTime.FormatDate(donation.CreatedAtUtc),
                    DonorLabel(donation.DonorName, donation.IsAnonymous),
                    donation.CauseName,
                    Money.Format(donation.Amount),
                    StatusBadges.ForDonation(donation.Status)))
                .ToList(),
            RecentQueries = snapshot.RecentQueries
                .Select(query => new AdminRecentQueryRowModel(
                    query.Subject,
                    query.Name,
                    PakistanTime.FormatDateTime(query.CreatedAtUtc),
                    QueryReplyUrl(query.Id)))
                .ToList(),
            // DESIGN 8.15's four quick actions. Their modules land in later P5 tasks, so the links are
            // built from routing and start working as each one is built (recorded in TASKS Section 4).
            QuickActions = new List<AdminQuickActionModel>
            {
                new("Add NGO", AreaUrl("Create", "NGOs")),
                new("Add programme", AreaUrl("Create", "Programs")),
                new("Add cause", AreaUrl("Create", "Causes")),
                new("Upload gallery photo", AreaUrl("Create", "Gallery"))
            }
        });
    }

    /// <summary>A whole number with its thousands separator ("1,250").</summary>
    private static string Count(int value) => value.ToString("N0", CultureInfo.InvariantCulture);

    /// <summary>DESIGN 8.13: the donor's name, or "Anonymous" when the donation was marked anonymous.</summary>
    private static string DonorLabel(string? donorName, bool isAnonymous)
    {
        if (isAnonymous)
        {
            return AnonymousDonor;
        }

        return string.IsNullOrWhiteSpace(donorName) ? "—" : donorName.Trim();
    }

    /// <summary>
    /// The query page that holds the reply composer (DESIGN 8.11, P5-13). The route is built from routing,
    /// so it resolves as soon as that task creates the action.
    /// </summary>
    private string QueryReplyUrl(int queryId) =>
        Url.Action("Details", "Queries", new { area = "Admin", id = queryId })
            ?? $"/Admin/Queries/Details/{queryId}";

    /// <summary>An Admin-area destination, built from routing.</summary>
    private string AreaUrl(string action, string controller) =>
        Url.Action(action, controller, new { area = "Admin" })
            ?? $"/Admin/{controller}/{action}";
}
