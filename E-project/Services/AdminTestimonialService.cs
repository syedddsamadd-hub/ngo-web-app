using E_project.Data;
using E_project.Helpers;
using E_project.Models;
using E_project.Services.Testimonials;
using Microsoft.EntityFrameworkCore;

namespace E_project.Services;

/// <summary>
/// The Admin Testimonials module (DESIGN 8.16; TASKS P5-12). Reads and writes stay here: the page receives
/// the records from <c>Services/Testimonials/AdminTestimonialModels.cs</c> and never touches
/// <c>AppDbContext</c>.
/// <para>
/// Testimonials arrive from visitors through the Contact page and are stored hidden
/// (<c>TestimonialSubmissionService</c>). The Admin only shows or hides them here, and Home shows the shown
/// ones in <see cref="Testimonial.DisplayOrder"/>. DESIGN 8.16 is the one Admin content module that allows
/// a permanent delete, so <see cref="DeleteAsync"/> removes the row and its stored avatar; owner-supplied
/// avatars under <c>/images/</c> are refused by <see cref="IFileService"/> and stay on disk.
/// </para>
/// </summary>
public sealed class AdminTestimonialService : IAdminTestimonialService
{
    /// <summary>The longest search term accepted from the query string (the listings' shared limit).</summary>
    private const int MaxSearchLength = 100;

    private readonly AppDbContext _context;
    private readonly IFileService _fileService;

    public AdminTestimonialService(AppDbContext context, IFileService fileService)
    {
        _context = context;
        _fileService = fileService;
    }

    /// <inheritdoc />
    public async Task<AdminTestimonialListing> GetListingAsync(
        AdminTestimonialQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var search = Normalize(query.Search, MaxSearchLength);

        var totalTestimonialCount = await _context.Testimonials
            .AsNoTracking()
            .CountAsync(cancellationToken);

        var testimonials = _context.Testimonials.AsNoTracking();

        if (search is not null)
        {
            // SQL Server's default collation is case-insensitive, so one condition covers both cases.
            testimonials = testimonials.Where(testimonial =>
                testimonial.AuthorName.Contains(search) ||
                testimonial.RoleOrOrganization.Contains(search));
        }

        testimonials = query.Status switch
        {
            AdminTestimonialStatusFilter.Active => testimonials.Where(testimonial => testimonial.IsActive),
            AdminTestimonialStatusFilter.Inactive => testimonials.Where(testimonial => !testimonial.IsActive),
            _ => testimonials
        };

        var totalCount = await testimonials.CountAsync(cancellationToken);
        var totalPages = totalCount == 0
            ? 0
            : (int)Math.Ceiling(totalCount / (double)IAdminTestimonialService.PageSize);
        var page = totalPages == 0 ? 1 : Math.Clamp(query.Page, 1, totalPages);

        // DESIGN 8.16's list columns: avatar, author, organization, order, status.
        var items = await testimonials
            .OrderBy(testimonial => testimonial.DisplayOrder)
            .ThenBy(testimonial => testimonial.AuthorName)
            .Skip((page - 1) * IAdminTestimonialService.PageSize)
            .Take(IAdminTestimonialService.PageSize)
            .Select(testimonial => new AdminTestimonialRow(
                testimonial.Id,
                testimonial.AuthorName,
                testimonial.RoleOrOrganization,
                testimonial.Quote,
                testimonial.AvatarPath,
                testimonial.DisplayOrder,
                testimonial.IsActive))
            .ToListAsync(cancellationToken);

        return new AdminTestimonialListing(
            new PagedResult<AdminTestimonialRow>(items, page, IAdminTestimonialService.PageSize, totalCount),
            search,
            query.Status,
            totalTestimonialCount);
    }

    /// <inheritdoc />
    public async Task<bool> SetActiveAsync(
        int id,
        bool isActive,
        CancellationToken cancellationToken = default)
    {
        var testimonial = id <= 0
            ? null
            : await _context.Testimonials.FirstOrDefaultAsync(found => found.Id == id, cancellationToken);

        if (testimonial is null)
        {
            return false;
        }

        // A repeated POST is idempotent: the same state writes nothing and still succeeds.
        if (testimonial.IsActive != isActive)
        {
            if (isActive)
            {
                // Home shows a fixed number of testimonials in display order, so a newly approved one is
                // moved to the front: showing it must put it on the site, not leave it behind the ones
                // that were already there.
                var firstOrder = await _context.Testimonials
                    .Where(other => other.Id != testimonial.Id)
                    .MinAsync(other => (int?)other.DisplayOrder, cancellationToken);

                testimonial.DisplayOrder = (firstOrder ?? 1) - 1;
            }

            testimonial.IsActive = isActive;
            await _context.SaveChangesAsync(cancellationToken);
        }

        return true;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var testimonial = id <= 0
            ? null
            : await _context.Testimonials.FirstOrDefaultAsync(found => found.Id == id, cancellationToken);

        if (testimonial is null)
        {
            return false;
        }

        var avatar = testimonial.AvatarPath;

        _context.Testimonials.Remove(testimonial);
        await _context.SaveChangesAsync(cancellationToken);

        // The row is gone first; a refused delete only leaves an unused file, never a row without its
        // avatar (RULES Section 14).
        RemoveUpload(avatar);
        return true;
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
