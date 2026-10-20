using E_project.Services.Gallery;

namespace E_project.Services;

/// <summary>
/// Public gallery queries (DESIGN 6.5; ARCHITECTURE Sections 27 and 28.4). There is no filter or search
/// on the gallery by design; the service only assembles the carousel, the paged story list, and one
/// story with its neighbours. Gallery content is entered by the Admin only (PRD Section 11).
/// </summary>
public interface IGalleryService
{
    /// <summary>DESIGN 6.5: nine story cards per page (ARCHITECTURE Section 29).</summary>
    const int PageSize = 9;

    /// <summary>DESIGN 6.5: the carousel shows the flagged items, up to six.</summary>
    const int SlideCount = 6;

    /// <summary>DESIGN 6.5: up to three more stories from the same NGO.</summary>
    const int MoreStoriesCount = 3;

    /// <summary>
    /// The flagged carousel slides and the requested page of story cards, both newest first. The page is
    /// clamped to the real range, and an out-of-range request returns the last page.
    /// </summary>
    Task<GalleryIndex> GetIndexAsync(int page, CancellationToken cancellationToken = default);

    /// <summary>
    /// One story with its image, paragraphs, facts, neighbouring stories, and more from the same NGO, or
    /// <c>null</c> when it does not exist.
    /// </summary>
    Task<GalleryStoryDetails?> GetDetailsAsync(int id, CancellationToken cancellationToken = default);
}
