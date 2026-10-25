using E_project.Data;
using E_project.Helpers;
using E_project.Models;
using E_project.Services.Files;
using E_project.Services.Partners;
using Microsoft.EntityFrameworkCore;

namespace E_project.Services;

/// <summary>
/// The Admin Partners module (DESIGN 8.7; TASKS P5-07). Reads and writes stay here: the page receives the
/// records from <c>Services/Partners/AdminPartnerModels.cs</c> and never touches <c>AppDbContext</c>.
/// <para>
/// DESIGN 8.7 allows a partner to be deleted permanently, so <see cref="DeleteAsync"/> removes the row and
/// then its stored logo; owner-supplied logos under <c>/images/</c> are refused by <see cref="IFileService"/>
/// and stay on disk. A website is stored only when it is an absolute http or https address, so a bad value
/// can never become a link on the public page (ARCHITECTURE Section 30).
/// </para>
/// </summary>
public sealed class AdminPartnerService : IAdminPartnerService
{
    /// <summary>The longest search term accepted from the query string (the listings' shared limit).</summary>
    private const int MaxSearchLength = 100;

    private readonly AppDbContext _context;
    private readonly IFileService _fileService;

    public AdminPartnerService(AppDbContext context, IFileService fileService)
    {
        _context = context;
        _fileService = fileService;
    }

    /// <inheritdoc />
    public async Task<AdminPartnerListing> GetListingAsync(
        AdminPartnerQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var search = Normalize(query.Search, MaxSearchLength);

        var totalPartnerCount = await _context.Partners.AsNoTracking().CountAsync(cancellationToken);

        var partners = _context.Partners.AsNoTracking();

        if (search is not null)
        {
            // SQL Server's default collation is case-insensitive, so one condition covers both cases.
            partners = partners.Where(partner => partner.Name.Contains(search));
        }

        partners = query.Status switch
        {
            AdminPartnerStatusFilter.Active => partners.Where(partner => partner.IsActive),
            AdminPartnerStatusFilter.Inactive => partners.Where(partner => !partner.IsActive),
            _ => partners
        };

        var totalCount = await partners.CountAsync(cancellationToken);
        var totalPages = totalCount == 0
            ? 0
            : (int)Math.Ceiling(totalCount / (double)IAdminPartnerService.PageSize);
        var page = totalPages == 0 ? 1 : Math.Clamp(query.Page, 1, totalPages);

        // DESIGN 8.7's list columns: logo, name, partnership type, website, status.
        var items = await partners
            .OrderBy(partner => partner.Name)
            .Skip((page - 1) * IAdminPartnerService.PageSize)
            .Take(IAdminPartnerService.PageSize)
            .Select(partner => new AdminPartnerRow(
                partner.Id,
                partner.Name,
                partner.PartnershipType,
                partner.WebsiteUrl,
                partner.Description,
                string.IsNullOrWhiteSpace(partner.LogoPath) ? null : partner.LogoPath,
                partner.IsActive))
            .ToListAsync(cancellationToken);

        return new AdminPartnerListing(
            new PagedResult<AdminPartnerRow>(items, page, IAdminPartnerService.PageSize, totalCount),
            search,
            query.Status,
            totalPartnerCount);
    }

    /// <inheritdoc />
    public async Task<AdminPartnerEditor?> GetForEditAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return null;
        }

        return await _context.Partners
            .AsNoTracking()
            .Where(partner => partner.Id == id)
            .Select(partner => new AdminPartnerEditor(
                partner.Id,
                partner.Name,
                partner.PartnershipType,
                partner.WebsiteUrl,
                partner.Description,
                string.IsNullOrWhiteSpace(partner.LogoPath) ? null : partner.LogoPath,
                partner.IsActive))
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<AdminPartnerSaveResult> CreateAsync(
        AdminPartnerInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        var website = NormalizeWebsite(input.WebsiteUrl);
        if (website.Invalid)
        {
            return AdminPartnerSaveResult.BadWebsite();
        }

        var logo = await SaveUploadAsync(input.Logo, cancellationToken);
        if (logo.Error is not null)
        {
            return AdminPartnerSaveResult.Refused(logo.Error);
        }

        var partner = new Partner
        {
            Name = input.Name.Trim(),
            PartnershipType = input.PartnershipType.Trim(),
            WebsiteUrl = website.Value,
            Description = input.Description.Trim(),
            IsActive = input.IsActive,
            LogoPath = string.Empty,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        if (!input.RemoveLogo && logo.Path is not null)
        {
            partner.LogoPath = logo.Path;
        }

        _context.Partners.Add(partner);
        await _context.SaveChangesAsync(cancellationToken);

        return AdminPartnerSaveResult.Saved(partner.Id);
    }

    /// <inheritdoc />
    public async Task<AdminPartnerSaveResult> UpdateAsync(
        int id,
        AdminPartnerInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        var partner = id <= 0
            ? null
            : await _context.Partners.FirstOrDefaultAsync(found => found.Id == id, cancellationToken);

        if (partner is null)
        {
            return AdminPartnerSaveResult.Missing();
        }

        var website = NormalizeWebsite(input.WebsiteUrl);
        if (website.Invalid)
        {
            return AdminPartnerSaveResult.BadWebsite();
        }

        var logo = await SaveUploadAsync(input.Logo, cancellationToken);
        if (logo.Error is not null)
        {
            return AdminPartnerSaveResult.Refused(logo.Error);
        }

        var oldLogo = partner.LogoPath;

        partner.Name = input.Name.Trim();
        partner.PartnershipType = input.PartnershipType.Trim();
        partner.WebsiteUrl = website.Value;
        partner.Description = input.Description.Trim();
        partner.IsActive = input.IsActive;

        // Remove beats replace, so an Admin who ticks Remove and also picks a file gets what they asked.
        if (input.RemoveLogo)
        {
            partner.LogoPath = string.Empty;
        }
        else if (logo.Path is not null)
        {
            partner.LogoPath = logo.Path;
        }

        await _context.SaveChangesAsync(cancellationToken);

        // The new path is stored first, so a failed write never leaves the record pointing at a deleted
        // file. Owner-supplied assets (/images/…) are refused by FileService and stay on disk.
        if (!string.Equals(oldLogo, partner.LogoPath, StringComparison.Ordinal))
        {
            RemoveUpload(oldLogo);
        }

        return AdminPartnerSaveResult.Saved(partner.Id);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var partner = id <= 0
            ? null
            : await _context.Partners.FirstOrDefaultAsync(found => found.Id == id, cancellationToken);

        if (partner is null)
        {
            return false;
        }

        var logo = partner.LogoPath;

        _context.Partners.Remove(partner);
        await _context.SaveChangesAsync(cancellationToken);

        // The row is gone first; a refused delete only leaves an unused file, never a row without its logo
        // (RULES Section 14).
        RemoveUpload(logo);
        return true;
    }

    /// <summary>
    /// Trims the website and accepts it only when it is an absolute http or https address, the rule the
    /// public card applies before rendering a link (DESIGN 6.14; ARCHITECTURE Section 30).
    /// </summary>
    private static (string? Value, bool Invalid) NormalizeWebsite(string? websiteUrl)
    {
        if (string.IsNullOrWhiteSpace(websiteUrl))
        {
            return (null, false);
        }

        var trimmed = websiteUrl.Trim();

        var valid = Uri.TryCreate(trimmed, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            && trimmed.Length <= 260;

        return valid ? (trimmed, false) : (null, true);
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

        var result = await _fileService.SaveImageAsync(file, UploadFolder.Partners, cancellationToken);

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
