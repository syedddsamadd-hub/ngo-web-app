using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Gallery;

/// <summary>
/// The Gallery detail page (DESIGN 6.5): the large image on the left (sticky on desktop), the story and
/// its facts on the right, the previous and next story links, and up to three more stories from the
/// same NGO. Every URL is built by the controller from routing.
/// </summary>
public sealed class GalleryDetailsViewModel
{
    /// <summary>The gallery item key.</summary>
    public required int StoryId { get; init; }

    /// <summary>The story title, rendered as the page <c>h1</c>.</summary>
    public required string Title { get; init; }

    /// <summary>The card text, also the second part of the image's alternative text.</summary>
    public required string ShortDescription { get; init; }

    /// <summary>The detailed description, one paragraph per non-empty line (DESIGN 6.5).</summary>
    public required string DetailedDescription { get; init; }

    /// <summary>The paragraphs of <see cref="DetailedDescription"/>, trimmed and without blanks.</summary>
    public IReadOnlyList<string> Paragraphs => DetailedDescription
        .Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

    public string? ImageUrl { get; init; }

    /// <summary>
    /// The approved meaningful alternative text: the title plus the short description of what the photo
    /// shows (DESIGN 6.5).
    /// </summary>
    public string ImageAlt => string.IsNullOrWhiteSpace(ShortDescription)
        ? Title
        : $"{Title}. {ShortDescription}";

    public required string NgoName { get; init; }

    /// <summary>The NGO details destination, built by the controller (TASKS P3-05).</summary>
    public required string NgoUrl { get; init; }

    /// <summary>The related programme, or <c>null</c> when the item is not linked to one.</summary>
    public string? ProgramName { get; init; }

    /// <summary>The month and year of the event (DESIGN 6.5).</summary>
    public required string MonthYear { get; init; }

    /// <summary>The month, year, and place shown in the meta row.</summary>
    public required string MetaLine { get; init; }

    public required string Location { get; init; }

    /// <summary>The newer neighbouring story, or <c>null</c> when this is the newest.</summary>
    public GalleryStoryLinkModel? Previous { get; init; }

    /// <summary>The older neighbouring story, or <c>null</c> when this is the oldest.</summary>
    public GalleryStoryLinkModel? Next { get; init; }

    public required IReadOnlyList<StoryCardModel> MoreStories { get; init; }

    /// <summary>The Gallery page ("Back to gallery").</summary>
    public required string BackUrl { get; init; }

    /// <summary>The facts panel shows the Programme row only when a programme is linked.</summary>
    public bool HasProgramme => !string.IsNullOrWhiteSpace(ProgramName);

    public bool HasImage => !string.IsNullOrWhiteSpace(ImageUrl);

    public bool HasParagraphs => Paragraphs.Count > 0;

    public bool HasMoreStories => MoreStories.Count > 0;

    public bool HasNeighbours => Previous is not null || Next is not null;
}

/// <summary>
/// One neighbouring story link (DESIGN 6.5): the arrow label plus the neighbouring title and its
/// destination. Only rendered when the neighbour exists.
/// </summary>
/// <param name="Id">The neighbour's key.</param>
/// <param name="Title">The neighbour's title, shown beside the arrow.</param>
/// <param name="Url">The neighbour's story page.</param>
public sealed record GalleryStoryLinkModel(int Id, string Title, string Url);
