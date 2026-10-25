using E_project.Data;
using E_project.Helpers;
using E_project.Services.Users;
using Microsoft.EntityFrameworkCore;

namespace E_project.Services;

/// <summary>
/// The read-only Admin Users list (DESIGN 8.12; TASKS P5-14). Every read lives here; the page receives
/// <see cref="AdminUserRow"/> records and never touches <c>AppDbContext</c>.
/// <para>
/// The projection carries only the six columns DESIGN 8.12 approves, so a password hash, security stamp, or
/// sign-in token can never reach the page. The donation count includes every donation record the account
/// holds, matching My Profile's "Donations made" reading (P4-02), while the raised total elsewhere still
/// counts successful rows only.
/// </para>
/// </summary>
public sealed class AdminUserService : IAdminUserService
{
    /// <summary>The longest search term accepted from the query string (the listings' shared limit).</summary>
    private const int MaxSearchLength = 100;

    private readonly AppDbContext _context;

    public AdminUserService(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<AdminUserListing> GetListingAsync(
        AdminUserQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var search = Normalize(query.Search, MaxSearchLength);

        var users = _context.Users.AsNoTracking();

        if (search is not null)
        {
            // SQL Server's default collation is case-insensitive, so one condition covers both cases.
            users = users.Where(user =>
                user.FullName.Contains(search)
                || (user.Email != null && user.Email.Contains(search))
                || (user.PhoneNumber != null && user.PhoneNumber.Contains(search)));
        }

        if (query.RegisteredFrom is DateOnly from)
        {
            var start = StartOfPakistanDay(from);
            users = users.Where(user => user.CreatedAtUtc >= start);
        }

        if (query.RegisteredTo is DateOnly to)
        {
            // The upper bound is the start of the next Pakistan day, so the chosen date is included.
            var end = StartOfPakistanDay(to.AddDays(1));
            users = users.Where(user => user.CreatedAtUtc < end);
        }

        var totalCount = await users.CountAsync(cancellationToken);
        var totalUserCount = await _context.Users
            .AsNoTracking()
            .CountAsync(cancellationToken);

        var totalPages = totalCount == 0
            ? 0
            : (int)Math.Ceiling(totalCount / (double)IAdminUserService.PageSize);
        var page = totalPages == 0 ? 1 : Math.Clamp(query.Page, 1, totalPages);

        var rows = await users
            .OrderByDescending(user => user.CreatedAtUtc)
            .ThenBy(user => user.FullName)
            .ThenBy(user => user.Id)
            .Skip((page - 1) * IAdminUserService.PageSize)
            .Take(IAdminUserService.PageSize)
            .Select(user => new AdminUserRow(
                user.FullName,
                user.Email ?? string.Empty,
                user.PhoneNumber,
                user.CreatedAtUtc,
                user.Donations.Count,
                user.ProfileCompletedAtUtc != null))
            .ToListAsync(cancellationToken);

        return new AdminUserListing(
            new PagedResult<AdminUserRow>(rows, page, IAdminUserService.PageSize, totalCount),
            search,
            query.RegisteredFrom,
            query.RegisteredTo,
            totalUserCount);
    }

    /// <summary>
    /// The UTC instant at which a Pakistan-time date begins (UTC+5, no daylight saving), so the range means
    /// the dates the Admin sees rather than the UTC dates the rows are stored with.
    /// </summary>
    private static DateTimeOffset StartOfPakistanDay(DateOnly date) =>
        new DateTimeOffset(date.ToDateTime(TimeOnly.MinValue), PakistanTime.Offset).ToUniversalTime();

    /// <summary>Trims a value and returns <c>null</c> when it is blank or too long for its column.</summary>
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
