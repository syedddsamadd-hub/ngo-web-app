using E_project.Data;
using E_project.Helpers;
using E_project.Models;
using E_project.Services.Interests;
using Microsoft.EntityFrameworkCore;

namespace E_project.Services;

/// <summary>
/// The read-only Admin programme-interests list (DESIGN 8.14; TASKS P5-16). Every read lives here; the
/// page receives rows and never touches <c>AppDbContext</c>.
/// <para>
/// The list shows active interests only, because that is how "interested users" is counted everywhere
/// else (the programme page and the P5-06 interests figure); a withdrawn row is kept in the table but is
/// no longer an interest the Admin sees. There is no approval workflow, and the record carries no field
/// for one.
/// </para>
/// </summary>
public sealed class AdminProgramInterestService : IAdminProgramInterestService
{
    private readonly AppDbContext _context;

    public AdminProgramInterestService(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<AdminInterestListing> GetListingAsync(
        AdminInterestQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var interests = _context.ProgramInterests
            .AsNoTracking()
            .Where(interest => interest.Status == ProgramInterestStatus.Active);

        if (query.ProgramId is int programId)
        {
            interests = interests.Where(interest => interest.ProgramId == programId);
        }

        var totalCount = await interests.CountAsync(cancellationToken);
        var totalInterestCount = await _context.ProgramInterests
            .AsNoTracking()
            .CountAsync(cancellationToken);

        var summary = await BuildSummaryAsync(query.ProgramId, totalCount, cancellationToken);

        var totalPages = totalCount == 0
            ? 0
            : (int)Math.Ceiling(totalCount / (double)IAdminProgramInterestService.PageSize);
        var page = totalPages == 0 ? 1 : Math.Clamp(query.Page, 1, totalPages);

        var rows = await interests
            .OrderByDescending(interest => interest.CreatedAtUtc)
            .ThenByDescending(interest => interest.Id)
            .Skip((page - 1) * IAdminProgramInterestService.PageSize)
            .Take(IAdminProgramInterestService.PageSize)
            .Select(interest => new AdminInterestRow(
                interest.Id,
                interest.Program.Name,
                interest.Program.Ngo.Name,
                interest.User.FullName,
                interest.User.Email ?? string.Empty,
                interest.User.PhoneNumber,
                interest.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        // Every programme is offered, including a deactivated one, so its earlier interests stay filterable.
        var programs = await _context.Programs
            .AsNoTracking()
            .OrderBy(program => program.Name)
            .Select(program => new AdminInterestProgramOption(program.Id, program.Name))
            .ToListAsync(cancellationToken);

        return new AdminInterestListing(
            new PagedResult<AdminInterestRow>(rows, page, IAdminProgramInterestService.PageSize, totalCount),
            query.ProgramId,
            summary,
            totalInterestCount,
            programs);
    }

    /// <summary>
    /// Builds the programme summary header (DESIGN 8.14). Without a filter it covers every programme; with
    /// one it names the programme, its NGO, and its dates, and counts its active interests.
    /// </summary>
    private async Task<AdminInterestSummary> BuildSummaryAsync(
        int? programId,
        int interestedCount,
        CancellationToken cancellationToken)
    {
        if (programId is not int selectedId)
        {
            return new AdminInterestSummary(null, "All programmes", null, null, null, interestedCount);
        }

        var program = await _context.Programs
            .AsNoTracking()
            .Where(item => item.Id == selectedId)
            .Select(item => new
            {
                item.Name,
                NgoName = item.Ngo.Name,
                item.StartDate,
                item.EndDate
            })
            .FirstOrDefaultAsync(cancellationToken);

        return program is null
            ? new AdminInterestSummary(selectedId, "Unknown programme", null, null, null, interestedCount)
            : new AdminInterestSummary(
                selectedId,
                program.Name,
                program.NgoName,
                program.StartDate,
                program.EndDate,
                interestedCount);
    }
}
