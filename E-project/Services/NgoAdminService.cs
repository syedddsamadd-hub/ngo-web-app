using E_project.Data;
using E_project.Helpers;
using E_project.Models;
using E_project.Services.Files;
using E_project.Services.Ngos;
using Microsoft.EntityFrameworkCore;

namespace E_project.Services;

/// <summary>
/// The Admin NGO module (DESIGN 8.4; TASKS P5-02). Reads and writes stay here: the page receives the
/// records from <c>Services/Ngos/AdminNgoModels.cs</c> and never touches <c>AppDbContext</c>.
/// <para>
/// NGOs are soft-deleted through <see cref="NGO.IsActive"/> (RULES Section 7), so no method here removes
/// a row. Images are the only files that are deleted, and only after the stored path changes.
/// </para>
/// </summary>
public sealed class NgoAdminService : INgoAdminService
{
    /// <summary>The longest search term accepted from the query string (the listings' shared limit).</summary>
    private const int MaxSearchLength = 100;

    private readonly AppDbContext _context;
    private readonly IFileService _fileService;

    public NgoAdminService(AppDbContext context, IFileService fileService)
    {
        _context = context;
        _fileService = fileService;
    }

    /// <inheritdoc />
    public async Task<AdminNgoListing> GetListingAsync(
        AdminNgoQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var search = Normalize(query.Search, MaxSearchLength);

        var totalNgoCount = await _context.Ngos.AsNoTracking().CountAsync(cancellationToken);

        var ngos = _context.Ngos.AsNoTracking();

        if (search is not null)
        {
            // SQL Server's default collation is case-insensitive, so one condition covers both cases.
            ngos = ngos.Where(ngo => ngo.Name.Contains(search));
        }

        ngos = query.Status switch
        {
            AdminNgoStatusFilter.Active => ngos.Where(ngo => ngo.IsActive),
            AdminNgoStatusFilter.Inactive => ngos.Where(ngo => !ngo.IsActive),
            _ => ngos
        };

        var totalCount = await ngos.CountAsync(cancellationToken);
        var totalPages = totalCount == 0
            ? 0
            : (int)Math.Ceiling(totalCount / (double)INgoAdminService.PageSize);
        var page = totalPages == 0 ? 1 : Math.Clamp(query.Page, 1, totalPages);

        // DESIGN 8.4's list columns: name, city, registration number, active causes, programmes, status.
        var items = await ngos
            .OrderBy(ngo => ngo.Name)
            .Skip((page - 1) * INgoAdminService.PageSize)
            .Take(INgoAdminService.PageSize)
            .Select(ngo => new AdminNgoRow(
                ngo.Id,
                ngo.Name,
                ngo.City,
                ngo.RegistrationNumber,
                ngo.LogoPath,
                ngo.Causes.Count(cause => cause.IsActive),
                ngo.Programs.Count(programme => programme.IsActive),
                ngo.IsActive))
            .ToListAsync(cancellationToken);

        return new AdminNgoListing(
            new PagedResult<AdminNgoRow>(items, page, INgoAdminService.PageSize, totalCount),
            search,
            query.Status,
            totalNgoCount);
    }

    /// <inheritdoc />
    public async Task<AdminNgoEditor?> GetForEditAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return null;
        }

        // No AsNoTracking problem here: the editor is a separate record, so the tracked entity is only
        // used by UpdateAsync.
        return await _context.Ngos
            .AsNoTracking()
            .Where(ngo => ngo.Id == id)
            .Select(ngo => new AdminNgoEditor(
                ngo.Id,
                ngo.Name,
                ngo.Description,
                ngo.LogoPath,
                ngo.CoverImagePath,
                ngo.ContactEmail,
                ngo.ContactPhone,
                ngo.Address,
                ngo.City,
                ngo.Province,
                ngo.RegistrationNumber,
                ngo.IsActive))
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<AdminNgoSaveResult> CreateAsync(
        AdminNgoInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        var logo = await SaveUploadAsync(input.Logo, cancellationToken);
        var cover = await SaveUploadAsync(input.Cover, cancellationToken);

        if (logo.Error is not null || cover.Error is not null)
        {
            // Nothing is written for a refused upload; remove any file the other field stored.
            RemoveUpload(logo.Path);
            RemoveUpload(cover.Path);
            return AdminNgoSaveResult.Refused(logo.Error, cover.Error);
        }

        var ngo = new NGO
        {
            Name = input.Name.Trim(),
            Description = input.Description.Trim(),
            ContactEmail = input.ContactEmail.Trim(),
            ContactPhone = input.ContactPhone.Trim(),
            Address = input.Address.Trim(),
            City = input.City.Trim(),
            Province = input.Province.Trim(),
            RegistrationNumber = Normalize(input.RegistrationNumber, 60),
            IsActive = input.IsActive,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        if (!input.RemoveLogo && logo.Path is not null)
        {
            ngo.LogoPath = logo.Path;
        }

        if (!input.RemoveCover && cover.Path is not null)
        {
            ngo.CoverImagePath = cover.Path;
        }

        _context.Ngos.Add(ngo);
        await _context.SaveChangesAsync(cancellationToken);

        return AdminNgoSaveResult.Saved(ngo.Id);
    }

    /// <inheritdoc />
    public async Task<AdminNgoSaveResult> UpdateAsync(
        int id,
        AdminNgoInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        var ngo = id <= 0
            ? null
            : await _context.Ngos.FirstOrDefaultAsync(found => found.Id == id, cancellationToken);

        if (ngo is null)
        {
            return AdminNgoSaveResult.Missing();
        }

        var logo = await SaveUploadAsync(input.Logo, cancellationToken);
        var cover = await SaveUploadAsync(input.Cover, cancellationToken);

        if (logo.Error is not null || cover.Error is not null)
        {
            RemoveUpload(logo.Path);
            RemoveUpload(cover.Path);
            return AdminNgoSaveResult.Refused(logo.Error, cover.Error);
        }

        var oldLogo = ngo.LogoPath;
        var oldCover = ngo.CoverImagePath;

        ngo.Name = input.Name.Trim();
        ngo.Description = input.Description.Trim();
        ngo.ContactEmail = input.ContactEmail.Trim();
        ngo.ContactPhone = input.ContactPhone.Trim();
        ngo.Address = input.Address.Trim();
        ngo.City = input.City.Trim();
        ngo.Province = input.Province.Trim();
        ngo.RegistrationNumber = Normalize(input.RegistrationNumber, 60);
        ngo.IsActive = input.IsActive;

        // Remove beats replace, so an Admin who ticks Remove and also picks a file gets what they asked.
        if (input.RemoveLogo)
        {
            ngo.LogoPath = null;
        }
        else if (logo.Path is not null)
        {
            ngo.LogoPath = logo.Path;
        }

        if (input.RemoveCover)
        {
            ngo.CoverImagePath = null;
        }
        else if (cover.Path is not null)
        {
            ngo.CoverImagePath = cover.Path;
        }

        await _context.SaveChangesAsync(cancellationToken);

        // The new path is stored first, so a failed write never leaves the record pointing at a deleted
        // file. Owner-supplied assets (/images/…) are refused by FileService and stay on disk.
        if (!string.Equals(oldLogo, ngo.LogoPath, StringComparison.Ordinal))
        {
            RemoveUpload(oldLogo);
        }

        if (!string.Equals(oldCover, ngo.CoverImagePath, StringComparison.Ordinal))
        {
            RemoveUpload(oldCover);
        }

        return AdminNgoSaveResult.Saved(ngo.Id);
    }

    /// <inheritdoc />
    public async Task<bool> SetActiveAsync(int id, bool isActive, CancellationToken cancellationToken = default)
    {
        var ngo = id <= 0
            ? null
            : await _context.Ngos.FirstOrDefaultAsync(found => found.Id == id, cancellationToken);

        if (ngo is null)
        {
            return false;
        }

        if (ngo.IsActive == isActive)
        {
            // A repeated submit is not an error and writes nothing.
            return true;
        }

        ngo.IsActive = isActive;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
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

        var result = await _fileService.SaveImageAsync(file, UploadFolder.Ngos, cancellationToken);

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
}
