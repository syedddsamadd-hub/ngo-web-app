using E_project.Data;
using E_project.Helpers;
using E_project.Models;
using E_project.Services.Home;
using Microsoft.EntityFrameworkCore;

namespace E_project.Services;

/// <summary>
/// The Home page queries (ARCHITECTURE Sections 21 and 22; TASKS P6-01). One call returns the whole
/// snapshot, and no entity leaves this class: the controller receives the records in
/// <c>Services/Home/HomeModels.cs</c>.
/// <para>
/// Shared rules: only active records of active NGOs are ever selected; raised amounts come from successful
/// donations only; the percentages are rounded and clamped by <see cref="Progress"/>; and the gallery and
/// partner sections skip an item whose image file is not on disk (DESIGN 4).
/// </para>
/// </summary>
public sealed class HomeService : IHomeService
{
    /// <summary>Three featured-cause cards (PRD 7.1.1; DESIGN 4).</summary>
    private const int FeaturedCauseCount = 3;

    /// <summary>Three Partner NGO cards (DESIGN 4).</summary>
    private const int PartnerNgoCount = 3;

    /// <summary>Eight programme tiles (ARCHITECTURE 22.3; DESIGN 4).</summary>
    private const int ProgrammeTileCount = 8;

    /// <summary>At most six testimonials (ARCHITECTURE 22.4).</summary>
    private const int TestimonialCount = 6;

    /// <summary>The latest eight gallery photos (DESIGN 4).</summary>
    private const int GalleryPhotoCount = 8;

    /// <summary>The four owner-supplied Hero mosaic photos (DESIGN 4).</summary>
    private const int HeroPhotoCount = 4;

    /// <summary>
    /// The Hero file names, in the design's tall, short, short, tall order. DESIGN 4 names only the
    /// folder (<c>wwwroot/images/hero/</c>), so the four slots use a fixed, predictable name each and a
    /// missing file falls back to the approved placeholder tile.
    /// </summary>
    private static readonly string[] HeroPhotoPaths =
    {
        "/images/hero/hero-1.jpg",
        "/images/hero/hero-2.jpg",
        "/images/hero/hero-3.jpg",
        "/images/hero/hero-4.jpg"
    };

    /// <summary>The two owner-supplied Welcome collage photos, named by DESIGN 4.</summary>
    private const string WelcomeMainImagePath = "/images/welcome/about-main.jpg";

    private const string WelcomeSecondaryImagePath = "/images/welcome/about-secondary.jpg";

    /// <summary>The owner-supplied What We Do background photo named by DESIGN 4.</summary>
    private const string MissionBackgroundImagePath = "/images/mission-bg.jpg";

    /// <summary>The NGO card clamps two lines, so no more than this is sent (the listing's limit).</summary>
    private const int NgoDescriptionLength = 240;

    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public HomeService(AppDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    /// <inheritdoc />
    public async Task<HomePageData> GetPageAsync(
        string? programmeCategory = null,
        CancellationToken cancellationToken = default)
    {
        var today = PakistanTime.TodayInPakistan();

        var programmes = await GetProgrammesAsync(programmeCategory, today, cancellationToken);
        var (fundingPercent, completedPercent) = await GetWelcomeProgressAsync(today, cancellationToken);

        return new HomePageData(
            await GetFeaturedCausesAsync(cancellationToken),
            await GetPartnerNgosAsync(cancellationToken),
            programmes.Tiles,
            programmes.Categories,
            programmes.SelectedCategory,
            await GetTestimonialsAsync(cancellationToken),
            await GetGalleryPhotosAsync(cancellationToken),
            await GetPartnerLogosAsync(cancellationToken),
            fundingPercent,
            completedPercent,
            GetMedia());
    }

    /// <summary>
    /// The three Featured Cause cards: active causes of active NGOs, featured first, then the latest
    /// eligible causes fill the remaining slots (ARCHITECTURE 22.1). One query over one ordered set means a
    /// cause can never be selected twice, and a zero goal is handled by the shared percentage helper.
    /// </summary>
    private async Task<IReadOnlyList<HomeCauseCard>> GetFeaturedCausesAsync(CancellationToken cancellationToken)
    {
        var rows = await _context.Causes
            .AsNoTracking()
            .Where(cause => cause.IsActive && cause.Ngo.IsActive)
            .OrderByDescending(cause => cause.IsFeatured)
            .ThenByDescending(cause => cause.CreatedAtUtc)
            .ThenByDescending(cause => cause.Id)
            .Take(FeaturedCauseCount)
            .Select(cause => new
            {
                cause.Id,
                cause.Name,
                cause.Description,
                cause.ImagePath,
                CategoryName = cause.CauseCategory.Name,
                cause.TargetAmount,
                RaisedAmount = cause.Donations
                    .Where(donation => donation.Status == DonationStatus.Success)
                    .Sum(donation => (decimal?)donation.Amount) ?? 0m
            })
            .ToListAsync(cancellationToken);

        return rows
            .Select(row => new HomeCauseCard(
                row.Id,
                row.Name,
                row.Description,
                row.ImagePath,
                row.CategoryName,
                row.TargetAmount,
                row.RaisedAmount,
                Progress.Percent(row.RaisedAmount, row.TargetAmount)))
            .ToList();
    }

    /// <summary>
    /// Three active NGOs for the Partner NGO cards (ARCHITECTURE 22.2), with the raised total, the active
    /// cause and programme counts, and the distinct categories of their active causes.
    /// </summary>
    private async Task<IReadOnlyList<HomeNgoCard>> GetPartnerNgosAsync(CancellationToken cancellationToken)
    {
        var rows = await _context.Ngos
            .AsNoTracking()
            .Where(ngo => ngo.IsActive)
            .OrderBy(ngo => ngo.Name)
            .Take(PartnerNgoCount)
            .Select(ngo => new
            {
                ngo.Id,
                ngo.Name,
                ngo.Description,
                ngo.CoverImagePath,
                ngo.LogoPath,
                ngo.RegistrationNumber,
                ngo.City,
                ngo.Province,
                CauseCount = ngo.Causes.Count(cause => cause.IsActive),
                ProgrammeCount = ngo.Programs.Count(programme => programme.IsActive),
                RaisedAmount = ngo.Causes
                    .Where(cause => cause.IsActive)
                    .SelectMany(cause => cause.Donations)
                    .Where(donation => donation.Status == DonationStatus.Success)
                    .Sum(donation => (decimal?)donation.Amount) ?? 0m
            })
            .ToListAsync(cancellationToken);

        var categories = await GetNgoCategoriesAsync(
            rows.Select(row => row.Id).ToList(),
            cancellationToken);

        return rows
            .Select(row => new HomeNgoCard(
                row.Id,
                row.Name,
                Shorten(row.Description, NgoDescriptionLength),
                row.CoverImagePath,
                row.LogoPath,
                row.RegistrationNumber,
                row.City,
                row.Province,
                categories.TryGetValue(row.Id, out var names) ? names : Array.Empty<string>(),
                row.RaisedAmount,
                row.CauseCount,
                row.ProgrammeCount))
            .ToList();
    }

    /// <summary>
    /// The category chips of the NGO cards: the distinct categories of the NGO's active causes in the
    /// Admin's display order (ARCHITECTURE 22.2). A deactivated category is not offered.
    /// </summary>
    private async Task<Dictionary<int, IReadOnlyList<string>>> GetNgoCategoriesAsync(
        IReadOnlyList<int> ngoIds,
        CancellationToken cancellationToken)
    {
        if (ngoIds.Count == 0)
        {
            return new Dictionary<int, IReadOnlyList<string>>();
        }

        var rows = await _context.Causes
            .AsNoTracking()
            .Where(cause => cause.IsActive
                && cause.CauseCategory.IsActive
                && ngoIds.Contains(cause.NgoId))
            .Select(cause => new
            {
                cause.NgoId,
                cause.CauseCategory.Name,
                cause.CauseCategory.DisplayOrder
            })
            .Distinct()
            .ToListAsync(cancellationToken);

        return rows
            .GroupBy(row => row.NgoId)
            .ToDictionary(
                group => group.Key,
                group => (IReadOnlyList<string>)group
                    .OrderBy(row => row.DisplayOrder)
                    .ThenBy(row => row.Name)
                    .Select(row => row.Name)
                    .Distinct(StringComparer.Ordinal)
                    .ToList());
    }

    /// <summary>
    /// The programme tiles and the chips' options. The category filter runs over the complete eligible
    /// catalogue (active programmes of active NGOs) before the section takes the first eight; the order is
    /// upcoming by soonest start, then completed by newest start (ARCHITECTURE 22.3).
    /// </summary>
    private async Task<HomeProgrammeSelection> GetProgrammesAsync(
        string? requestedCategory,
        DateOnly today,
        CancellationToken cancellationToken)
    {
        var categories = await _context.ProgramCategories
            .AsNoTracking()
            .Where(category => category.IsActive)
            .OrderBy(category => category.DisplayOrder)
            .ThenBy(category => category.Name)
            .Select(category => category.Name)
            .ToListAsync(cancellationToken);

        // Resolve the selection against the options, so an unknown or deactivated value falls back to
        // "all" instead of producing an empty grid with a misleading chip (ARCHITECTURE 27).
        var selected = categories.FirstOrDefault(name =>
            !string.IsNullOrWhiteSpace(requestedCategory)
            && string.Equals(name, requestedCategory.Trim(), StringComparison.OrdinalIgnoreCase));

        var programmes = _context.Programs
            .AsNoTracking()
            .Where(programme => programme.IsActive && programme.Ngo.IsActive);

        if (selected is not null)
        {
            programmes = programmes.Where(programme => programme.ProgramCategory.Name == selected);
        }

        var rows = await programmes
            .OrderBy(programme => programme.StartDate >= today ? 0 : 1)
            .ThenBy(programme => programme.StartDate >= today ? programme.StartDate : DateOnly.MaxValue)
            .ThenByDescending(programme => programme.StartDate)
            .ThenBy(programme => programme.Name)
            .Take(ProgrammeTileCount)
            .Select(programme => new
            {
                programme.Id,
                programme.Name,
                programme.ImagePath,
                CategoryName = programme.ProgramCategory.Name,
                programme.StartDate,
                programme.EndDate
            })
            .ToListAsync(cancellationToken);

        var tiles = rows
            .Select(row => new HomeProgrammeTile(
                row.Id,
                row.Name,
                row.ImagePath,
                row.CategoryName,
                row.StartDate,
                row.EndDate,
                row.StartDate < today))
            .ToList();

        return new HomeProgrammeSelection(categories, selected, tiles);
    }

    /// <summary>
    /// The active testimonials in the Admin's display order, at most six (ARCHITECTURE 22.4). Nothing is
    /// shown unless the Admin published it; Home hides the whole section when the list is empty.
    /// </summary>
    private async Task<IReadOnlyList<HomeTestimonialItem>> GetTestimonialsAsync(
        CancellationToken cancellationToken) =>
        await _context.Testimonials
            .AsNoTracking()
            .Where(testimonial => testimonial.IsActive)
            .OrderBy(testimonial => testimonial.DisplayOrder)
            .ThenBy(testimonial => testimonial.Id)
            .Take(TestimonialCount)
            .Select(testimonial => new HomeTestimonialItem(
                testimonial.Id,
                testimonial.Quote,
                testimonial.AuthorName,
                testimonial.RoleOrOrganization,
                testimonial.AvatarPath))
            .ToListAsync(cancellationToken);

    /// <summary>
    /// The latest eight gallery photos (DESIGN 4). An item whose stored image file is missing is skipped
    /// rather than rendered as a blank tile. The gallery has no caption field, so the item's title is the
    /// image's alternative text (`GalleryItem` in ARCHITECTURE 28.4).
    /// </summary>
    private async Task<IReadOnlyList<HomeGalleryPhoto>> GetGalleryPhotosAsync(
        CancellationToken cancellationToken)
    {
        var rows = await _context.GalleryItems
            .AsNoTracking()
            .OrderByDescending(item => item.CreatedAtUtc)
            .ThenByDescending(item => item.Id)
            .Select(item => new { item.Id, item.Title, item.ImagePath })
            .ToListAsync(cancellationToken);

        return rows
            .Where(row => ImageExists(row.ImagePath))
            .Take(GalleryPhotoCount)
            .Select(row => new HomeGalleryPhoto(
                row.Id,
                row.ImagePath,
                string.IsNullOrWhiteSpace(row.Title) ? "Photo from a Give-AID programme" : row.Title.Trim()))
            .ToList();
    }

    /// <summary>
    /// Every active corporate partner whose logo file exists, in alphabetical order (DESIGN 4). A partner
    /// without a usable logo is skipped, and Home hides the whole section when none is left.
    /// </summary>
    private async Task<IReadOnlyList<HomePartnerLogo>> GetPartnerLogosAsync(
        CancellationToken cancellationToken)
    {
        var rows = await _context.Partners
            .AsNoTracking()
            .Where(partner => partner.IsActive)
            .OrderBy(partner => partner.Name)
            .Select(partner => new { partner.Id, partner.Name, partner.LogoPath })
            .ToListAsync(cancellationToken);

        return rows
            .Where(row => ImageExists(row.LogoPath))
            .Select(row => new HomePartnerLogo(row.Id, row.Name, row.LogoPath))
            .ToList();
    }

    /// <summary>
    /// The two Welcome progress bars (DESIGN 4). Funding is the raised total of the active causes of active
    /// NGOs over their target total; programmes completed is the completed active programmes over all of
    /// them. A zero denominator is 0% and both are clamped by the shared helper.
    /// </summary>
    private async Task<(int FundingPercent, int ProgrammesCompletedPercent)> GetWelcomeProgressAsync(
        DateOnly today,
        CancellationToken cancellationToken)
    {
        var causes = await _context.Causes
            .AsNoTracking()
            .Where(cause => cause.IsActive && cause.Ngo.IsActive)
            .Select(cause => new
            {
                cause.TargetAmount,
                RaisedAmount = cause.Donations
                    .Where(donation => donation.Status == DonationStatus.Success)
                    .Sum(donation => (decimal?)donation.Amount) ?? 0m
            })
            .ToListAsync(cancellationToken);

        var fundingPercent = Progress.Percent(
            causes.Sum(cause => cause.RaisedAmount),
            causes.Sum(cause => cause.TargetAmount));

        var programmeStarts = await _context.Programs
            .AsNoTracking()
            .Where(programme => programme.IsActive && programme.Ngo.IsActive)
            .Select(programme => programme.StartDate)
            .ToListAsync(cancellationToken);

        var completedCount = programmeStarts.Count(startDate => startDate < today);

        return (fundingPercent, Progress.Percent(completedCount, programmeStarts.Count));
    }

    /// <summary>
    /// The static owner artwork: the four Hero slots, the two Welcome collage photos, and the What We Do
    /// background (DESIGN 4). The four Hero slots always exist, so the mosaic keeps its staggered shape; a
    /// slot whose owner file is missing is reported as <c>null</c> and the view draws the approved
    /// placeholder tile (or the dark section fallback) instead of a broken image.
    /// </summary>
    private HomeMedia GetMedia()
    {
        var heroPhotos = HeroPhotoPaths
            .Take(HeroPhotoCount)
            .Select(path => new HomeHeroPhoto(ImageExists(path) ? path : null))
            .ToList();

        return new HomeMedia(
            heroPhotos,
            ImageExists(WelcomeMainImagePath) ? WelcomeMainImagePath : null,
            ImageExists(WelcomeSecondaryImagePath) ? WelcomeSecondaryImagePath : null,
            ImageExists(MissionBackgroundImagePath) ? MissionBackgroundImagePath : null);
    }

    /// <summary>
    /// True when the relative image path points at a file under <c>wwwroot</c>. A value is never trusted
    /// beyond this existence check, and the file itself is only ever served by static files.
    /// </summary>
    private bool ImageExists(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return false;
        }

        // Leading slashes are trimmed so Path.Combine cannot treat the value as a rooted path.
        var fullPath = Path.Combine(GetWebRoot(), relativePath.TrimStart('/'));

        return File.Exists(fullPath);
    }

    /// <summary>The <c>wwwroot</c> folder, or its configured development fallback.</summary>
    private string GetWebRoot() => string.IsNullOrWhiteSpace(_environment.WebRootPath)
        ? Path.Combine(_environment.ContentRootPath, "wwwroot")
        : _environment.WebRootPath;

    /// <summary>
    /// Shortens a card description at a word boundary. The NGO card clamps two lines visually, so sending
    /// the whole description would only cost bandwidth (the same rule the NGO listing applies).
    /// </summary>
    private static string? Shorten(string? text, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        var trimmed = text.Trim();

        if (trimmed.Length <= maxLength)
        {
            return trimmed;
        }

        var cut = trimmed.LastIndexOf(' ', maxLength - 1);

        if (cut < maxLength / 2)
        {
            cut = maxLength - 1;
        }

        return string.Concat(trimmed.AsSpan(0, cut).TrimEnd(), "\u2026");
    }

    /// <summary>The programmes half of the snapshot: the chip options, the resolved selection, and the tiles.</summary>
    /// <param name="Categories">The active programme categories in the Admin's display order.</param>
    /// <param name="SelectedCategory">The resolved category name, or <c>null</c> when all are shown.</param>
    /// <param name="Tiles">The first eight programmes of the selection, in the approved order.</param>
    private sealed record HomeProgrammeSelection(
        IReadOnlyList<string> Categories,
        string? SelectedCategory,
        IReadOnlyList<HomeProgrammeTile> Tiles);
}
