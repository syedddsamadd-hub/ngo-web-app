using System.Globalization;
using E_project.Data;
using E_project.Helpers;
using E_project.Models;
using E_project.Services.Causes;
using Microsoft.EntityFrameworkCore;

namespace E_project.Services;

/// <summary>
/// Public cause queries (ARCHITECTURE Sections 27 and 28.2). Every query filters to active causes of
/// active NGOs, computes the raised amount from successful donations, and reads the four approved sort
/// orders. No entity ever leaves this class: the page gets records from <c>Services/Causes/</c>.
/// </summary>
public sealed class CauseService : ICauseService
{
    /// <summary>The approved page size for the Causes listing (ARCHITECTURE Section 29).</summary>
    public const int PageSize = 9;

    /// <summary>How many "More causes you may like" cards the details page shows (DESIGN 6.11).</summary>
    private const int RelatedCauseCount = 3;

    private readonly AppDbContext _context;

    public CauseService(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<CauseListing> GetListingAsync(CauseQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var categories = await GetCategorySummariesAsync(cancellationToken);
        var ngos = await GetNgoFilterOptionsAsync(cancellationToken);

        // Resolve the selection against the active records, so an unknown or deactivated value simply
        // falls back to "all" instead of producing an empty page with a misleading chip (ARCHITECTURE 27).
        var selectedCategory = categories.FirstOrDefault(category =>
            !string.IsNullOrWhiteSpace(query.CategoryName)
            && string.Equals(category.Name, query.CategoryName.Trim(), StringComparison.OrdinalIgnoreCase));

        var selectedNgoId = query.NgoId is { } ngoId && ngos.Any(ngo => ngo.Id == ngoId)
            ? ngoId
            : (int?)null;

        var totalActiveCauses = await _context.Causes
            .AsNoTracking()
            .CountAsync(cause => cause.IsActive && cause.Ngo.IsActive, cancellationToken);

        var page = await GetCausesAsync(query, selectedCategory?.Id, selectedNgoId, cancellationToken);

        return new CauseListing(categories, ngos, totalActiveCauses, selectedCategory, selectedNgoId, page);
    }

    /// <inheritdoc />
    public async Task<CauseDetails?> GetDetailsAsync(int causeId, CancellationToken cancellationToken = default)
    {
        var cause = await _context.Causes
            .AsNoTracking()
            .Where(candidate => candidate.Id == causeId && candidate.IsActive && candidate.Ngo.IsActive)
            .Select(candidate => new
            {
                candidate.Id,
                candidate.Name,
                candidate.Description,
                candidate.HowItHelps,
                candidate.ImagePath,
                candidate.CauseCategoryId,
                CategoryName = candidate.CauseCategory.Name,
                NgoId = candidate.Ngo.Id,
                NgoName = candidate.Ngo.Name,
                NgoCity = candidate.Ngo.City,
                NgoLogoPath = candidate.Ngo.LogoPath,
                candidate.TargetAmount,

                // The raised amount and the donor count come from successful donations only, exactly as on
                // the listing (ARCHITECTURE Section 28.2); failed and pending rows never count.
                RaisedAmount = candidate.Donations
                    .Where(donation => donation.Status == DonationStatus.Success)
                    .Sum(donation => (decimal?)donation.Amount) ?? 0m,
                DonationCount = candidate.Donations
                    .Count(donation => donation.Status == DonationStatus.Success)
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (cause is null)
        {
            // Missing, deactivated, or owned by an inactive NGO: all three are the same not-found state
            // (DESIGN 6.11; ARCHITECTURE Section 27).
            return null;
        }

        var presetAmounts = await GetPresetAmountsAsync(cancellationToken);
        var relatedCauses = await GetRelatedCausesAsync(cause.Id, cause.CauseCategoryId, cancellationToken);

        return new CauseDetails(
            cause.Id,
            cause.Name,
            cause.Description,
            ParseHowItHelps(cause.HowItHelps),
            cause.ImagePath,
            cause.CategoryName,
            cause.NgoId,
            cause.NgoName,
            cause.NgoCity,
            cause.NgoLogoPath,
            cause.TargetAmount,
            cause.RaisedAmount,
            cause.DonationCount,
            presetAmounts,
            relatedCauses);
    }

    /// <summary>
    /// "How your donation helps" is Admin-entered plain text with one point per line (ARCHITECTURE
    /// Section 28.2). Blank lines are dropped and nothing is invented when the field is empty.
    /// </summary>
    private static IReadOnlyList<string> ParseHowItHelps(string? howItHelps)
    {
        if (string.IsNullOrWhiteSpace(howItHelps))
        {
            return Array.Empty<string>();
        }

        return howItHelps
            .Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
    }

    /// <summary>
    /// The preset buttons of the Admin donation settings (DESIGN 6.11; ARCHITECTURE Section 9). The single
    /// settings record stores them comma-separated, so an unreadable entry is skipped rather than shown as
    /// a broken button; when no record or no usable amount exists the page shows the custom field only.
    /// </summary>
    private async Task<IReadOnlyList<decimal>> GetPresetAmountsAsync(CancellationToken cancellationToken)
    {
        var presets = await _context.DonationSettings
            .AsNoTracking()
            .OrderBy(setting => setting.Id)
            .Select(setting => setting.PresetAmounts)
            .FirstOrDefaultAsync(cancellationToken);

        if (string.IsNullOrWhiteSpace(presets))
        {
            return Array.Empty<decimal>();
        }

        return presets
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(value => decimal.TryParse(
                value,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out var amount)
                ? amount
                : (decimal?)null)
            .Where(amount => amount is > 0m)
            .Select(amount => amount!.Value)
            .Distinct()
            .OrderBy(amount => amount)
            .ToList();
    }

    /// <summary>
    /// Up to three other active causes for "More causes you may like" (DESIGN 6.11). Same-category causes
    /// come first, then featured ones, then the newest; DESIGN does not name an order, so this is the
    /// closest-match reading and is recorded in TASKS Section 4.
    /// </summary>
    private async Task<IReadOnlyList<CauseListItem>> GetRelatedCausesAsync(
        int causeId,
        int categoryId,
        CancellationToken cancellationToken)
    {
        var related = await _context.Causes
            .AsNoTracking()
            .Where(other => other.IsActive && other.Ngo.IsActive && other.Id != causeId)
            .OrderByDescending(other => other.CauseCategoryId == categoryId)
            .ThenByDescending(other => other.IsFeatured)
            .ThenByDescending(other => other.CreatedAtUtc)
            .ThenBy(other => other.Name)
            .Take(RelatedCauseCount)
            .Select(other => new CauseListItem(
                other.Id,
                other.Name,
                other.Description,
                other.ImagePath,
                other.CauseCategory.Name,
                other.Ngo.Name,
                other.TargetAmount,
                other.Donations
                    .Where(donation => donation.Status == DonationStatus.Success)
                    .Sum(donation => (decimal?)donation.Amount) ?? 0m,
                other.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        return related;
    }

    /// <summary>Active categories in their display order, with the active-cause count for each tile.</summary>
    private async Task<IReadOnlyList<CauseCategorySummary>> GetCategorySummariesAsync(CancellationToken cancellationToken)
    {
        var categories = await _context.CauseCategories
            .AsNoTracking()
            .Where(category => category.IsActive)
            .OrderBy(category => category.DisplayOrder)
            .ThenBy(category => category.Name)
            .Select(category => new CauseCategorySummary(
                category.Id,
                category.Name,
                category.IconKey,
                category.Causes.Count(cause => cause.IsActive && cause.Ngo.IsActive)))
            .ToListAsync(cancellationToken);

        return categories;
    }

    /// <summary>Active NGOs that have at least one active cause, so every choice can return results.</summary>
    private async Task<IReadOnlyList<NgoFilterOption>> GetNgoFilterOptionsAsync(CancellationToken cancellationToken)
    {
        var ngos = await _context.Ngos
            .AsNoTracking()
            .Where(ngo => ngo.IsActive && ngo.Causes.Any(cause => cause.IsActive))
            .OrderBy(ngo => ngo.Name)
            .Select(ngo => new NgoFilterOption(ngo.Id, ngo.Name))
            .ToListAsync(cancellationToken);

        return ngos;
    }

    /// <summary>
    /// The requested page of causes for the resolved selection. The page number is clamped to the real
    /// range, so an out-of-range link shows the last page instead of an empty one (DESIGN 9.5).
    /// </summary>
    private async Task<PagedResult<CauseListItem>> GetCausesAsync(
        CauseQuery query,
        int? categoryId,
        int? ngoId,
        CancellationToken cancellationToken)
    {
        var causes = _context.Causes
            .AsNoTracking()
            .Where(cause => cause.IsActive && cause.Ngo.IsActive);

        if (categoryId is { } resolvedCategoryId)
        {
            causes = causes.Where(cause => cause.CauseCategoryId == resolvedCategoryId);
        }

        if (ngoId is { } resolvedNgoId)
        {
            causes = causes.Where(cause => cause.NgoId == resolvedNgoId);
        }

        if (!string.IsNullOrEmpty(query.Search))
        {
            // SQL Server's default collation is case-insensitive, so one condition covers both cases.
            causes = causes.Where(cause =>
                cause.Name.Contains(query.Search) || cause.Description.Contains(query.Search));
        }

        // The raised amount is computed, never stored (ARCHITECTURE Section 28.2); the projection keeps it
        // usable for sorting and paging inside the database.
        var rows = causes.Select(cause => new
        {
            cause.Id,
            cause.Name,
            cause.Description,
            cause.ImagePath,
            CategoryName = cause.CauseCategory.Name,
            NgoName = cause.Ngo.Name,
            cause.TargetAmount,
            RaisedAmount = cause.Donations
                .Where(donation => donation.Status == DonationStatus.Success)
                .Sum(donation => (decimal?)donation.Amount) ?? 0m,
            cause.CreatedAtUtc
        });

        var ordered = query.Sort switch
        {
            CauseSort.Newest => rows
                .OrderByDescending(row => row.CreatedAtUtc)
                .ThenBy(row => row.Name),

            CauseSort.MostRaised => rows
                .OrderByDescending(row => row.RaisedAmount)
                .ThenBy(row => row.Name),

            CauseSort.TargetHighToLow => rows
                .OrderByDescending(row => row.TargetAmount)
                .ThenBy(row => row.Name),

            // Closest to goal: the highest raised-to-target ratio first. A zero target counts as fully
            // reached so it never divides by zero (ARCHITECTURE Section 27, "progress clamped").
            _ => rows
                .OrderByDescending(row => row.TargetAmount == 0m
                    ? 1d
                    : (double)(row.RaisedAmount / row.TargetAmount))
                .ThenByDescending(row => row.CreatedAtUtc)
                .ThenBy(row => row.Name)
        };

        var totalCount = await ordered.CountAsync(cancellationToken);

        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)PageSize);
        var page = totalPages == 0 ? 1 : Math.Clamp(query.Page, 1, totalPages);

        var items = await ordered
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .Select(row => new CauseListItem(
                row.Id,
                row.Name,
                row.Description,
                row.ImagePath,
                row.CategoryName,
                row.NgoName,
                row.TargetAmount,
                row.RaisedAmount,
                row.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        return new PagedResult<CauseListItem>(items, page, PageSize, totalCount);
    }
}
