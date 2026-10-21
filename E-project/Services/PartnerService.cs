using E_project.Data;
using E_project.Services.Partners;
using Microsoft.EntityFrameworkCore;

namespace E_project.Services;

/// <summary>
/// Reads the public Our Partners page (DESIGN 6.14; ARCHITECTURE Sections 10 and 27). Partners are
/// Admin-entered content: only active records are shown, ordered by name, and the filter chips are the
/// distinct partnership types of those active records.
/// </summary>
public sealed class PartnerService : IPartnerService
{
    private readonly AppDbContext _context;

    public PartnerService(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<PartnerListing> GetListingAsync(
        string? type,
        CancellationToken cancellationToken = default)
    {
        var activePartners = _context.Partners
            .AsNoTracking()
            .Where(partner => partner.IsActive);

        // The chips are the types an active partner actually uses, so no choice can filter the page down
        // to nothing (the same rule the NGO listing follows for its category and city selects).
        var types = await activePartners
            .Select(partner => partner.PartnershipType)
            .Distinct()
            .OrderBy(name => name)
            .ToListAsync(cancellationToken);

        // An unknown or differently-cased type falls back to "All" rather than showing an empty page.
        var requested = type?.Trim();
        var selectedType = string.IsNullOrEmpty(requested)
            ? null
            : types.FirstOrDefault(name => string.Equals(name, requested, StringComparison.OrdinalIgnoreCase));

        var query = activePartners;

        if (selectedType is not null)
        {
            query = query.Where(partner => partner.PartnershipType == selectedType);
        }

        // The projection stays flat so nothing but the needed columns is read, and the empty-string logo
        // path becomes null here rather than in the view (ARCHITECTURE 28.4 requires the column, not a file).
        var rows = await query
            .OrderBy(partner => partner.Name)
            .ThenBy(partner => partner.Id)
            .Select(partner => new
            {
                partner.Id,
                partner.Name,
                partner.LogoPath,
                partner.WebsiteUrl,
                partner.Description,
                partner.PartnershipType
            })
            .ToListAsync(cancellationToken);

        var partners = rows
            .Select(row => new PartnerCardItem(
                row.Id,
                row.Name,
                string.IsNullOrWhiteSpace(row.LogoPath) ? null : row.LogoPath,
                row.WebsiteUrl,
                row.Description,
                row.PartnershipType))
            .ToList();

        return new PartnerListing(partners, types, selectedType);
    }
}
