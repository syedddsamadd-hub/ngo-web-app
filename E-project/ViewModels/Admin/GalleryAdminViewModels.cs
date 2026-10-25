using System.ComponentModel.DataAnnotations;
using E_project.Helpers;
using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Admin;

/// <summary>
/// One row of the Admin Gallery list (DESIGN 8.8): image, title, NGO, date, and the carousel flag, plus the
/// two row actions. Gallery stories are the other Admin content module DESIGN 8.8 allows to delete
/// permanently.
/// </summary>
/// <param name="Id">The gallery item key.</param>
/// <param name="Title">The story title.</param>
/// <param name="NgoName">The NGO that owns the story.</param>
/// <param name="EventDateText">The stored date, formatted \"25 Oct 2026\".</param>
/// <param name="ImagePath">The stored image path, or an empty string while no photo is stored.</param>
/// <param name="ShowInCarousel">Whether the Gallery carousel includes the story.</param>
/// <param name="CarouselLabel">\"In carousel\" or \"Story only\", so the flag never relies on colour.</param>
/// <param name="EditUrl">The edit form destination.</param>
/// <param name="DeleteUrl">The POST destination of the permanent delete.</param>
public sealed record GalleryListRowModel(
    int Id,
    string Title,
    string NgoName,
    string EventDateText,
    string ImagePath,
    bool ShowInCarousel,
    string CarouselLabel,
    string EditUrl,
    string DeleteUrl);

/// <summary>
/// The Admin Gallery list page (DESIGN 8.3 and 8.8): the filter bar, the paged rows, the result count, and
/// the pagination, all built by the controller from one service read.
/// </summary>
public sealed class GalleryListViewModel
{
    /// <summary>The toolbar filters (search, NGO, and carousel).</summary>
    public required FilterBarModel FilterBar { get; init; }

    /// <summary>The requested page of stories.</summary>
    public required PagedResult<GalleryListRowModel> Page { get; init; }

    /// <summary>The pagination links, built from the current filters.</summary>
    public required PaginationModel Pagination { get; init; }

    /// <summary>The result count line, in the listing pages' shared wording.</summary>
    public required string ResultCountLabel { get; init; }

    /// <summary>The Clear filters destination; the bar shows the link only while a filter is active.</summary>
    public string? ClearFiltersUrl { get; init; }

    /// <summary>True when at least one story exists, so the page can tell \"none yet\" from \"no matches\".</summary>
    public bool HasAnyItem { get; init; }
}

/// <summary>One option of the form's NGO select.</summary>
/// <param name="Id">The NGO key.</param>
/// <param name="Name">The NGO name.</param>
/// <param name="IsActive">False for a deactivated NGO, which stays selectable for its existing stories.</param>
public sealed record GalleryNgoOptionModel(int Id, string Name, bool IsActive)
{
    /// <summary>The label, with the inactive state spelled out so the choice is never ambiguous.</summary>
    public string Label => IsActive ? Name : $"{Name} (inactive)";
}

/// <summary>One option of the form's optional programme select.</summary>
/// <param name="Id">The programme key.</param>
/// <param name="Name">The programme name.</param>
/// <param name="NgoId">The NGO that runs the programme.</param>
/// <param name="NgoName">That NGO's name, shown beside the programme.</param>
/// <param name="IsActive">False for a deactivated programme, which stays selectable for existing stories.</param>
public sealed record GalleryProgramOptionModel(int Id, string Name, int NgoId, string NgoName, bool IsActive)
{
    /// <summary>The label names the NGO, so a story can never accidentally borrow another NGO's programme.</summary>
    public string Label =>
        $"{Name} - {NgoName}{(IsActive ? string.Empty : " (inactive)")}";
}

/// <summary>
/// The Admin gallery create/edit form (DESIGN 8.8). Server-side rules follow the stored column lengths
/// (ARCHITECTURE Section 28.4). The form never binds the entity (RULES Section 5). The image is optional:
/// the owner's permanent stories are stored with an empty path and the photos are added from this form.
/// </summary>
public sealed class GalleryFormViewModel
{
    /// <summary>The gallery item key; 0 on the create form.</summary>
    public int Id { get; set; }

    /// <summary>Required; up to 150 characters (ARCHITECTURE Section 28.4).</summary>
    [Required(ErrorMessage = "Enter the story title.")]
    [StringLength(150, ErrorMessage = "The title cannot be longer than 150 characters.")]
    [Display(Name = "Title")]
    public string Title { get; set; } = string.Empty;

    /// <summary>Required; the card text, up to 200 characters (ARCHITECTURE Section 28.4).</summary>
    [Required(ErrorMessage = "Enter a short description.")]
    [StringLength(200, ErrorMessage = "The short description cannot be longer than 200 characters.")]
    [Display(Name = "Short description")]
    public string ShortDescription { get; set; } = string.Empty;

    /// <summary>Required; the story text, up to 4,000 characters (ARCHITECTURE Section 28.4).</summary>
    [Required(ErrorMessage = "Enter the story.")]
    [StringLength(4000, ErrorMessage = "The detailed description cannot be longer than 4,000 characters.")]
    [Display(Name = "Detailed description")]
    public string DetailedDescription { get; set; } = string.Empty;

    /// <summary>Required; the story must belong to one of the NGOs in the list.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "Choose an NGO.")]
    [Display(Name = "NGO")]
    public int NgoId { get; set; }

    /// <summary>Optional; the related programme must belong to the chosen NGO (checked by the service).</summary>
    [Display(Name = "Related programme")]
    public int? ProgramId { get; set; }

    /// <summary>Required; the public pages show its month and year (DESIGN 6.5).</summary>
    [Required(ErrorMessage = "Enter the event date.")]
    [DataType(DataType.Date)]
    [Display(Name = "Event date")]
    public DateOnly? EventDate { get; set; }

    /// <summary>Required; up to 200 characters (ARCHITECTURE Section 28.4).</summary>
    [Required(ErrorMessage = "Enter the location.")]
    [StringLength(200, ErrorMessage = "The location cannot be longer than 200 characters.")]
    [Display(Name = "Location")]
    public string Location { get; set; } = string.Empty;

    /// <summary>Whether the Gallery page carousel includes the story (ARCHITECTURE Section 28.4).</summary>
    [Display(Name = "Show in the Gallery carousel")]
    public bool ShowInCarousel { get; set; }

    /// <summary>The stored image path, shown as the preview; empty while no photo is stored.</summary>
    public string? ImagePath { get; set; }

    /// <summary>The image chosen in this submission, or <c>null</c> to keep the stored one.</summary>
    [Display(Name = "Image")]
    public IFormFile? Image { get; set; }

    /// <summary>True when the Admin asked to clear the stored image.</summary>
    public bool RemoveImage { get; set; }

    /// <summary>The NGO choices from the service.</summary>
    public IReadOnlyList<GalleryNgoOptionModel> NgoOptions { get; set; } = Array.Empty<GalleryNgoOptionModel>();

    /// <summary>The programme choices from the service, each labelled with its NGO.</summary>
    public IReadOnlyList<GalleryProgramOptionModel> ProgramOptions { get; set; } =
        Array.Empty<GalleryProgramOptionModel>();

    /// <summary>True on the edit form; the page uses it for the title.</summary>
    public bool IsEdit => Id > 0;
}
