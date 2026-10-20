using E_project.Data;
using E_project.Helpers;
using E_project.Models;
using E_project.Services.Programs;
using Microsoft.EntityFrameworkCore;

namespace E_project.Services;

/// <summary>
/// Public programme queries (DESIGN 6.8; ARCHITECTURE Sections 22.3 and 27). Only active programmes of
/// active NGOs are listed; the area counts use the current status, search, and NGO filters but not the
/// selected category, so the three tiles stay stable while a visitor browses areas.
/// </summary>
public sealed class ProgramService : IProgramService
{
    private readonly AppDbContext _context;

    public ProgramService(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Escapes the characters SQL Server's <c>LIKE</c> treats as wildcards, so the visitor's search
    /// text is matched literally. The backslash escape character is declared on each <c>LIKE</c>.
    /// </summary>
    private static string EscapeLike(string value) => value
        .Replace("\\", "\\\\")
        .Replace("%", "\\%")
        .Replace("_", "\\_")
        .Replace("[", "\\[");

    /// <inheritdoc />
    public async Task<ProgramListing> GetListingAsync(
        ProgramQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var today = PakistanTime.TodayInPakistan();

        // Every active category is offered, in the Admin's order (DESIGN 6.8 names the three areas and
        // says the other categories live in the filter bar).
        var categories = await _context.ProgramCategories
            .AsNoTracking()
            .Where(category => category.IsActive)
            .OrderBy(category => category.DisplayOrder)
            .ThenBy(category => category.Name)
            .Select(category => category.Name)
            .ToListAsync(cancellationToken);

        // Only NGOs that can return a result are offered, so no choice produces an empty page.
        var ngos = await _context.Ngos
            .AsNoTracking()
            .Where(ngo => ngo.IsActive && ngo.Programs.Any(programme => programme.IsActive))
            .OrderBy(ngo => ngo.Name)
            .Select(ngo => new ProgramNgoOption(ngo.Id, ngo.Name))
            .ToListAsync(cancellationToken);

        // Resolve the selection against the options, so an unknown or deactivated value falls back to
        // "all" instead of producing an empty page with a misleading chip (ARCHITECTURE Section 27).
        var selectedCategory = categories.FirstOrDefault(name =>
            !string.IsNullOrWhiteSpace(query.CategoryName)
            && string.Equals(name, query.CategoryName.Trim(), StringComparison.OrdinalIgnoreCase));

        var selectedNgoId = query.NgoId is { } ngoId && ngos.Any(ngo => ngo.Id == ngoId)
            ? ngoId
            : (int?)null;

        var programmes = _context.Programs
            .AsNoTracking()
            .Where(programme => programme.IsActive && programme.Ngo.IsActive);

        programmes = query.Status switch
        {
            ProgramStatus.Completed => programmes.Where(programme => programme.StartDate < today),
            ProgramStatus.Upcoming => programmes.Where(programme => programme.StartDate >= today),
            _ => programmes
        };

        if (selectedNgoId is { } id)
        {
            programmes = programmes.Where(programme => programme.NgoId == id);
        }

        if (!string.IsNullOrEmpty(query.Search))
        {
            // The search text is matched literally: SQL Server LIKE would otherwise treat % and _ as
            // wildcards and return everything for a search such as "%". SQL Server's default collation
            // is case-insensitive, so one condition covers both cases.
            var pattern = $"%{EscapeLike(query.Search)}%";

            programmes = programmes.Where(programme =>
                EF.Functions.Like(programme.Name, pattern, "\\")
                || EF.Functions.Like(programme.Overview, pattern, "\\"));
        }

        // The three tiles count the current status/search/NGO result before the category filter is
        // applied, so choosing one area does not change the other counts (DESIGN 6.8).
        var areaRows = await programmes
            .Where(programme => ProgramAreas.All.Contains(programme.ProgramCategory.Name))
            .GroupBy(programme => programme.ProgramCategory.Name)
            .Select(group => new { Name = group.Key, Count = group.Count() })
            .ToListAsync(cancellationToken);

        var areas = ProgramAreas.All
            .Select(name => new ProgramAreaSummary(
                name,
                areaRows.FirstOrDefault(row => row.Name == name)?.Count ?? 0))
            .ToList();

        if (selectedCategory is not null)
        {
            programmes = programmes.Where(programme => programme.ProgramCategory.Name == selectedCategory);
        }

        // Soonest first means upcoming by soonest start, then completed by newest start (ARCHITECTURE
        // 22.3; DESIGN 6.8). Newest first is the most recently created programme.
        IQueryable<NgoProgram> ordered = query.Sort switch
        {
            ProgramSort.Newest => programmes
                .OrderByDescending(programme => programme.CreatedAtUtc)
                .ThenBy(programme => programme.Name),

            _ => query.Status switch
            {
                ProgramStatus.Upcoming => programmes
                    .OrderBy(programme => programme.StartDate)
                    .ThenBy(programme => programme.Name),

                ProgramStatus.Completed => programmes
                    .OrderByDescending(programme => programme.StartDate)
                    .ThenBy(programme => programme.Name),

                _ => programmes
                    .OrderBy(programme => programme.StartDate >= today ? 0 : 1)
                    .ThenBy(programme => programme.StartDate >= today ? programme.StartDate : DateOnly.MaxValue)
                    .ThenByDescending(programme => programme.StartDate)
                    .ThenBy(programme => programme.Name)
            }
        };

        var totalCount = await ordered.CountAsync(cancellationToken);

        var totalPages = totalCount == 0
            ? 0
            : (int)Math.Ceiling(totalCount / (double)IProgramService.PageSize);
        var page = totalPages == 0 ? 1 : Math.Clamp(query.Page, 1, totalPages);

        var items = await ordered
            .Skip((page - 1) * IProgramService.PageSize)
            .Take(IProgramService.PageSize)
            .Select(programme => new ProgramListItem(
                programme.Id,
                programme.Name,
                programme.Overview,
                programme.ImagePath,
                programme.ProgramCategory.Name,
                programme.Ngo.Name,
                programme.StartDate,
                programme.EndDate,
                programme.Location,
                programme.StartDate < today))
            .ToListAsync(cancellationToken);

        return new ProgramListing(
            categories,
            ngos,
            areas,
            selectedCategory,
            selectedNgoId,
            new PagedResult<ProgramListItem>(items, page, IProgramService.PageSize, totalCount));
    }
}
