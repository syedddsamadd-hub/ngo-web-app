using E_project.Data;
using E_project.Helpers;
using E_project.Services.Newsletter;
using Microsoft.EntityFrameworkCore;

namespace E_project.Services;

/// <summary>
/// The Admin newsletter subscribers list (DESIGN 8.17; TASKS P5-18). Every read and the two state changes
/// live here; the page receives rows and never touches <c>AppDbContext</c>.
/// <para>
/// The row carries only the three approved columns, so the unsubscribe token is never projected and can
/// never reach the HTML. Addresses are never deleted: deactivating keeps the row and stamps
/// <c>UnsubscribedAtUtc</c>, which is the same write the public unsubscribe link makes.
/// </para>
/// </summary>
public sealed class AdminNewsletterService : IAdminNewsletterService
{
    /// <summary>The longest search term accepted from the query string (the listings' shared limit).</summary>
    private const int MaxSearchLength = 100;

    private readonly AppDbContext _context;

    public AdminNewsletterService(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<AdminNewsletterListing> GetListingAsync(
        AdminNewsletterQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var search = Normalize(query.Search, MaxSearchLength);

        var subscribers = _context.NewsletterSubscribers.AsNoTracking();

        // The active count is account-wide, like the totals row on the donations list: it describes the
        // newsletter as a whole and does not move with the filter (DESIGN 8.17 asks for the total count).
        var activeCount = await subscribers.CountAsync(
            subscriber => subscriber.IsActive,
            cancellationToken);

        var totalCount = await subscribers.CountAsync(cancellationToken);

        if (search is not null)
        {
            // SQL Server's default collation is case-insensitive, so one condition covers both cases.
            subscribers = subscribers.Where(subscriber => subscriber.Email.Contains(search));
        }

        subscribers = query.Status switch
        {
            AdminNewsletterStatusFilter.Active => subscribers.Where(subscriber => subscriber.IsActive),
            AdminNewsletterStatusFilter.Unsubscribed => subscribers.Where(subscriber => !subscriber.IsActive),
            _ => subscribers
        };

        var filteredCount = await subscribers.CountAsync(cancellationToken);

        var totalPages = filteredCount == 0
            ? 0
            : (int)Math.Ceiling(filteredCount / (double)IAdminNewsletterService.PageSize);
        var page = totalPages == 0 ? 1 : Math.Clamp(query.Page, 1, totalPages);

        var rows = await subscribers
            .OrderByDescending(subscriber => subscriber.SubscribedAtUtc)
            .ThenByDescending(subscriber => subscriber.Id)
            .Skip((page - 1) * IAdminNewsletterService.PageSize)
            .Take(IAdminNewsletterService.PageSize)
            .Select(subscriber => new AdminNewsletterRow(
                subscriber.Id,
                subscriber.Email,
                subscriber.SubscribedAtUtc,
                subscriber.IsActive))
            .ToListAsync(cancellationToken);

        return new AdminNewsletterListing(
            new PagedResult<AdminNewsletterRow>(rows, page, IAdminNewsletterService.PageSize, filteredCount),
            search,
            activeCount,
            totalCount);
    }

    /// <inheritdoc />
    public async Task<bool> SetActiveAsync(
        int id,
        bool isActive,
        CancellationToken cancellationToken = default)
    {
        var subscriber = await _context.NewsletterSubscribers
            .FirstOrDefaultAsync(row => row.Id == id, cancellationToken);

        if (subscriber is null)
        {
            return false;
        }

        // A repeated POST writes nothing, so a double click cannot move the stamp again.
        if (subscriber.IsActive == isActive)
        {
            return true;
        }

        subscriber.IsActive = isActive;
        subscriber.UnsubscribedAtUtc = isActive ? null : DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <summary>Trims the search text and keeps it inside the shared length limit.</summary>
    private static string? Normalize(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var trimmed = value.Trim();
        return trimmed.Length <= maxLength ? trimmed : trimmed[..maxLength];
    }
}
