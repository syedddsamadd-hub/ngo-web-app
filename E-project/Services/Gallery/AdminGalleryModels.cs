using E_project.Helpers;
using Microsoft.AspNetCore.Http;

namespace E_project.Services.Gallery;

/// <summary>
/// The carousel filter of the Admin Gallery list (DESIGN 8.3 and 8.8). Gallery items have no status flag,
/// so the carousel flag is the one module-specific filter the Admin can narrow on.
/// </summary>
public enum AdminGalleryCarouselFilter
{
    /// <summary>Every story, flagged for the carousel or not.</summary>
    All,

    /// <summary>Only the stories the Gallery carousel shows.</summary>
    InCarousel,

    /// <summary>Only the stories that appear as cards but never in the carousel.</summary>
    NotInCarousel
}

/// <summary>The list query of the Admin Gallery page (DESIGN 8.3 and 8.8).</summary>
/// <param name="Search">The title-or-NGO search text, or <c>null</c>.</param>
/// <param name="NgoId">The chosen NGO, or <c>null</c> for every NGO.</param>
/// <param name="Carousel">The resolved carousel filter.</param>
/// <param name="Page">The requested page, one-based.</param>
public sealed record AdminGalleryQuery(
    string? Search,
    int? NgoId,
    AdminGalleryCarouselFilter Carousel,
    int Page);

/// <summary>
/// One row of the Admin Gallery list (DESIGN 8.8): image, title, NGO, and date, plus the carousel flag the
/// form edits.
/// </summary>
/// <param name="Id">The gallery item key, used to build the edit and delete actions.</param>
/// <param name="Title">The story title.</param>
/// <param name="NgoName">The NGO that owns the story.</param>
/// <param name="EventDate">The day the story happened; the public pages show its month and year.</param>
/// <param name="ImagePath">The stored image path, or an empty string while the owner adds the photo.</param>
/// <param name="ShowInCarousel">Whether the Gallery carousel includes the story.</param>
public sealed record AdminGalleryRow(
    int Id,
    string Title,
    string NgoName,
    DateOnly EventDate,
    string ImagePath,
    bool ShowInCarousel);

/// <summary>The Admin Gallery list: the requested page and the filters it was produced from.</summary>
/// <param name="Page">The paged rows.</param>
/// <param name="Search">The search text that produced the page, or <c>null</c>.</param>
/// <param name="NgoId">The NGO filter that produced the page, or <c>null</c>.</param>
/// <param name="Carousel">The carousel filter that produced the page.</param>
/// <param name="TotalItemCount">Every gallery item in the database, whatever the filters, so the page can
/// tell \"none created yet\" from \"no matches\".</param>
public sealed record AdminGalleryListing(
    PagedResult<AdminGalleryRow> Page,
    string? Search,
    int? NgoId,
    AdminGalleryCarouselFilter Carousel,
    int TotalItemCount);

/// <summary>One NGO choice of the gallery form's NGO select.</summary>
/// <param name="Id">The NGO key.</param>
/// <param name="Name">The NGO name.</param>
/// <param name="IsActive">False for a deactivated NGO, which stays selectable for its existing stories.</param>
public sealed record AdminGalleryOption(int Id, string Name, bool IsActive);

/// <summary>
/// One programme choice of the gallery form's optional programme select. The NGO is carried too, so the
/// label can say whose programme it is and the service can refuse a programme from another NGO.
/// </summary>
/// <param name="Id">The programme key.</param>
/// <param name="Name">The programme name.</param>
/// <param name="NgoId">The NGO that runs the programme.</param>
/// <param name="NgoName">That NGO's name, shown beside the programme in the select.</param>
/// <param name="IsActive">False for a deactivated programme, which stays selectable for existing stories.</param>
public sealed record AdminGalleryProgramOption(int Id, string Name, int NgoId, string NgoName, bool IsActive);

/// <summary>The choices the gallery form needs (DESIGN 8.8: NGO, and an optional related programme).</summary>
/// <param name="Ngos">Every NGO, in name order.</param>
/// <param name="Programs">Every programme, in name order, with its NGO.</param>
public sealed record AdminGalleryOptions(
    IReadOnlyList<AdminGalleryOption> Ngos,
    IReadOnlyList<AdminGalleryProgramOption> Programs);

/// <summary>One story as the Admin edit form needs it (DESIGN 8.8).</summary>
/// <param name="Id">The gallery item key.</param>
/// <param name="Title">The story title.</param>
/// <param name="ShortDescription">The one or two lines shown on the card.</param>
/// <param name="DetailedDescription">The story text.</param>
/// <param name="NgoId">The NGO that owns the story.</param>
/// <param name="ProgramId">The related programme, or <c>null</c>.</param>
/// <param name="EventDate">The day the story happened.</param>
/// <param name="Location">Where it happened.</param>
/// <param name="ImagePath">The stored image path, or an empty string while none is stored.</param>
/// <param name="ShowInCarousel">Whether the Gallery carousel includes the story.</param>
public sealed record AdminGalleryEditor(
    int Id,
    string Title,
    string ShortDescription,
    string DetailedDescription,
    int NgoId,
    int? ProgramId,
    DateOnly EventDate,
    string Location,
    string ImagePath,
    bool ShowInCarousel);

/// <summary>
/// The values one Admin gallery form submission carries (DESIGN 8.8). The file and the remove flag are the
/// image field; the service validates and stores it through <c>IFileService</c>.
/// </summary>
/// <param name="Title">The story title.</param>
/// <param name="ShortDescription">The card text.</param>
/// <param name="DetailedDescription">The story text.</param>
/// <param name="NgoId">The chosen NGO.</param>
/// <param name="ProgramId">The chosen programme, or <c>null</c> for none.</param>
/// <param name="EventDate">The day the story happened.</param>
/// <param name="Location">Where it happened.</param>
/// <param name="ShowInCarousel">Whether the carousel includes it.</param>
/// <param name="Image">The uploaded image, or <c>null</c> to keep the current one.</param>
/// <param name="RemoveImage">True to clear the stored image.</param>
public sealed record AdminGalleryInput(
    string Title,
    string ShortDescription,
    string DetailedDescription,
    int NgoId,
    int? ProgramId,
    DateOnly EventDate,
    string Location,
    bool ShowInCarousel,
    IFormFile? Image,
    bool RemoveImage);

/// <summary>
/// The outcome of creating or updating one gallery item. A refused upload or an unknown choice reports the
/// reason, so the form can show it under the right field and write nothing.
/// </summary>
/// <param name="Succeeded">Whether the record was saved.</param>
/// <param name="GalleryItemId">The saved key, or 0 when nothing was saved.</param>
/// <param name="NotFound">True when the requested gallery item does not exist.</param>
/// <param name="ImageError">The image rejection message, or <c>null</c>.</param>
/// <param name="UnknownNgo">True when the chosen NGO is not in the list.</param>
/// <param name="UnknownProgram">True when the chosen programme is not in the list.</param>
/// <param name="ProgramMismatch">True when the chosen programme belongs to a different NGO.</param>
public sealed record AdminGallerySaveResult(
    bool Succeeded,
    int GalleryItemId,
    bool NotFound,
    string? ImageError,
    bool UnknownNgo,
    bool UnknownProgram,
    bool ProgramMismatch)
{
    /// <summary>The record was saved.</summary>
    public static AdminGallerySaveResult Saved(int galleryItemId) =>
        new(true, galleryItemId, false, null, false, false, false);

    /// <summary>The requested gallery item does not exist, so nothing was written.</summary>
    public static AdminGallerySaveResult Missing() =>
        new(false, 0, true, null, false, false, false);

    /// <summary>An upload was refused, so nothing was written.</summary>
    public static AdminGallerySaveResult RefusedImage(string imageError) =>
        new(false, 0, false, imageError, false, false, false);

    /// <summary>A select value was not one the form offers, so nothing was written.</summary>
    public static AdminGallerySaveResult RefusedChoices(bool unknownNgo, bool unknownProgram, bool programMismatch) =>
        new(false, 0, false, null, unknownNgo, unknownProgram, programMismatch);
}
