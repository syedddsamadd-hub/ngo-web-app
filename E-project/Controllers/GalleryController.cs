using System.Globalization;
using E_project.Services;
using E_project.ViewModels.Gallery;
using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Controllers;

/// <summary>
/// The public Gallery (DESIGN 6.5; ARCHITECTURE Sections 27 and 28.4): the flagged carousel, the paged
/// story cards (nine per page, newest first), and one story with its neighbours and more from the same
/// NGO. There is no filter or search by design, and gallery content is Admin-entered only.
/// </summary>
public class GalleryController : Controller
{
    private readonly IGalleryService _galleryService;

    public GalleryController(IGalleryService galleryService)
    {
        _galleryService = galleryService;
    }

    /// <summary>
    /// The Gallery page with the carousel directly under the navbar and the story cards below it
    /// (DESIGN 6.5). Its one <c>h1</c> is visually hidden because the carousel comes first.
    /// </summary>
    [HttpGet]
    [Route("Gallery")]
    public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationToken = default)
    {
        var index = await _galleryService.GetIndexAsync(page, cancellationToken);

        string StoryUrl(int id) => Url.Action(nameof(Details), "Gallery", new { id })
            ?? $"/Gallery/Details/{id}";

        var slides = index.Slides
            .Select(slide => new GallerySlideModel(
                slide.Id,
                slide.Title,
                slide.ShortDescription,
                slide.ImagePath,
                slide.NgoName,
                StoryUrl(slide.Id)))
            .ToList();

        var stories = index.Stories.Items
            .Select(story => new StoryCardModel(
                Title: story.Title,
                Url: StoryUrl(story.Id),
                ImageUrl: story.ImagePath,
                ImageAlt: null,
                NgoName: story.NgoName,
                MonthYear: FormatMonthYear(story.EventDate),
                Description: story.ShortDescription))
            .ToList();

        var viewModel = new GalleryIndexViewModel
        {
            Slides = slides,
            Stories = stories,
            Pagination = index.Stories.TotalPages > 1
                ? new PaginationModel(
                    index.Stories.Page,
                    index.Stories.TotalPages,
                    pageNumber => Url.Action(nameof(Index), "Gallery", new { page = pageNumber })
                        ?? $"/Gallery?page={pageNumber}")
                : null,
            // No wording for an empty gallery is approved; the placeholder is recorded in TASKS
            // Section 4, like the earlier listing empty states.
            EmptyState = index.Stories.TotalCount == 0
                ? new EmptyStateModel(
                    "No stories yet",
                    "Photos and stories from our partner NGOs will appear here once they are added.")
                : null
        };

        return View(viewModel);
    }

    /// <summary>
    /// One story (DESIGN 6.5): the large image, the paragraphs, the facts panel, the previous and next
    /// story links, and more from the same NGO. A missing or invalid link shows the page's own
    /// "This story could not be found" state with HTTP 404.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken = default)
    {
        var story = await _galleryService.GetDetailsAsync(id, cancellationToken);

        if (story is null)
        {
            Response.StatusCode = StatusCodes.Status404NotFound;
            return View("NotFound");
        }

        string StoryUrl(int storyId) => Url.Action(nameof(Details), "Gallery", new { id = storyId })
            ?? $"/Gallery/Details/{storyId}";

        var moreStories = story.MoreStories
            .Select(item => new StoryCardModel(
                Title: item.Title,
                Url: StoryUrl(item.Id),
                ImageUrl: item.ImagePath,
                ImageAlt: null,
                NgoName: item.NgoName,
                MonthYear: FormatMonthYear(item.EventDate),
                Description: item.ShortDescription))
            .ToList();

        var viewModel = new GalleryDetailsViewModel
        {
            StoryId = story.Id,
            Title = story.Title,
            ShortDescription = story.ShortDescription,
            DetailedDescription = story.DetailedDescription,
            ImageUrl = story.ImagePath,
            NgoName = story.NgoName,
            NgoUrl = Url.Action("Details", "Ngo", new { id = story.NgoId })
                ?? $"/Ngo/Details/{story.NgoId}",
            ProgramName = story.ProgramName,
            MonthYear = FormatMonthYear(story.EventDate),
            MetaLine = $"{FormatMonthYear(story.EventDate)} - {story.Location}",
            Location = story.Location,
            Previous = story.Previous is { } previous
                ? new GalleryStoryLinkModel(previous.Id, previous.Title, StoryUrl(previous.Id))
                : null,
            Next = story.Next is { } next
                ? new GalleryStoryLinkModel(next.Id, next.Title, StoryUrl(next.Id))
                : null,
            MoreStories = moreStories,
            BackUrl = Url.Action(nameof(Index), "Gallery") ?? "/Gallery"
        };

        return View(viewModel);
    }

    /// <summary>
    /// The approved month-and-year display for an event date ("September 2026", DESIGN 6.5), formatted
    /// with the invariant culture so it reads identically on every host.
    /// </summary>
    private static string FormatMonthYear(DateOnly value) =>
        value.ToString("MMMM yyyy", CultureInfo.InvariantCulture);
}
