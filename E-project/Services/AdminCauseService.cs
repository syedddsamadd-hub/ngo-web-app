using E_project.Data;
using E_project.Helpers;
using E_project.Models;
using E_project.Services.Causes;
using E_project.Services.Files;
using Microsoft.EntityFrameworkCore;

namespace E_project.Services;

/// <summary>
/// The Admin Causes module (DESIGN 8.5; TASKS P5-04). Reads and writes stay here: the page receives the
/// records from <c>Services/Causes/AdminCauseModels.cs</c> and never touches <c>AppDbContext</c>.
/// <para>
/// Causes are soft-deleted through <see cref="Cause.IsActive"/> (RULES Section 7), so no method here
/// removes a row. The raised amount and the progress bar come from successful donations only, exactly as
/// the public cause pages compute them (ARCHITECTURE Section 27), and nothing is stored.
/// </para>
/// </summary>
public sealed class AdminCauseService : IAdminCauseService
{
    /// <summary>The longest search term accepted from the query string (the listings' shared limit).</summary>
    private const int MaxSearchLength = 100;

    private readonly AppDbContext _context;
    private readonly IFileService _fileService;

    public AdminCauseService(AppDbContext context, IFileService fileService)
    {
        _context = context;
        _fileService = fileService;
    }

    /// <inheritdoc />
    public async Task<AdminCauseListing> GetListingAsync(
        AdminCauseQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var search = Normalize(query.Search, MaxSearchLength);

        var totalCauseCount = await _context.Causes.AsNoTracking().CountAsync(cancellationToken);

        var causes = _context.Causes.AsNoTracking();

        if (search is not null)
        {
            // SQL Server's default collation is case-insensitive, so one condition covers both cases.
            causes = causes.Where(cause => cause.Name.Contains(search));
        }

        causes = query.Status switch
        {
            AdminCauseStatusFilter.Active => causes.Where(cause => cause.IsActive),
            AdminCauseStatusFilter.Inactive => causes.Where(cause => !cause.IsActive),
            _ => causes
        };

        if (query.CauseCategoryId is int categoryId and > 0)
        {
            causes = causes.Where(cause => cause.CauseCategoryId == categoryId);
        }

        if (query.NgoId is int ngoId and > 0)
        {
            causes = causes.Where(cause => cause.NgoId == ngoId);
        }

        var totalCount = await causes.CountAsync(cancellationToken);
        var totalPages = totalCount == 0
            ? 0
            : (int)Math.Ceiling(totalCount / (double)IAdminCauseService.PageSize);
        var page = totalPages == 0 ? 1 : Math.Clamp(query.Page, 1, totalPages);

        // DESIGN 8.5's list columns: image, name, category, NGO, target, raised, progress, status. The
        // raised amount is the sum of successful donations only, the public pages' rule.
        var projected = await causes
            .OrderBy(cause => cause.Name)
            .Skip((page - 1) * IAdminCauseService.PageSize)
            .Take(IAdminCauseService.PageSize)
            .Select(cause => new
            {
                cause.Id,
                cause.Name,
                CategoryName = cause.CauseCategory.Name,
                NgoName = cause.Ngo.Name,
                cause.TargetAmount,
                RaisedAmount = cause.Donations
                    .Where(donation => donation.Status == DonationStatus.Success)
                    .Sum(donation => (decimal?)donation.Amount) ?? 0m,
                cause.ImagePath,
                cause.IsActive
            })
            .ToListAsync(cancellationToken);

        var items = projected
            .Select(row => new AdminCauseRow(
                row.Id,
                row.Name,
                row.CategoryName,
                row.NgoName,
                row.TargetAmount,
                row.RaisedAmount,
                Progress.Percent(row.RaisedAmount, row.TargetAmount),
                row.ImagePath,
                row.IsActive))
            .ToList();

        return new AdminCauseListing(
            new PagedResult<AdminCauseRow>(items, page, IAdminCauseService.PageSize, totalCount),
            search,
            query.Status,
            query.CauseCategoryId is > 0 ? query.CauseCategoryId : null,
            query.NgoId is > 0 ? query.NgoId : null,
            totalCauseCount);
    }

    /// <inheritdoc />
    public async Task<AdminCauseFormOptions> GetFormOptionsAsync(
        int? includeCategoryId = null,
        int? includeNgoId = null,
        CancellationToken cancellationToken = default)
    {
        // The active records are what a new cause may use; the record a cause already holds stays listed
        // even after it is deactivated, so editing never silently moves the cause to another one.
        var categories = await _context.CauseCategories
            .AsNoTracking()
            .Where(category => category.IsActive || category.Id == includeCategoryId)
            .OrderBy(category => category.DisplayOrder)
            .ThenBy(category => category.Name)
            .Select(category => new AdminCauseOption(category.Id, category.Name, category.IsActive))
            .ToListAsync(cancellationToken);

        var ngos = await _context.Ngos
            .AsNoTracking()
            .Where(ngo => ngo.IsActive || ngo.Id == includeNgoId)
            .OrderBy(ngo => ngo.Name)
            .Select(ngo => new AdminCauseOption(ngo.Id, ngo.Name, ngo.IsActive))
            .ToListAsync(cancellationToken);

        return new AdminCauseFormOptions(categories, ngos);
    }

    /// <inheritdoc />
    public async Task<AdminCauseEditor?> GetForEditAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return null;
        }

        return await _context.Causes
            .AsNoTracking()
            .Where(cause => cause.Id == id)
            .Select(cause => new AdminCauseEditor(
                cause.Id,
                cause.Name,
                cause.CauseCategoryId,
                cause.NgoId,
                cause.Description,
                cause.HowItHelps,
                cause.TargetAmount,
                cause.ImagePath,
                cause.IsFeatured,
                cause.IsActive))
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<AdminCauseSaveResult> CreateAsync(
        AdminCauseInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        var references = await CheckReferencesAsync(input, cancellationToken);
        if (references.UnknownCategory || references.UnknownNgo)
        {
            return references;
        }

        var image = await SaveUploadAsync(input.Image, cancellationToken);
        if (image.Error is not null)
        {
            return AdminCauseSaveResult.Refused(image.Error);
        }

        var cause = new Cause
        {
            Name = input.Name.Trim(),
            CauseCategoryId = input.CauseCategoryId,
            NgoId = input.NgoId,
            Description = input.Description.Trim(),
            HowItHelps = NormalizeMultiline(input.HowItHelps, 2000),
            TargetAmount = decimal.Round(input.TargetAmount, 2, MidpointRounding.AwayFromZero),
            IsFeatured = input.IsFeatured,
            IsActive = input.IsActive,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        if (!input.RemoveImage && image.Path is not null)
        {
            cause.ImagePath = image.Path;
        }

        _context.Causes.Add(cause);
        await _context.SaveChangesAsync(cancellationToken);

        return AdminCauseSaveResult.Saved(cause.Id);
    }

    /// <inheritdoc />
    public async Task<AdminCauseSaveResult> UpdateAsync(
        int id,
        AdminCauseInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        var cause = id <= 0
            ? null
            : await _context.Causes.FirstOrDefaultAsync(found => found.Id == id, cancellationToken);

        if (cause is null)
        {
            return AdminCauseSaveResult.Missing();
        }

        var references = await CheckReferencesAsync(input, cancellationToken);
        if (references.UnknownCategory || references.UnknownNgo)
        {
            return references;
        }

        var image = await SaveUploadAsync(input.Image, cancellationToken);
        if (image.Error is not null)
        {
            return AdminCauseSaveResult.Refused(image.Error);
        }

        var oldImage = cause.ImagePath;

        cause.Name = input.Name.Trim();
        cause.CauseCategoryId = input.CauseCategoryId;
        cause.NgoId = input.NgoId;
        cause.Description = input.Description.Trim();
        cause.HowItHelps = NormalizeMultiline(input.HowItHelps, 2000);
        cause.TargetAmount = decimal.Round(input.TargetAmount, 2, MidpointRounding.AwayFromZero);
        cause.IsFeatured = input.IsFeatured;
        cause.IsActive = input.IsActive;

        // Remove beats replace, so an Admin who ticks Remove and also picks a file gets what they asked.
        if (input.RemoveImage)
        {
            cause.ImagePath = null;
        }
        else if (image.Path is not null)
        {
            cause.ImagePath = image.Path;
        }

        await _context.SaveChangesAsync(cancellationToken);

        // The new path is stored first, so a failed write never leaves the record pointing at a deleted
        // file. Owner-supplied assets (/images/…) are refused by FileService and stay on disk.
        if (!string.Equals(oldImage, cause.ImagePath, StringComparison.Ordinal))
        {
            RemoveUpload(oldImage);
        }

        return AdminCauseSaveResult.Saved(cause.Id);
    }

    /// <inheritdoc />
    public async Task<bool> SetActiveAsync(int id, bool isActive, CancellationToken cancellationToken = default)
    {
        var cause = id <= 0
            ? null
            : await _context.Causes.FirstOrDefaultAsync(found => found.Id == id, cancellationToken);

        if (cause is null)
        {
            return false;
        }

        if (cause.IsActive == isActive)
        {
            // A repeated submit is not an error and writes nothing.
            return true;
        }

        cause.IsActive = isActive;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <summary>
    /// Confirms that the chosen category and NGO still exist, so a tampered post can never reach the
    /// database as a missing foreign key.
    /// </summary>
    private async Task<AdminCauseSaveResult> CheckReferencesAsync(
        AdminCauseInput input,
        CancellationToken cancellationToken)
    {
        var categoryExists = await _context.CauseCategories
            .AnyAsync(category => category.Id == input.CauseCategoryId, cancellationToken);
        var ngoExists = await _context.Ngos.AnyAsync(ngo => ngo.Id == input.NgoId, cancellationToken);

        return AdminCauseSaveResult.UnknownReference(!categoryExists, !ngoExists);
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

        var result = await _fileService.SaveImageAsync(file, UploadFolder.Causes, cancellationToken);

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
    /// Normalizes the multi-line "How your donation helps" text: Windows and CRLF line endings become one
    /// line feed, blank lines and surrounding spaces are dropped, and the result is capped at the column's
    /// length. One point per line is how the public cause page reads it (DESIGN 6.11).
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
