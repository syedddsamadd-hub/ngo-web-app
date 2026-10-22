using E_project.Data;
using E_project.Models;
using E_project.Options;
using E_project.Services.Admin;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace E_project.Services;

/// <summary>
/// The Admin dashboard read service (DESIGN 8.15; TASKS P5-01). Each figure follows the rule the matching
/// public page already uses, so the dashboard and the site can never disagree about what "active" means:
/// active NGOs only, active causes of active NGOs, active programmes of active NGOs, successful donations
/// for the money total, and New queries for the open/overdue counts (DESIGN 8.11).
/// </summary>
public sealed class AdminDashboardService : IAdminDashboardService
{
    /// <summary>DESIGN 8.15 asks for five rows in each recent panel.</summary>
    private const int RecentRowCount = 5;

    private readonly AppDbContext _context;
    private readonly SupportOptions _supportOptions;

    public AdminDashboardService(AppDbContext context, IOptions<SupportOptions> supportOptions)
    {
        _context = context;
        _supportOptions = supportOptions.Value;
    }

    /// <inheritdoc />
    public async Task<AdminDashboardSnapshot> GetAsync(CancellationToken cancellationToken = default)
    {
        var ngoCount = await _context.Ngos
            .AsNoTracking()
            .CountAsync(ngo => ngo.IsActive, cancellationToken);

        var activeCauseCount = await _context.Causes
            .AsNoTracking()
            .CountAsync(cause => cause.IsActive && cause.Ngo.IsActive, cancellationToken);

        var programCount = await _context.Programs
            .AsNoTracking()
            .CountAsync(program => program.IsActive && program.Ngo.IsActive, cancellationToken);

        // Every account, including the seeded Admin (DESIGN 8.12 lists all registered members).
        var userCount = await _context.Users
            .AsNoTracking()
            .CountAsync(cancellationToken);

        // The demo total counts successful donations only, the same rule as My Donations and the Cause
        // pages (ARCHITECTURE Sections 14 and 27).
        var demoDonationTotal = await _context.Donations
            .AsNoTracking()
            .Where(donation => donation.Status == DonationStatus.Success)
            .SumAsync(donation => (decimal?)donation.Amount, cancellationToken) ?? 0m;

        var openQueryCount = await _context.ContactQueries
            .AsNoTracking()
            .CountAsync(query => query.Status == ContactQueryStatus.New, cancellationToken);

        // Overdue is the DESIGN 8.11 rule: still New, and older than the configured reply target.
        var overdueCutoff = DateTimeOffset.UtcNow.AddHours(-_supportOptions.ReplyTargetHours);
        var overdueQueryCount = await _context.ContactQueries
            .AsNoTracking()
            .CountAsync(
                query => query.Status == ContactQueryStatus.New && query.CreatedAtUtc < overdueCutoff,
                cancellationToken);

        var recentDonations = await _context.Donations
            .AsNoTracking()
            .OrderByDescending(donation => donation.CreatedAtUtc)
            .ThenByDescending(donation => donation.Id)
            .Take(RecentRowCount)
            .Select(donation => new AdminRecentDonation(
                donation.Id,
                donation.User.FullName,
                donation.IsAnonymous,
                donation.Cause.Name,
                donation.Amount,
                donation.Status,
                donation.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        var recentQueries = await _context.ContactQueries
            .AsNoTracking()
            .OrderByDescending(query => query.CreatedAtUtc)
            .ThenByDescending(query => query.Id)
            .Take(RecentRowCount)
            .Select(query => new AdminRecentQuery(
                query.Id,
                query.Subject,
                query.Name,
                query.Status,
                query.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        return new AdminDashboardSnapshot(
            ngoCount,
            activeCauseCount,
            programCount,
            userCount,
            demoDonationTotal,
            openQueryCount,
            overdueQueryCount,
            recentDonations,
            recentQueries);
    }
}
