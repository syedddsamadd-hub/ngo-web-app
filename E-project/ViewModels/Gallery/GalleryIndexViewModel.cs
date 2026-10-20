using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Gallery;

/// <summary>
/// The Gallery page (DESIGN 6.5): the carousel directly under the navbar, then the centred heading,
/// the story cards, the pagination, and no filter or search by design. The <c>h1</c> "Gallery" is
/// present but visually hidden because the carousel comes first; slide titles use <c>h2</c>.
/// </summary>
public sealed class GalleryIndexViewModel
{
    /// <summary>The flagged slides, up to six, newest first; empty hides the whole carousel.</summary>
    public required IReadOnlyList<GallerySlideModel> Slides { get; init; }

    /// <summary>The story cards for this page, newest first.</summary>
    public required IReadOnlyList<StoryCardModel> Stories { get; init; }

    /// <summary>The pagination control; <c>null</c> when there is a single page.</summary>
    public PaginationModel? Pagination { get; init; }

    /// <summary>Shown instead of the card grid when the gallery has no items at all.</summary>
    public EmptyStateModel? EmptyState { get; init; }

    public bool HasSlides => Slides.Count > 0;

    /// <summary>DESIGN 6.5: with one slide the arrows, dots, and Pause are hidden.</summary>
    public bool HasControls => Slides.Count > 1;

    public bool HasStories => Stories.Count > 0;
}

/// <summary>
/// One carousel slide (DESIGN 6.5). The title and description sit beside the image, so the image itself
/// is decorative and carries an empty alternative text.
/// </summary>
/// <param name="Id">The gallery item key.</param>
/// <param name="Title">The slide <c>h2</c>.</param>
/// <param name="ShortDescription">The slide's two-line description.</param>
/// <param name="ImagePath">The stored relative image path.</param>
/// <param name="NgoName">The NGO chip above the title.</param>
/// <param name="Url">The story destination.</param>
public sealed record GallerySlideModel(
    int Id,
    string Title,
    string ShortDescription,
    string ImagePath,
    string NgoName,
    string Url);
