using E_project.Helpers;

namespace E_project.Services.Gallery;

/// <summary>
/// One carousel slide (DESIGN 6.5): a flagged gallery item with the NGO chip, the title, the short
/// description, the image, and its story destination. The service returns at most six, newest first.
/// </summary>
/// <param name="Id">The gallery item key, used to build the story link.</param>
/// <param name="Title">The slide heading.</param>
/// <param name="ShortDescription">The slide's one or two lines.</param>
/// <param name="ImagePath">The stored relative image path.</param>
/// <param name="NgoName">The NGO chip above the title.</param>
public sealed record GallerySlide(
    int Id,
    string Title,
    string ShortDescription,
    string ImagePath,
    string NgoName);

/// <summary>
/// One story card (DESIGN 6.5): image, NGO name, month and year, title, and short description, newest
/// first. The whole card links to <see cref="GalleryStoryDetails"/>.
/// </summary>
/// <param name="Id">The gallery item key, used to build the story link.</param>
/// <param name="Title">The card heading.</param>
/// <param name="ShortDescription">The card's clamped description.</param>
/// <param name="ImagePath">The stored relative image path.</param>
/// <param name="NgoName">The NGO chip in the meta row.</param>
/// <param name="EventDate">Shown as the month and year.</param>
public sealed record GalleryStory(
    int Id,
    string Title,
    string ShortDescription,
    string ImagePath,
    string NgoName,
    DateOnly EventDate);

/// <summary>One neighbouring story link (DESIGN 6.5: "Previous story" / "Next story" with its title).</summary>
/// <param name="Id">The neighbouring gallery item key.</param>
/// <param name="Title">The neighbouring title shown beside the arrow.</param>
public sealed record GalleryStoryNeighbour(int Id, string Title);

/// <summary>
/// The Gallery page (DESIGN 6.5): the flagged carousel slides and the requested page of story cards.
/// The carousel is empty when no item is flagged, and the page then hides it entirely.
/// </summary>
/// <param name="Slides">Up to six flagged items, newest first.</param>
/// <param name="Stories">The requested page of all items, newest first.</param>
public sealed record GalleryIndex(
    IReadOnlyList<GallerySlide> Slides,
    PagedResult<GalleryStory> Stories);

/// <summary>
/// One gallery story for its detail page (DESIGN 6.5): the large image, the paragraphs, the facts
/// panel, the neighbouring stories, and up to three more stories from the same NGO.
/// </summary>
/// <param name="Id">The gallery item key.</param>
/// <param name="Title">The story title, rendered as the page <c>h1</c>.</param>
/// <param name="ShortDescription">The card text, also used in the image's alternative text.</param>
/// <param name="DetailedDescription">Plain text; paragraphs are separated by line breaks.</param>
/// <param name="ImagePath">The stored relative image path.</param>
/// <param name="NgoId">The NGO key, used to build the View NGO link.</param>
/// <param name="NgoName">The NGO name chip.</param>
/// <param name="ProgramName">The related programme's name, or <c>null</c> when none is linked.</param>
/// <param name="EventDate">Shown as the month and year.</param>
/// <param name="Location">Where the story happened.</param>
/// <param name="Previous">The newer neighbouring story, or <c>null</c> when this is the newest.</param>
/// <param name="Next">The older neighbouring story, or <c>null</c> when this is the oldest.</param>
/// <param name="MoreStories">Up to three other stories from the same NGO, newest first.</param>
public sealed record GalleryStoryDetails(
    int Id,
    string Title,
    string ShortDescription,
    string DetailedDescription,
    string ImagePath,
    int NgoId,
    string NgoName,
    string? ProgramName,
    DateOnly EventDate,
    string Location,
    GalleryStoryNeighbour? Previous,
    GalleryStoryNeighbour? Next,
    IReadOnlyList<GalleryStory> MoreStories);
