using E_project.Data;
using E_project.Helpers;
using E_project.Models;
using E_project.Services.Gallery;
using Microsoft.EntityFrameworkCore;

namespace E_project.Services;

/// <summary>
/// Public gallery queries (DESIGN 6.5; ARCHITECTURE Sections 27 and 28.4). Every list is ordered newest
/// first by event date, then by upload time, then by key, so the carousel, the cards, and the previous
/// and next links always agree on one order. Only the Admin creates gallery items, so no active flag
/// exists to filter on.
/// </summary>
public sealed class GalleryService : IGalleryService
{
    private readonly AppDbContext _context;

    public GalleryService(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<GalleryIndex> GetIndexAsync(int page, CancellationToken cancellationToken = default)
    {
        var slides = await NewestFirst(_context.GalleryItems.AsNoTracking())
            .Where(item => item.ShowInCarousel)
            .Take(IGalleryService.SlideCount)
            .Select(item => new GallerySlide(
                item.Id,
                item.Title,
                item.ShortDescription,
                item.ImagePath,
                item.Ngo.Name))
            .ToListAsync(cancellationToken);

        var ordered = NewestFirst(_context.GalleryItems.AsNoTracking());
        var totalCount = await ordered.CountAsync(cancellationToken);
        var totalPages = totalCount == 0
            ? 0
            : (int)Math.Ceiling(totalCount / (double)IGalleryService.PageSize);
        var pageNumber = totalPages == 0 ? 1 : Math.Clamp(page, 1, totalPages);

        var stories = await ordered
            .Skip((pageNumber - 1) * IGalleryService.PageSize)
            .Take(IGalleryService.PageSize)
            .Select(item => new GalleryStory(
                item.Id,
                item.Title,
                item.ShortDescription,
                item.ImagePath,
                item.Ngo.Name,
                item.EventDate))
            .ToListAsync(cancellationToken);

        return new GalleryIndex(
            slides,
            new PagedResult<GalleryStory>(
                stories,
                pageNumber,
                IGalleryService.PageSize,
                totalCount));
    }

    /// <inheritdoc />
    public async Task<GalleryStoryDetails?> GetDetailsAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return null;
        }

        var story = await _context.GalleryItems
            .AsNoTracking()
            .Where(item => item.Id == id)
            .Select(item => new
            {
                item.Id,
                item.Title,
                item.ShortDescription,
                item.DetailedDescription,
                item.ImagePath,
                item.NgoId,
                NgoName = item.Ngo.Name,
                ProgramName = item.Program != null ? item.Program.Name : null,
                item.EventDate,
                item.Location
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (story is null)
        {
            return null;
        }

        // Previous and next follow the one newest-first order the cards use: previous is the story
        // above (newer), next is the story below (older). The list is one narrow projection, so this
        // stays a single query without an N+1.
        var order = await NewestFirst(_context.GalleryItems.AsNoTracking())
            .Select(item => new { item.Id, item.Title })
            .ToListAsync(cancellationToken);

        var position = order.FindIndex(item => item.Id == id);

        GalleryStoryNeighbour? previous = position > 0
            ? new GalleryStoryNeighbour(order[position - 1].Id, order[position - 1].Title)
            : null;

        GalleryStoryNeighbour? next = position >= 0 && position < order.Count - 1
            ? new GalleryStoryNeighbour(order[position + 1].Id, order[position + 1].Title)
            : null;

        var moreStories = await NewestFirst(_context.GalleryItems.AsNoTracking())
            .Where(item => item.NgoId == story.NgoId && item.Id != id)
            .Take(IGalleryService.MoreStoriesCount)
            .Select(item => new GalleryStory(
                item.Id,
                item.Title,
                item.ShortDescription,
                item.ImagePath,
                item.Ngo.Name,
                item.EventDate))
            .ToListAsync(cancellationToken);

        return new GalleryStoryDetails(
            story.Id,
            story.Title,
            story.ShortDescription,
            story.DetailedDescription,
            story.ImagePath,
            story.NgoId,
            story.NgoName,
            story.ProgramName,
            story.EventDate,
            story.Location,
            previous,
            next,
            moreStories);
    }

    /// <summary>
    /// The one public order (DESIGN 6.5 "newest first"): event date, then upload time, then key, all
    /// descending, so equal dates still have a stable order.
    /// </summary>
    private static IQueryable<GalleryItem> NewestFirst(IQueryable<GalleryItem> items) =>
        items
            .OrderByDescending(item => item.EventDate)
            .ThenByDescending(item => item.CreatedAtUtc)
            .ThenByDescending(item => item.Id);
}
