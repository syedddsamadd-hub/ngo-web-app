using E_project.Data;
using E_project.Helpers;
using E_project.Models;
using E_project.Services.Files;
using E_project.Services.Gallery;
using Microsoft.EntityFrameworkCore;

namespace E_project.Services;

/// <summary>
/// The Admin Gallery module (DESIGN 8.8; TASKS P5-08). Reads and writes stay here: the page receives the
/// records from <c>Services/Gallery/AdminGalleryModels.cs</c> and never touches <c>AppDbContext</c>.
/// <para>
/// A gallery story belongs to one NGO and may name one of that NGO's programmes (ARCHITECTURE Section 28.4).
/// Gallery items carry no status flag, so the Admin list is filtered by NGO and by the carousel flag the
/// public Gallery reads. DESIGN 8.8 allows a permanent delete, so <see cref="DeleteAsync"/> removes the row
/// and its stored image; owner-supplied photos under <c>/images/</c> are refused by
/// <see cref="IFileService"/> and stay on disk.
/// </para>
/// </summary>
public sealed class AdminGalleryService : IAdminGalleryService
{
    /// <summary>The longest search term accepted from the query string (the listings' shared limit).</summary>
    private const int MaxSearchLength = 100;

    private readonly AppDbContext _context;
    private readonly IFileService _fileService;

    public AdminGalleryService(AppDbContext context, IFileService fileService)
    {
        _context = context;
        _fileService = fileService;
    }

    /// <inheritdoc />
    public async Task<AdminGalleryListing> GetListingAsync(
        AdminGalleryQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var search = Normalize(query.Search, MaxSearchLength);

        var totalItemCount = await _context.GalleryItems
            .AsNoTracking()
            .CountAsync(cancellationToken);

        var items = _context.GalleryItems.AsNoTracking();

        if (search is not null)
        {
            // SQL Server's default collation is case-insensitive, so one condition covers both cases.
            items = items.Where(item =>
                item.Title.Contains(search) ||
                item.Ngo.Name.Contains(search));
        }

        if (query.NgoId is int ngoId)
        {
            items = items.Where(item => item.NgoId == ngoId);
        }

        items = query.Carousel switch
        {
            AdminGalleryCarouselFilter.InCarousel => items.Where(item => item.ShowInCarousel),
            AdminGalleryCarouselFilter.NotInCarousel => items.Where(item => !item.ShowInCarousel),
            _ => items
        };

        var totalCount = await items.CountAsync(cancellationToken);
        var totalPages = totalCount == 0
            ? 0
            : (int)Math.Ceiling(totalCount / (double)IAdminGalleryService.PageSize);
        var page = totalPages == 0 ? 1 : Math.Clamp(query.Page, 1, totalPages);

        // The public Gallery's order (DESIGN 6.5, newest first): event date, then upload time, then key.
        var rows = await items
            .OrderByDescending(item => item.EventDate)
            .ThenByDescending(item => item.CreatedAtUtc)
            .ThenByDescending(item => item.Id)
            .Skip((page - 1) * IAdminGalleryService.PageSize)
            .Take(IAdminGalleryService.PageSize)
            .Select(item => new AdminGalleryRow(
                item.Id,
                item.Title,
                item.Ngo.Name,
                item.EventDate,
                item.ImagePath,
                item.ShowInCarousel))
            .ToListAsync(cancellationToken);

        return new AdminGalleryListing(
            new PagedResult<AdminGalleryRow>(rows, page, IAdminGalleryService.PageSize, totalCount),
            search,
            query.NgoId,
            query.Carousel,
            totalItemCount);
    }

    /// <inheritdoc />
    public async Task<AdminGalleryOptions> GetFormOptionsAsync(CancellationToken cancellationToken = default)
    {
        var ngos = await _context.Ngos
            .AsNoTracking()
            .OrderBy(ngo => ngo.Name)
            .Select(ngo => new AdminGalleryOption(ngo.Id, ngo.Name, ngo.IsActive))
            .ToListAsync(cancellationToken);

        var programs = await _context.Programs
            .AsNoTracking()
            .OrderBy(program => program.Name)
            .Select(program => new AdminGalleryProgramOption(
                program.Id,
                program.Name,
                program.NgoId,
                program.Ngo.Name,
                program.IsActive))
            .ToListAsync(cancellationToken);

        return new AdminGalleryOptions(ngos, programs);
    }

    /// <inheritdoc />
    public async Task<AdminGalleryEditor?> GetForEditAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return null;
        }

        return await _context.GalleryItems
            .AsNoTracking()
            .Where(item => item.Id == id)
            .Select(item => new AdminGalleryEditor(
                item.Id,
                item.Title,
                item.ShortDescription,
                item.DetailedDescription,
                item.NgoId,
                item.ProgramId,
                item.EventDate,
                item.Location,
                item.ImagePath,
                item.ShowInCarousel))
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<AdminGallerySaveResult> CreateAsync(
        AdminGalleryInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        var choices = await ValidateChoicesAsync(input.NgoId, input.ProgramId, cancellationToken);
        if (choices is not null)
        {
            return choices;
        }

        var image = await SaveUploadAsync(input.Image, cancellationToken);
        if (image.Error is not null)
        {
            return AdminGallerySaveResult.RefusedImage(image.Error);
        }

        var item = new GalleryItem
        {
            Title = input.Title.Trim(),
            ShortDescription = input.ShortDescription.Trim(),
            DetailedDescription = input.DetailedDescription.Trim(),
            NgoId = input.NgoId,
            ProgramId = input.ProgramId,
            EventDate = input.EventDate,
            Location = input.Location.Trim(),
            ShowInCarousel = input.ShowInCarousel,
            CreatedAtUtc = DateTimeOffset.UtcNow,

            // The column is required and the owner adds the photos later, so \"no image\" is an empty path
            // and the public views draw their placeholder.
            ImagePath = !input.RemoveImage && image.Path is not null ? image.Path : string.Empty
        };

        _context.GalleryItems.Add(item);
        await _context.SaveChangesAsync(cancellationToken);

        return AdminGallerySaveResult.Saved(item.Id);
    }

    /// <inheritdoc />
    public async Task<AdminGallerySaveResult> UpdateAsync(
        int id,
        AdminGalleryInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        var item = id <= 0
            ? null
            : await _context.GalleryItems.FirstOrDefaultAsync(found => found.Id == id, cancellationToken);

        if (item is null)
        {
            return AdminGallerySaveResult.Missing();
        }

        var choices = await ValidateChoicesAsync(input.NgoId, input.ProgramId, cancellationToken);
        if (choices is not null)
        {
            return choices;
        }

        var image = await SaveUploadAsync(input.Image, cancellationToken);
        if (image.Error is not null)
        {
            return AdminGallerySaveResult.RefusedImage(image.Error);
        }

        var oldImage = item.ImagePath;

        item.Title = input.Title.Trim();
        item.ShortDescription = input.ShortDescription.Trim();
        item.DetailedDescription = input.DetailedDescription.Trim();
        item.NgoId = input.NgoId;
        item.ProgramId = input.ProgramId;
        item.EventDate = input.EventDate;
        item.Location = input.Location.Trim();
        item.ShowInCarousel = input.ShowInCarousel;

        // Remove beats replace, so an Admin who ticks Remove and also picks a file gets what they asked.
        if (input.RemoveImage)
        {
            item.ImagePath = string.Empty;
        }
        else if (image.Path is not null)
        {
            item.ImagePath = image.Path;
        }

        await _context.SaveChangesAsync(cancellationToken);

        // The new path is stored first, so a failed write never leaves the record pointing at a deleted
        // file. Owner-supplied assets (/images/...) are refused by FileService and stay on disk.
        if (!string.Equals(oldImage, item.ImagePath, StringComparison.Ordinal))
        {
            RemoveUpload(oldImage);
        }

        return AdminGallerySaveResult.Saved(item.Id);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = id <= 0
            ? null
            : await _context.GalleryItems.FirstOrDefaultAsync(found => found.Id == id, cancellationToken);

        if (item is null)
        {
            return false;
        }

        var image = item.ImagePath;

        _context.GalleryItems.Remove(item);
        await _context.SaveChangesAsync(cancellationToken);

        // The row is gone first; a refused delete only leaves an unused file, never a row without its photo
        // (RULES Section 14).
        RemoveUpload(image);
        return true;
    }

    /// <summary>
    /// Confirms the NGO exists and, when a programme is chosen, that the programme exists and belongs to
    /// that NGO - a story must never show another NGO's programme on the public page (DESIGN 6.5).
    /// </summary>
    private async Task<AdminGallerySaveResult?> ValidateChoicesAsync(
        int ngoId,
        int? programId,
        CancellationToken cancellationToken)
    {
        var ngoExists = ngoId > 0 && await _context.Ngos
            .AsNoTracking()
            .AnyAsync(ngo => ngo.Id == ngoId, cancellationToken);

        if (!ngoExists)
        {
            return AdminGallerySaveResult.RefusedChoices(
                unknownNgo: true,
                unknownProgram: false,
                programMismatch: false);
        }

        if (programId is not int chosenProgram)
        {
            return null;
        }

        var program = await _context.Programs
            .AsNoTracking()
            .Where(found => found.Id == chosenProgram)
            .Select(found => new { found.NgoId })
            .FirstOrDefaultAsync(cancellationToken);

        if (program is null)
        {
            return AdminGallerySaveResult.RefusedChoices(
                unknownNgo: false,
                unknownProgram: true,
                programMismatch: false);
        }

        return program.NgoId == ngoId
            ? null
            : AdminGallerySaveResult.RefusedChoices(
                unknownNgo: false,
                unknownProgram: false,
                programMismatch: true);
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

        var result = await _fileService.SaveImageAsync(file, UploadFolder.Gallery, cancellationToken);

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
