using E_project.Data;
using E_project.Helpers;
using E_project.Models;
using E_project.Services.Files;
using E_project.Services.Programs;
using Microsoft.EntityFrameworkCore;

namespace E_project.Services;

/// <summary>
/// The Admin Programmes module (DESIGN 8.6; TASKS P5-06). Reads and writes stay here: the page receives
/// the records from <c>Services/Programs/AdminProgramModels.cs</c> and never touches <c>AppDbContext</c>.
/// <para>
/// Programmes are soft-deleted through <see cref="NgoProgram.IsActive"/> (RULES Section 7), so no method
/// here removes a row. The interests figure is counted from the stored interest rows; withdrawing keeps a
/// row, so only Active interests are counted, which matches what My Programs lists (P4-05).
/// </para>
/// </summary>
public sealed class AdminProgramService : IAdminProgramService
{
    /// <summary>The longest search term accepted from the query string (the listings' shared limit).</summary>
    private const int MaxSearchLength = 100;

    private readonly AppDbContext _context;
    private readonly IFileService _fileService;

    public AdminProgramService(AppDbContext context, IFileService fileService)
    {
        _context = context;
        _fileService = fileService;
    }

    /// <inheritdoc />
    public async Task<AdminProgramListing> GetListingAsync(
        AdminProgramQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var search = Normalize(query.Search, MaxSearchLength);

        var totalProgramCount = await _context.Programs.AsNoTracking().CountAsync(cancellationToken);

        var programmes = _context.Programs.AsNoTracking();

        if (search is not null)
        {
            // SQL Server's default collation is case-insensitive, so one condition covers both cases.
            programmes = programmes.Where(programme => programme.Name.Contains(search));
        }

        programmes = query.Status switch
        {
            AdminProgramStatusFilter.Active => programmes.Where(programme => programme.IsActive),
            AdminProgramStatusFilter.Inactive => programmes.Where(programme => !programme.IsActive),
            _ => programmes
        };

        if (query.ProgramCategoryId is int categoryId and > 0)
        {
            programmes = programmes.Where(programme => programme.ProgramCategoryId == categoryId);
        }

        if (query.NgoId is int ngoId and > 0)
        {
            programmes = programmes.Where(programme => programme.NgoId == ngoId);
        }

        var totalCount = await programmes.CountAsync(cancellationToken);
        var totalPages = totalCount == 0
            ? 0
            : (int)Math.Ceiling(totalCount / (double)IAdminProgramService.PageSize);
        var page = totalPages == 0 ? 1 : Math.Clamp(query.Page, 1, totalPages);

        // DESIGN 8.6's list columns: image, name, category, NGO, dates, location, interests, status. The
        // interests figure counts Active rows only: a withdrawn interest is kept but no longer counts, the
        // same reading My Programs uses (P4-05).
        var projected = await programmes
            .OrderByDescending(programme => programme.StartDate)
            .ThenBy(programme => programme.Name)
            .Skip((page - 1) * IAdminProgramService.PageSize)
            .Take(IAdminProgramService.PageSize)
            .Select(programme => new
            {
                programme.Id,
                programme.Name,
                CategoryName = programme.ProgramCategory.Name,
                NgoName = programme.Ngo.Name,
                programme.StartDate,
                programme.EndDate,
                programme.Location,
                InterestCount = programme.Interests
                    .Count(interest => interest.Status == ProgramInterestStatus.Active),
                programme.ImagePath,
                programme.IsActive
            })
            .ToListAsync(cancellationToken);

        var items = projected
            .Select(row => new AdminProgramRow(
                row.Id,
                row.Name,
                row.CategoryName,
                row.NgoName,
                row.StartDate,
                row.EndDate,
                row.Location,
                row.InterestCount,
                row.ImagePath,
                row.IsActive))
            .ToList();

        return new AdminProgramListing(
            new PagedResult<AdminProgramRow>(items, page, IAdminProgramService.PageSize, totalCount),
            search,
            query.Status,
            query.ProgramCategoryId is > 0 ? query.ProgramCategoryId : null,
            query.NgoId is > 0 ? query.NgoId : null,
            totalProgramCount);
    }

    /// <inheritdoc />
    public async Task<AdminProgramFormOptions> GetFormOptionsAsync(
        int? includeCategoryId = null,
        int? includeNgoId = null,
        CancellationToken cancellationToken = default)
    {
        // The active records are what a new programme may use; the record a programme already holds stays
        // listed even after it is deactivated, so editing never silently moves the programme.
        var categories = await _context.ProgramCategories
            .AsNoTracking()
            .Where(category => category.IsActive || category.Id == includeCategoryId)
            .OrderBy(category => category.DisplayOrder)
            .ThenBy(category => category.Name)
            .Select(category => new AdminProgramOption(category.Id, category.Name, category.IsActive))
            .ToListAsync(cancellationToken);

        var ngos = await _context.Ngos
            .AsNoTracking()
            .Where(ngo => ngo.IsActive || ngo.Id == includeNgoId)
            .OrderBy(ngo => ngo.Name)
            .Select(ngo => new AdminProgramOption(ngo.Id, ngo.Name, ngo.IsActive))
            .ToListAsync(cancellationToken);

        return new AdminProgramFormOptions(categories, ngos);
    }

    /// <inheritdoc />
    public async Task<AdminProgramEditor?> GetForEditAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return null;
        }

        return await _context.Programs
            .AsNoTracking()
            .Where(programme => programme.Id == id)
            .Select(programme => new AdminProgramEditor(
                programme.Id,
                programme.Name,
                programme.ProgramCategoryId,
                programme.NgoId,
                programme.Overview,
                programme.Goals,
                programme.WhoItHelps,
                programme.Activities,
                programme.StartDate,
                programme.EndDate,
                programme.Location,
                programme.ImagePath,
                programme.IsActive))
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<AdminProgramSaveResult> CreateAsync(
        AdminProgramInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (input.EndDate is DateOnly endDate && endDate < input.StartDate)
        {
            return AdminProgramSaveResult.DatesOutOfOrder();
        }

        var references = await CheckReferencesAsync(input, cancellationToken);
        if (references.UnknownCategory || references.UnknownNgo)
        {
            return references;
        }

        var image = await SaveUploadAsync(input.Image, cancellationToken);
        if (image.Error is not null)
        {
            return AdminProgramSaveResult.Refused(image.Error);
        }

        var programme = new NgoProgram
        {
            Name = input.Name.Trim(),
            ProgramCategoryId = input.ProgramCategoryId,
            NgoId = input.NgoId,
            Overview = input.Overview.Trim(),
            Goals = NormalizeMultiline(input.Goals, 2000) ?? string.Empty,
            WhoItHelps = input.WhoItHelps.Trim(),
            Activities = NormalizeMultiline(input.Activities, 2000) ?? string.Empty,
            StartDate = input.StartDate,
            EndDate = input.EndDate,
            Location = input.Location.Trim(),
            IsActive = input.IsActive,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        if (!input.RemoveImage && image.Path is not null)
        {
            programme.ImagePath = image.Path;
        }

        _context.Programs.Add(programme);
        await _context.SaveChangesAsync(cancellationToken);

        return AdminProgramSaveResult.Saved(programme.Id);
    }

    /// <inheritdoc />
    public async Task<AdminProgramSaveResult> UpdateAsync(
        int id,
        AdminProgramInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        var programme = id <= 0
            ? null
            : await _context.Programs.FirstOrDefaultAsync(found => found.Id == id, cancellationToken);

        if (programme is null)
        {
            return AdminProgramSaveResult.Missing();
        }

        if (input.EndDate is DateOnly endDate && endDate < input.StartDate)
        {
            return AdminProgramSaveResult.DatesOutOfOrder();
        }

        var references = await CheckReferencesAsync(input, cancellationToken);
        if (references.UnknownCategory || references.UnknownNgo)
        {
            return references;
        }

        var image = await SaveUploadAsync(input.Image, cancellationToken);
        if (image.Error is not null)
        {
            return AdminProgramSaveResult.Refused(image.Error);
        }

        var oldImage = programme.ImagePath;

        programme.Name = input.Name.Trim();
        programme.ProgramCategoryId = input.ProgramCategoryId;
        programme.NgoId = input.NgoId;
        programme.Overview = input.Overview.Trim();
        programme.Goals = NormalizeMultiline(input.Goals, 2000) ?? string.Empty;
        programme.WhoItHelps = input.WhoItHelps.Trim();
        programme.Activities = NormalizeMultiline(input.Activities, 2000) ?? string.Empty;
        programme.StartDate = input.StartDate;
        programme.EndDate = input.EndDate;
        programme.Location = input.Location.Trim();
        programme.IsActive = input.IsActive;

        // Remove beats replace, so an Admin who ticks Remove and also picks a file gets what they asked.
        if (input.RemoveImage)
        {
            programme.ImagePath = null;
        }
        else if (image.Path is not null)
        {
            programme.ImagePath = image.Path;
        }

        await _context.SaveChangesAsync(cancellationToken);

        // The new path is stored first, so a failed write never leaves the record pointing at a deleted
        // file. Owner-supplied assets (/images/…) are refused by FileService and stay on disk.
        if (!string.Equals(oldImage, programme.ImagePath, StringComparison.Ordinal))
        {
            RemoveUpload(oldImage);
        }

        return AdminProgramSaveResult.Saved(programme.Id);
    }

    /// <inheritdoc />
    public async Task<bool> SetActiveAsync(
        int id,
        bool isActive,
        CancellationToken cancellationToken = default)
    {
        var programme = id <= 0
            ? null
            : await _context.Programs.FirstOrDefaultAsync(found => found.Id == id, cancellationToken);

        if (programme is null)
        {
            return false;
        }

        if (programme.IsActive == isActive)
        {
            // A repeated submit is not an error and writes nothing.
            return true;
        }

        programme.IsActive = isActive;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <summary>
    /// Confirms that the chosen category and NGO still exist, so a tampered post can never reach the
    /// database as a missing foreign key.
    /// </summary>
    private async Task<AdminProgramSaveResult> CheckReferencesAsync(
        AdminProgramInput input,
        CancellationToken cancellationToken)
    {
        var categoryExists = await _context.ProgramCategories
            .AnyAsync(category => category.Id == input.ProgramCategoryId, cancellationToken);
        var ngoExists = await _context.Ngos.AnyAsync(ngo => ngo.Id == input.NgoId, cancellationToken);

        return AdminProgramSaveResult.UnknownReference(!categoryExists, !ngoExists);
    }

    /// <summary>
    /// Stores one optional upload. A missing file is not an error; a rejected file returns the message
    /// <c>FileService</c> supplied, which the form shows under that field.
    /// </summary>
    private async Task<(string? Path, string? Error)> SaveUploadAsync(
        IFormFile? file,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            return (null, null);
        }

        var result = await _fileService.SaveImageAsync(file, UploadFolder.Programs, cancellationToken);

        return result.Succeeded
            ? (result.RelativePath, null)
            : (null, result.Message);
    }

    /// <summary>Removes a file this service stored; owner assets and other paths are refused.</summary>
    private void RemoveUpload(string? relativePath)
    {
        if (!string.IsNullOrWhiteSpace(relativePath))
        {
            _fileService.DeleteImage(relativePath);
        }
    }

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

    /// <summary>
    /// Normalizes a one-item-per-line text: Windows and CRLF line endings become one line feed, blank lines
    /// and surrounding spaces are dropped, and the result is capped at the column's length. Goals and
    /// activities are read one per line by the public programme page (DESIGN 6.9).
    /// </summary>
    private static string? NormalizeMultiline(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var lines = value
            .Replace("\r\n", "\n", StringComparison.Ordinal)
            .Replace('\r', '\n')
            .Split('\n')
            .Select(line => line.Trim())
            .Where(line => line.Length > 0)
            .ToList();

        if (lines.Count == 0)
        {
            return null;
        }

        var joined = string.Join('\n', lines);
        return joined.Length <= maxLength ? joined : joined[..maxLength];
    }
}
