using E_project.Data;
using E_project.Helpers;
using E_project.Models;
using E_project.Services.Donations;
using Microsoft.EntityFrameworkCore;

namespace E_project.Services;

/// <summary>
/// The read-only Admin donations list (DESIGN 8.13; TASKS P5-15). Every read of <see cref="Donation"/>
/// for the Admin area lives here; the page receives rows and never touches <c>AppDbContext</c>.
/// <para>
/// The list keeps only the eight columns DESIGN 8.13 approves, so a card, CVV, or expiry value could not
/// reach the page even if one were stored (it is not: the demo form discards them). The totals row counts
/// successful donations only, over the same filters as the table, and the raised reading therefore agrees
/// with the public cause pages.
/// </para>
/// </summary>
public sealed class AdminDonationService : IAdminDonationService
{
    private readonly AppDbContext _context;

    public AdminDonationService(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<AdminDonationListing> GetListingAsync(
        AdminDonationQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var donations = _context.Donations.AsNoTracking();

        if (query.NgoId is int ngoId)
        {
            donations = donations.Where(donation => donation.Cause.NgoId == ngoId);
        }

        if (query.CauseId is int causeId)
        {
            donations = donations.Where(donation => donation.CauseId == causeId);
        }

        if (query.From is DateOnly from)
        {
            var start = StartOfPakistanDay(from);
            donations = donations.Where(donation => donation.CreatedAtUtc >= start);
        }

        if (query.To is DateOnly to)
        {
            // The upper bound is the start of the next Pakistan day, so the chosen date is included.
            var end = StartOfPakistanDay(to.AddDays(1));
            donations = donations.Where(donation => donation.CreatedAtUtc < end);
        }

        donations = query.Filter switch
        {
            AdminDonationFilter.Success => donations.Where(donation => donation.Status == DonationStatus.Success),
            AdminDonationFilter.Pending => donations.Where(donation => donation.Status == DonationStatus.Pending),
            AdminDonationFilter.Failed => donations.Where(donation => donation.Status == DonationStatus.Failed),
            _ => donations
        };

        var totalCount = await donations.CountAsync(cancellationToken);
        var totalDonationCount = await _context.Donations
            .AsNoTracking()
            .CountAsync(cancellationToken);

        var successful = donations.Where(donation => donation.Status == DonationStatus.Success);
        var successfulCount = await successful.CountAsync(cancellationToken);
        var successfulAmount = await successful
            .Select(donation => (decimal?)donation.Amount)
            .SumAsync(cancellationToken) ?? 0m;

        var totalPages = totalCount == 0
            ? 0
            : (int)Math.Ceiling(totalCount / (double)IAdminDonationService.PageSize);
        var page = totalPages == 0 ? 1 : Math.Clamp(query.Page, 1, totalPages);

        var rows = await donations
            .OrderByDescending(donation => donation.CreatedAtUtc)
            .ThenByDescending(donation => donation.Id)
            .Skip((page - 1) * IAdminDonationService.PageSize)
            .Take(IAdminDonationService.PageSize)
            .Select(donation => new AdminDonationRow(
                donation.Id,
                donation.CreatedAtUtc,
                donation.User.FullName,
                donation.IsAnonymous,
                donation.Cause.Name,
                donation.Cause.Ngo.Name,
                donation.Amount,
                donation.PaymentMethod,
                donation.Status,
                donation.TransactionReference))
            .ToListAsync(cancellationToken);

        // Both selects carry every stored row, including deactivated NGOs and causes, so a donation made
        // before a record was hidden stays reachable through the filters.
        var ngos = await _context.Ngos
            .AsNoTracking()
            .OrderBy(ngo => ngo.Name)
            .Select(ngo => new AdminDonationOption(ngo.Id, ngo.Name))
            .ToListAsync(cancellationToken);

        var causes = await _context.Causes
            .AsNoTracking()
            .OrderBy(cause => cause.Name)
            .Select(cause => new AdminDonationOption(cause.Id, cause.Name))
            .ToListAsync(cancellationToken);

        return new AdminDonationListing(
            new PagedResult<AdminDonationRow>(rows, page, IAdminDonationService.PageSize, totalCount),
            query.Filter,
            query.NgoId,
            query.CauseId,
            query.From,
            query.To,
            new AdminDonationTotals(successfulCount, successfulAmount),
            totalDonationCount,
            ngos,
            causes);
    }

    /// <summary>
    /// The UTC instant at which a Pakistan-time date begins (UTC+5, no daylight saving), so the range means
    /// the dates the Admin sees rather than the UTC dates the rows are stored with.
    /// </summary>
    private static DateTimeOffset StartOfPakistanDay(DateOnly date) =>
        new DateTimeOffset(date.ToDateTime(TimeOnly.MinValue), PakistanTime.Offset).ToUniversalTime();
}
