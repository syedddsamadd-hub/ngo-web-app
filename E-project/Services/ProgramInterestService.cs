using E_project.Data;
using E_project.Helpers;
using E_project.Models;
using E_project.Services.Programs;
using Microsoft.EntityFrameworkCore;

namespace E_project.Services;

/// <summary>
/// Reads and records programme interest (RULES Section 13; PRD Section 10; ARCHITECTURE Sections 27
/// and 28.3). The unique index on (UserId, ProgramId) is the final guard against duplicates: if two
/// submissions race, the second one is reported as already sent rather than failing the request.
/// </summary>
public sealed class ProgramInterestService : IProgramInterestService
{
    /// <summary>The approved My Programs page size (ARCHITECTURE Section 29).</summary>
    private const int MyProgramsPageSize = 10;

    private readonly AppDbContext _context;

    public ProgramInterestService(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<ProgramInterestState?> GetForUserAsync(
        int programId,
        string userId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        return await _context.ProgramInterests
            .AsNoTracking()
            .Where(interest => interest.ProgramId == programId && interest.UserId == userId)
            .Select(interest => new ProgramInterestState(interest.Status, interest.CreatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ProgramInterestOutcome> ShowInterestAsync(
        int programId,
        string userId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        // Only an active programme of an active NGO exists publicly (ARCHITECTURE Section 27).
        var programme = await _context.Programs
            .AsNoTracking()
            .Where(candidate => candidate.Id == programId
                && candidate.IsActive
                && candidate.Ngo.IsActive)
            .Select(candidate => new { candidate.StartDate })
            .FirstOrDefaultAsync(cancellationToken);

        if (programme is null)
        {
            return ProgramInterestOutcome.NotFound;
        }

        // "Upcoming" is the site's local date, exactly as the listing defines it (ARCHITECTURE 27).
        if (programme.StartDate < PakistanTime.TodayInPakistan())
        {
            return ProgramInterestOutcome.Ended;
        }

        var existing = await _context.ProgramInterests
            .FirstOrDefaultAsync(
                interest => interest.ProgramId == programId && interest.UserId == userId,
                cancellationToken);

        if (existing is not null)
        {
            if (existing.Status == ProgramInterestStatus.Active)
            {
                return ProgramInterestOutcome.AlreadySent;
            }

            // Showing interest again after withdrawing reactivates the one recorded row; the record is
            // never deleted (RULES Section 7; ARCHITECTURE Section 28.3).
            existing.Status = ProgramInterestStatus.Active;
            existing.WithdrawnAtUtc = null;

            await _context.SaveChangesAsync(cancellationToken);

            return ProgramInterestOutcome.Sent;
        }

        _context.ProgramInterests.Add(new ProgramInterest
        {
            UserId = userId,
            ProgramId = programId,
            Status = ProgramInterestStatus.Active,
            CreatedAtUtc = DateTimeOffset.UtcNow
        });

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            // The unique (UserId, ProgramId) index rejected a simultaneous duplicate. That is the
            // expected "already sent" answer only when the other request really created the row;
            // any other failure is rethrown so it is never hidden.
            var duplicateExists = await _context.ProgramInterests
                .AsNoTracking()
                .AnyAsync(
                    interest => interest.ProgramId == programId && interest.UserId == userId,
                    cancellationToken);

            if (!duplicateExists)
            {
                throw;
            }

            return ProgramInterestOutcome.AlreadySent;
        }

        return ProgramInterestOutcome.Sent;
    }

    /// <inheritdoc />
    public async Task<ProgramInterestListing> GetMyProgramsAsync(
        string userId,
        int page,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        // Only active interests on programmes that still exist publicly (ARCHITECTURE Section 27).
        var interests = _context.ProgramInterests
            .AsNoTracking()
            .Where(interest => interest.UserId == userId
                && interest.Status == ProgramInterestStatus.Active
                && interest.Program.IsActive
                && interest.Program.Ngo.IsActive);

        var totalCount = await interests.CountAsync(cancellationToken);
        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)MyProgramsPageSize);
        var currentPage = totalPages == 0 ? 1 : Math.Clamp(page, 1, totalPages);

        var items = await interests
            .OrderByDescending(interest => interest.CreatedAtUtc)
            .ThenByDescending(interest => interest.Id)
            .Skip((currentPage - 1) * MyProgramsPageSize)
            .Take(MyProgramsPageSize)
            .Select(interest => new ProgramInterestListItem(
                interest.ProgramId,
                interest.Program.Name,
                interest.Program.Ngo.Name,
                interest.Program.StartDate,
                interest.Program.EndDate,
                interest.Program.Location,
                interest.Program.ImagePath,
                interest.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        return new ProgramInterestListing(
            new PagedResult<ProgramInterestListItem>(items, currentPage, MyProgramsPageSize, totalCount));
    }

    /// <inheritdoc />
    public async Task<ProgramInterestWithdrawOutcome> WithdrawAsync(
        int programId,
        string userId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        var interest = await _context.ProgramInterests
            .Include(candidate => candidate.Program)
            .ThenInclude(programme => programme.Ngo)
            .FirstOrDefaultAsync(
                candidate => candidate.ProgramId == programId && candidate.UserId == userId,
                cancellationToken);

        if (interest is null || !interest.Program.IsActive || !interest.Program.Ngo.IsActive)
        {
            return ProgramInterestWithdrawOutcome.NotFound;
        }

        // Interest is withdrawn while the programme is upcoming, which is the only state DESIGN 7.4
        // offers the action in; after the start date it no longer applies.
        if (interest.Program.StartDate < PakistanTime.TodayInPakistan())
        {
            return ProgramInterestWithdrawOutcome.Ended;
        }

        if (interest.Status != ProgramInterestStatus.Active)
        {
            return ProgramInterestWithdrawOutcome.NotInterested;
        }

        // The row stays: only its status and timestamp change (RULES Section 7; ARCHITECTURE 28.3).
        interest.Status = ProgramInterestStatus.Withdrawn;
        interest.WithdrawnAtUtc = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return ProgramInterestWithdrawOutcome.Withdrawn;
    }
}
