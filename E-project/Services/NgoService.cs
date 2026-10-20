using E_project.Data;
using E_project.Helpers;
using E_project.Models;
using E_project.Services.Causes;
using E_project.Services.Ngos;
using Microsoft.EntityFrameworkCore;

namespace E_project.Services;

/// <summary>
/// Public NGO queries (ARCHITECTURE Sections 27 and 28.2). Only active NGOs are listed, every figure is
/// computed from active causes and successful donations, and no entity leaves the class: the page gets
/// records from <c>Services/Ngos/</c>.
/// </summary>
public sealed class NgoService : INgoService
{
    /// <summary>How many lines of description the card shows (DESIGN 5), so no more is sent to the page.</summary>
    private const int CardDescriptionLength = 240;

    /// <summary>The causes shown on the NGO details page before "View all causes" (DESIGN 6.7).</summary>
    private const int DetailsCauseCount = 4;

    /// <summary>The photos shown in the NGO details "Moments" grid (DESIGN 6.7).</summary>
    private const int DetailsPhotoCount = 6;

    /// <summary>The other NGOs shown under the details page (DESIGN 6.7).</summary>
    private const int OtherNgoCount = 3;

    private readonly AppDbContext _context;

    public NgoService(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<NgoListing> GetListingAsync(NgoQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var categories = await GetCategoryOptionsAsync(cancellationToken);
        var cities = await GetCityOptionsAsync(cancellationToken);

        // Resolve the selection against the options, so an unknown or deactivated value falls back to
        // "all" instead of producing an empty page with a misleading chip (ARCHITECTURE Section 27).
        var selectedCategory = categories.FirstOrDefault(name =>
            !string.IsNullOrWhiteSpace(query.CategoryName)
            && string.Equals(name, query.CategoryName.Trim(), StringComparison.OrdinalIgnoreCase));

        var selectedCity = cities.FirstOrDefault(city =>
            !string.IsNullOrWhiteSpace(query.City)
            && string.Equals(city, query.City.Trim(), StringComparison.OrdinalIgnoreCase));

        var totalActiveNgos = await _context.Ngos
            .AsNoTracking()
            .CountAsync(ngo => ngo.IsActive, cancellationToken);

        var page = await GetNgosAsync(query, selectedCategory, selectedCity, cancellationToken);

        return new NgoListing(
            categories,
            cities,
            totalActiveNgos,
            selectedCategory,
            selectedCity,
            page);
    }

    /// <inheritdoc />
    public async Task<NgoDetails?> GetDetailsAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return null;
        }

        // One projection for the header, the key figures, and the contact card (DESIGN 6.7). Only an
        // active NGO renders; a soft-deleted one answers 404 (ARCHITECTURE Section 27).
        var ngo = await _context.Ngos
            .AsNoTracking()
            .Where(ngo => ngo.IsActive && ngo.Id == id)
            .Select(ngo => new
            {
                ngo.Id,
                ngo.Name,
                ngo.Description,
                ngo.LogoPath,
                ngo.CoverImagePath,
                ngo.RegistrationNumber,
                ngo.ContactEmail,
                ngo.ContactPhone,
                ngo.Address,
                ngo.City,
                ngo.Province,
                ngo.WebsiteUrl,
                CauseCount = ngo.Causes.Count(cause => cause.IsActive),
                ProgrammeCount = ngo.Programs.Count(programme => programme.IsActive),
                PhotoCount = ngo.GalleryItems.Count(),
                RaisedAmount = ngo.Causes
                    .Where(cause => cause.IsActive)
                    .SelectMany(cause => cause.Donations)
                    .Where(donation => donation.Status == DonationStatus.Success)
                    .Sum(donation => (decimal?)donation.Amount) ?? 0m
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (ngo is null)
        {
            return null;
        }

        // Upcoming means the start date is today or later in the site's local date (ARCHITECTURE 27).
        var today = PakistanTime.TodayInPakistan();

        var causes = await _context.Causes
            .AsNoTracking()
            .Where(cause => cause.IsActive && cause.NgoId == id)
            .OrderByDescending(cause => cause.IsFeatured)
            .ThenByDescending(cause => cause.CreatedAtUtc)
            .ThenBy(cause => cause.Name)
            .Take(DetailsCauseCount)
            .Select(cause => new CauseListItem(
                cause.Id,
                cause.Name,
                cause.Description,
                cause.ImagePath,
                cause.CauseCategory.Name,
                cause.Ngo.Name,
                cause.TargetAmount,
                cause.Donations
                    .Where(donation => donation.Status == DonationStatus.Success)
                    .Sum(donation => (decimal?)donation.Amount) ?? 0m,
                cause.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        var programmeRows = await _context.Programs
            .AsNoTracking()
            .Where(programme => programme.IsActive && programme.NgoId == id)
            .Select(programme => new
            {
                programme.Id,
                programme.Name,
                programme.Overview,
                programme.ImagePath,
                CategoryName = programme.ProgramCategory.Name,
                programme.StartDate,
                programme.EndDate,
                programme.Location
            })
            .ToListAsync(cancellationToken);

        // Upcoming first, soonest first; completed afterwards, most recent first (DESIGN 6.7).
        var programmes = programmeRows
            .Where(programme => programme.StartDate >= today)
            .OrderBy(programme => programme.StartDate)
            .ThenBy(programme => programme.Name)
            .Concat(programmeRows
                .Where(programme => programme.StartDate < today)
                .OrderByDescending(programme => programme.StartDate)
                .ThenBy(programme => programme.Name))
            .Select(programme => new NgoProgrammeSummary(
                programme.Id,
                programme.Name,
                programme.Overview,
                programme.ImagePath,
                programme.CategoryName,
                programme.StartDate,
                programme.EndDate,
                programme.Location,
                programme.StartDate < today))
            .ToList();

        var photos = await _context.GalleryItems
            .AsNoTracking()
            .Where(item => item.NgoId == id)
            .OrderByDescending(item => item.EventDate)
            .ThenByDescending(item => item.CreatedAtUtc)
            .Take(DetailsPhotoCount)
            .Select(item => new NgoPhoto(item.Id, item.Title, item.ImagePath))
            .ToListAsync(cancellationToken);

        var otherNgos = await GetOtherNgosAsync(id, cancellationToken);

        return new NgoDetails(
            ngo.Id,
            ngo.Name,
            ngo.Description,
            ngo.LogoPath,
            ngo.CoverImagePath,
            ngo.RegistrationNumber,
            ngo.ContactEmail,
            ngo.ContactPhone,
            ngo.Address,
            ngo.City,
            ngo.Province,
            ngo.WebsiteUrl,
            ngo.RaisedAmount,
            ngo.CauseCount,
            ngo.ProgrammeCount,
            ngo.PhotoCount,
            causes,
            programmes,
            photos,
            otherNgos);
    }

    /// <summary>
    /// The cause categories shown in the Category select: active categories that an active cause of an
    /// active NGO actually uses, so every choice can return results. Display order matches the Admin's.
    /// </summary>
    private async Task<IReadOnlyList<string>> GetCategoryOptionsAsync(CancellationToken cancellationToken)
    {
        var categories = await _context.CauseCategories
            .AsNoTracking()
            .Where(category => category.IsActive
                && category.Causes.Any(cause => cause.IsActive && cause.Ngo.IsActive))
            .OrderBy(category => category.DisplayOrder)
            .ThenBy(category => category.Name)
            .Select(category => category.Name)
            .ToListAsync(cancellationToken);

        return categories;
    }

    /// <summary>The distinct cities of the active NGOs, so the City select never offers an empty choice.</summary>
    private async Task<IReadOnlyList<string>> GetCityOptionsAsync(CancellationToken cancellationToken)
    {
        var cities = await _context.Ngos
            .AsNoTracking()
            .Where(ngo => ngo.IsActive && ngo.City != string.Empty)
            .Select(ngo => ngo.City)
            .Distinct()
            .OrderBy(city => city)
            .ToListAsync(cancellationToken);

        return cities;
    }

    /// <summary>
    /// The requested page of active NGOs for the resolved selection. The page number is clamped to the real
    /// range, so an out-of-range link shows the last page instead of an empty one (DESIGN 9.5).
    /// </summary>
    private async Task<PagedResult<NgoListItem>> GetNgosAsync(
        NgoQuery query,
        string? categoryName,
        string? city,
        CancellationToken cancellationToken)
    {
        var ngos = _context.Ngos
            .AsNoTracking()
            .Where(ngo => ngo.IsActive);

        if (categoryName is not null)
        {
            ngos = ngos.Where(ngo => ngo.Causes.Any(cause =>
                cause.IsActive
                && cause.CauseCategory.IsActive
                && cause.CauseCategory.Name == categoryName));
        }

        if (city is not null)
        {
            ngos = ngos.Where(ngo => ngo.City == city);
        }

        if (!string.IsNullOrEmpty(query.Search))
        {
            // SQL Server's default collation is case-insensitive, so one condition covers both cases.
            ngos = ngos.Where(ngo => ngo.Name.Contains(query.Search));
        }

        // The raised amount is computed, never stored (ARCHITECTURE Section 28.2): only successful
        // donations to the NGO's active causes count. The projection keeps it usable for sorting.
        var rows = ngos.Select(ngo => new
        {
            ngo.Id,
            ngo.Name,
            ngo.Description,
            ngo.CoverImagePath,
            ngo.LogoPath,
            ngo.RegistrationNumber,
            ngo.City,
            ngo.Province,
            ngo.CreatedAtUtc,
            CauseCount = ngo.Causes.Count(cause => cause.IsActive),
            ProgrammeCount = ngo.Programs.Count(programme => programme.IsActive),
            RaisedAmount = ngo.Causes
                .Where(cause => cause.IsActive)
                .SelectMany(cause => cause.Donations)
                .Where(donation => donation.Status == DonationStatus.Success)
                .Sum(donation => (decimal?)donation.Amount) ?? 0m
        });

        var ordered = query.Sort switch
        {
            NgoSort.Newest => rows
                .OrderByDescending(row => row.CreatedAtUtc)
                .ThenBy(row => row.Name),

            NgoSort.MostRaised => rows
                .OrderByDescending(row => row.RaisedAmount)
                .ThenBy(row => row.Name),

            _ => rows.OrderBy(row => row.Name)
        };

        var totalCount = await ordered.CountAsync(cancellationToken);

        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)INgoService.PageSize);
        var page = totalPages == 0 ? 1 : Math.Clamp(query.Page, 1, totalPages);

        var items = await ordered
            .Skip((page - 1) * INgoService.PageSize)
            .Take(INgoService.PageSize)
            .ToListAsync(cancellationToken);

        var categoriesByNgo = await GetCategoriesForPageAsync(
            items.Select(item => item.Id).ToList(),
            cancellationToken);

        var list = items
            .Select(item => new NgoListItem(
                item.Id,
                item.Name,
                Shorten(item.Description, CardDescriptionLength),
                item.CoverImagePath,
                item.LogoPath,
                item.RegistrationNumber,
                item.City,
                item.Province,
                categoriesByNgo.TryGetValue(item.Id, out var names) ? names : Array.Empty<string>(),
                item.RaisedAmount,
                item.CauseCount,
                item.ProgrammeCount))
            .ToList();

        return new PagedResult<NgoListItem>(list, page, INgoService.PageSize, totalCount);
    }

    /// <summary>
    /// The distinct category names of each NGO's active causes on this page (DESIGN 5 chips). One extra
    /// query for the whole page keeps the list at two round trips regardless of the number of cards.
    /// </summary>
    private async Task<Dictionary<int, IReadOnlyList<string>>> GetCategoriesForPageAsync(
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
    /// Three other active NGOs for the details page, with the same figures the booking cards show
    /// (DESIGN 6.7). Alphabetical order keeps the row stable and matches the listing's default order.
    /// </summary>
    private async Task<IReadOnlyList<NgoListItem>> GetOtherNgosAsync(
        int ngoId,
        CancellationToken cancellationToken)
    {
        var rows = await _context.Ngos
            .AsNoTracking()
            .Where(ngo => ngo.IsActive && ngo.Id != ngoId)
            .OrderBy(ngo => ngo.Name)
            .Take(OtherNgoCount)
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

        var categoriesByNgo = await GetCategoriesForPageAsync(
            rows.Select(row => row.Id).ToList(),
            cancellationToken);

        return rows
            .Select(row => new NgoListItem(
                row.Id,
                row.Name,
                Shorten(row.Description, CardDescriptionLength),
                row.CoverImagePath,
                row.LogoPath,
                row.RegistrationNumber,
                row.City,
                row.Province,
                categoriesByNgo.TryGetValue(row.Id, out var names) ? names : Array.Empty<string>(),
                row.RaisedAmount,
                row.CauseCount,
                row.ProgrammeCount))
            .ToList();
    }

    /// <summary>
    /// Shortens a card description at a word boundary. The card clamps two lines visually, so sending the
    /// whole 4,000-character description would only cost bandwidth.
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
}
