using E_project.Data;
using E_project.Helpers;
using E_project.Services;
using E_project.Services.Gallery;
using E_project.ViewModels.Admin;
using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Areas.Admin.Controllers;

/// <summary>
/// The Admin Gallery module (DESIGN 8.8; TASKS P5-08): the list, the create and edit forms with the image
/// upload and the carousel flag, and the permanent delete DESIGN 8.8 allows. It carries the Admin guard the
/// dashboard established (RULES Section 9.1): a guest is sent to Login and a signed-in non-admin sees the
/// approved 403 page.
/// <para>
/// Gallery stories are entered by the Admin only and belong to one NGO with an optional related programme.
/// The list keeps the public Gallery's newest-first order, so the Admin sees the order visitors get.
/// </para>
/// </summary>
[Area("Admin")]
[Authorize(Roles = DbInitializer.AdminRole)]
public sealed class GalleryController : Controller
{
    /// <summary>The stored value of each carousel filter, as it appears in the query string.</summary>
    private const string CarouselAll = "all";
    private const string CarouselIncluded = "carousel";
    private const string CarouselExcluded = "cards";

    private readonly IAdminGalleryService _galleryService;

    public GalleryController(IAdminGalleryService galleryService)
    {
        _galleryService = galleryService;
    }

    /// <summary>
    /// The gallery list (DESIGN 8.8): the toolbar's search, NGO, and carousel filters, the paged table, and
    /// the Create, Edit, and Delete actions.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(
        string? q,
        string? ngo,
        string? carousel,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var filter = ParseCarousel(carousel);

        // The selects only offer records that exist, so an unknown value falls back to \"all\" instead of
        // producing an empty page that no choice in the bar can explain.
        var options = await _galleryService.GetFormOptionsAsync(cancellationToken);
        var ngoId = ParseNgo(ngo, options.Ngos);

        var listing = await _galleryService.GetListingAsync(
            new AdminGalleryQuery(q, ngoId, filter, page),
            cancellationToken);

        SetPageMeta("Gallery");

        var rows = listing.Page.Items
            .Select(row => new GalleryListRowModel(
                row.Id,
                row.Title,
                row.NgoName,
                PakistanTime.FormatDate(row.EventDate),
                row.ImagePath,
                row.ShowInCarousel,
                row.ShowInCarousel ? "In carousel" : "Story only",
                AdminUrl(nameof(Edit), row.Id),
                AdminUrl(nameof(Delete), row.Id)))
            .ToList();

        var carouselValue = CarouselValue(filter);
        var clearFiltersUrl = Url.Action(nameof(Index), new { area = "Admin" });
        var indexUrl = clearFiltersUrl ?? "/Admin/Gallery";

        // Every removal URL keeps the other filter values, so dropping one chip never resets the rest.
        var activeFilters = new List<FilterChip>();

        if (listing.Search is not null)
        {
            activeFilters.Add(new FilterChip(
                $"Search: {listing.Search}",
                Url.Action(nameof(Index), new
                {
                    area = "Admin",
                    ngo = NgoValue(listing.NgoId),
                    carousel = carouselValue
                }) ?? indexUrl));
        }

        if (listing.NgoId is int selectedNgo)
        {
            activeFilters.Add(new FilterChip(
                $"NGO: {NameOf(options.Ngos, selectedNgo)}",
                Url.Action(nameof(Index), new
                {
                    area = "Admin",
                    q = listing.Search,
                    carousel = carouselValue
                }) ?? indexUrl));
        }

        if (filter != AdminGalleryCarouselFilter.All)
        {
            activeFilters.Add(new FilterChip(
                $"Carousel: {CarouselLabel(filter)}",
                Url.Action(nameof(Index), new
                {
                    area = "Admin",
                    q = listing.Search,
                    ngo = NgoValue(listing.NgoId)
                }) ?? indexUrl));
        }

        var filterBar = new FilterBarModel(
            actionUrl: indexUrl,
            selects: new[]
            {
                new FilterSelect(
                    "ngo",
                    "NGO",
                    NgoOptionList(options.Ngos, "All NGOs", listing.NgoId?.ToString()),
                    NgoValue(listing.NgoId)),
                new FilterSelect(
                    "carousel",
                    "Carousel",
                    new[]
                    {
                        new FilterOption(CarouselAll, "All stories", filter == AdminGalleryCarouselFilter.All),
                        new FilterOption(CarouselIncluded, "In carousel", filter == AdminGalleryCarouselFilter.InCarousel),
                        new FilterOption(CarouselExcluded, "Story only", filter == AdminGalleryCarouselFilter.NotInCarousel)
                    },
                    carouselValue)
            },
            searchName: "q",
            searchValue: listing.Search,
            searchLabel: "Search gallery stories by title or NGO",
            searchPlaceholder: "Search by title or NGO",
            clearUrl: clearFiltersUrl,
            activeFilters: activeFilters);

        var pagination = new PaginationModel(
            listing.Page.Page,
            listing.Page.TotalPages,
            number => Url.Action(nameof(Index), new
            {
                area = "Admin",
                q = listing.Search,
                ngo = NgoValue(listing.NgoId),
                carousel = carouselValue,
                page = number
            }) ?? indexUrl);

        return View(new GalleryListViewModel
        {
            FilterBar = filterBar,
            Page = new PagedResult<GalleryListRowModel>(
                rows,
                listing.Page.Page,
                listing.Page.PageSize,
                listing.Page.TotalCount),
            Pagination = pagination,
            ResultCountLabel = $"Showing {rows.Count} of {listing.Page.TotalCount} stories",
            ClearFiltersUrl = clearFiltersUrl,
            HasAnyItem = listing.TotalItemCount > 0
        });
    }

    /// <summary>The empty create form (DESIGN 8.8).</summary>
    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var form = new GalleryFormViewModel();
        await LoadOptionsAsync(form, cancellationToken);

        SetPageMeta("Upload gallery story", "Gallery");
        return View(form);
    }

    /// <summary>
    /// Creates a story. The image is validated by <c>IFileService</c>; a refused upload or an unknown select
    /// value writes nothing and its reason appears under that field. The image may be left empty.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromForm] GalleryFormViewModel form,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return await CreatePageAsync(form, cancellationToken);
        }

        var result = await _galleryService.CreateAsync(ToInput(form), cancellationToken);

        if (!result.Succeeded)
        {
            AddSaveErrors(result);
            return await CreatePageAsync(form, cancellationToken);
        }

        TempData["GallerySaved"] = "The gallery story was created.";
        return RedirectToAction(nameof(Index), new { area = "Admin" });
    }

    /// <summary>The edit form for one story, or the friendly 404 page when it does not exist.</summary>
    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var editor = await _galleryService.GetForEditAsync(id, cancellationToken);

        if (editor is null)
        {
            return NotFound();
        }

        var form = ToForm(editor);
        await LoadOptionsAsync(form, cancellationToken);

        SetPageMeta("Edit gallery story", "Gallery");
        return View(form);
    }

    /// <summary>Saves one story. A replaced or removed image is deleted only after the save succeeds.</summary>
    [HttpPost]
    public async Task<IActionResult> Edit(
        [FromRoute] int id,
        [FromForm] GalleryFormViewModel form,
        CancellationToken cancellationToken)
    {
        // The route id is authoritative. Form values bind before route values by default, so the id is
        // taken from the route explicitly: a tampered field in the body can never change which record is
        // written (the defect P5-04 fixed for causes).
        form.Id = id;

        if (!ModelState.IsValid)
        {
            return await EditPageAsync(form, cancellationToken);
        }

        var result = await _galleryService.UpdateAsync(id, ToInput(form), cancellationToken);

        if (result.NotFound)
        {
            return NotFound();
        }

        if (!result.Succeeded)
        {
            AddSaveErrors(result);
            return await EditPageAsync(form, cancellationToken);
        }

        TempData["GallerySaved"] = "The gallery story was updated.";
        return RedirectToAction(nameof(Index), new { area = "Admin" });
    }

    /// <summary>
    /// Deletes one story permanently (DESIGN 8.8 allows it, with confirmation). The confirmation dialog on
    /// the list posts here with its anti-forgery token, and the stored image is removed.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (!await _galleryService.DeleteAsync(id, cancellationToken))
        {
            return NotFound();
        }

        TempData["GallerySaved"] = "The gallery story was deleted.";
        return RedirectToAction(nameof(Index), new { area = "Admin" });
    }

    /// <summary>Re-renders the create form after a failed submit, with what the Admin entered.</summary>
    private async Task<IActionResult> CreatePageAsync(
        GalleryFormViewModel form,
        CancellationToken cancellationToken)
    {
        await LoadOptionsAsync(form, cancellationToken);

        SetPageMeta("Upload gallery story", "Gallery");
        return View(nameof(Create), form);
    }

    /// <summary>
    /// Re-renders the edit form after a failed submit. The stored image comes from the database, so the
    /// preview still shows what is saved while a rejected file is explained under its field.
    /// </summary>
    private async Task<IActionResult> EditPageAsync(
        GalleryFormViewModel form,
        CancellationToken cancellationToken)
    {
        var editor = await _galleryService.GetForEditAsync(form.Id, cancellationToken);

        if (editor is null)
        {
            return NotFound();
        }

        form.ImagePath = editor.ImagePath;
        await LoadOptionsAsync(form, cancellationToken);

        SetPageMeta("Edit gallery story", "Gallery");
        return View(nameof(Edit), form);
    }

    /// <summary>Fills the form's two select lists from the service.</summary>
    private async Task LoadOptionsAsync(GalleryFormViewModel form, CancellationToken cancellationToken)
    {
        var options = await _galleryService.GetFormOptionsAsync(cancellationToken);

        form.NgoOptions = options.Ngos
            .Select(option => new GalleryNgoOptionModel(option.Id, option.Name, option.IsActive))
            .ToList();

        form.ProgramOptions = options.Programs
            .Select(option => new GalleryProgramOptionModel(
                option.Id,
                option.Name,
                option.NgoId,
                option.NgoName,
                option.IsActive))
            .ToList();
    }

    /// <summary>Puts the service's rejection under the field it belongs to.</summary>
    private void AddSaveErrors(AdminGallerySaveResult result)
    {
        if (result.ImageError is not null)
        {
            ModelState.AddModelError(nameof(GalleryFormViewModel.Image), result.ImageError);
        }

        if (result.UnknownNgo)
        {
            ModelState.AddModelError(
                nameof(GalleryFormViewModel.NgoId),
                "Choose an NGO from the list.");
        }

        if (result.UnknownProgram)
        {
            ModelState.AddModelError(
                nameof(GalleryFormViewModel.ProgramId),
                "Choose a programme from the list.");
        }

        if (result.ProgramMismatch)
        {
            ModelState.AddModelError(
                nameof(GalleryFormViewModel.ProgramId),
                "Choose a programme that belongs to this NGO.");
        }
    }

    /// <summary>Copies the stored record into the form.</summary>
    private static GalleryFormViewModel ToForm(AdminGalleryEditor editor) => new()
    {
        Id = editor.Id,
        Title = editor.Title,
        ShortDescription = editor.ShortDescription,
        DetailedDescription = editor.DetailedDescription,
        NgoId = editor.NgoId,
        ProgramId = editor.ProgramId,
        EventDate = editor.EventDate,
        Location = editor.Location,
        ShowInCarousel = editor.ShowInCarousel,
        ImagePath = editor.ImagePath
    };

    /// <summary>Copies the form into the service input.</summary>
    private static AdminGalleryInput ToInput(GalleryFormViewModel form) => new(
        form.Title,
        form.ShortDescription,
        form.DetailedDescription,
        form.NgoId,
        form.ProgramId,
        form.EventDate ?? default,
        form.Location,
        form.ShowInCarousel,
        form.Image,
        form.RemoveImage);

    /// <summary>The option list of the NGO filter select, with the \"all\" choice first.</summary>
    private static IReadOnlyList<FilterOption> NgoOptionList(
        IReadOnlyList<AdminGalleryOption> options,
        string allLabel,
        string? selectedId)
    {
        var items = new List<FilterOption> { new(string.Empty, allLabel, selectedId is null) };

        items.AddRange(options.Select(option => new FilterOption(
            option.Id.ToString(),
            option.IsActive ? option.Name : $"{option.Name} (inactive)",
            selectedId == option.Id.ToString())));

        return items;
    }

    /// <summary>The name of a chosen NGO, or a readable fallback when it is no longer offered.</summary>
    private static string NameOf(IReadOnlyList<AdminGalleryOption> options, int id) =>
        options.FirstOrDefault(option => option.Id == id)?.Name ?? $"#{id}";

    /// <summary>Reads a select value, accepting only an id the bar is actually offering.</summary>
    private static int? ParseNgo(string? value, IReadOnlyList<AdminGalleryOption> options) =>
        int.TryParse(value, out var id) && options.Any(option => option.Id == id) ? id : null;

    /// <summary>The query-string value of a chosen NGO, or <c>null</c> for every NGO.</summary>
    private static string? NgoValue(int? id) => id?.ToString();

    /// <summary>Maps the query-string carousel value; an unknown value falls back to All.</summary>
    private static AdminGalleryCarouselFilter ParseCarousel(string? carousel) =>
        carousel?.Trim().ToLowerInvariant() switch
        {
            CarouselIncluded => AdminGalleryCarouselFilter.InCarousel,
            CarouselExcluded => AdminGalleryCarouselFilter.NotInCarousel,
            _ => AdminGalleryCarouselFilter.All
        };

    /// <summary>The query-string value of a carousel filter.</summary>
    private static string CarouselValue(AdminGalleryCarouselFilter filter) => filter switch
    {
        AdminGalleryCarouselFilter.InCarousel => CarouselIncluded,
        AdminGalleryCarouselFilter.NotInCarousel => CarouselExcluded,
        _ => CarouselAll
    };

    /// <summary>The label of a carousel filter, used on its removable chip.</summary>
    private static string CarouselLabel(AdminGalleryCarouselFilter filter) => filter switch
    {
        AdminGalleryCarouselFilter.InCarousel => "In carousel",
        AdminGalleryCarouselFilter.NotInCarousel => "Story only",
        _ => "All stories"
    };

    /// <summary>An Admin action destination built from routing, so no route is hard-coded.</summary>
    private string AdminUrl(string action, int id) =>
        Url.Action(action, new { area = "Admin", id }) ?? $"/Admin/Gallery/{action}/{id}";

    /// <summary>
    /// Sets the page title and the Admin breadcrumb (DESIGN 9.9). The list page is the module's root, so it
    /// passes no parent and reads Admin > Gallery; the form pages read Admin > Gallery > action.
    /// </summary>
    private void SetPageMeta(string title, string? parent = null)
    {
        ViewData["Title"] = title;
        ViewData["Breadcrumb"] = parent is null
            ? new[] { new BreadcrumbItem("Admin"), new BreadcrumbItem(title) }
            : new[] { new BreadcrumbItem("Admin"), new BreadcrumbItem(parent), new BreadcrumbItem(title) };
    }
}
