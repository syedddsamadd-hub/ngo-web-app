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
}
