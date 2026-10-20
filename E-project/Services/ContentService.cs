using E_project.Data;
using E_project.Services.Content;
using Microsoft.EntityFrameworkCore;

namespace E_project.Services;

/// <summary>
/// Reads the Admin-editable About Us content (PRD Section 7.2; DESIGN Sections 6.1, 6.13, and 8.9;
/// ARCHITECTURE Sections 10 and 27). Only active structured items are returned, and every figure comes
/// from the database, so the pages never carry a claim of their own.
/// </summary>
public sealed class ContentService : IContentService
{
    private readonly AppDbContext _context;

    public ContentService(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<ContentPageContent?> GetPageAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        var page = await _context.ContentPages
            .AsNoTracking()
            .FirstOrDefaultAsync(content => content.Slug == slug, cancellationToken);

        if (page is null)
        {
            return null;
        }

        return new ContentPageContent(
            page.Slug,
            page.Title,
            page.Summary,
            SplitParagraphs(page.Body),
            page.UpdatedAtUtc);
    }

    /// <inheritdoc />
    public async Task<AboutStats> GetStatsAsync(CancellationToken cancellationToken = default)
    {
        // DESIGN 6.1: active records only, and Members is the number of registered users.
        var partnerNgos = await _context.Ngos
            .AsNoTracking()
            .CountAsync(ngo => ngo.IsActive, cancellationToken);

        var activeCauses = await _context.Causes
            .AsNoTracking()
            .CountAsync(cause => cause.IsActive && cause.Ngo.IsActive, cancellationToken);

        var programmes = await _context.Programs
            .AsNoTracking()
            .CountAsync(programme => programme.IsActive && programme.Ngo.IsActive, cancellationToken);

        var members = await _context.Users
            .AsNoTracking()
            .CountAsync(cancellationToken);

        return new AboutStats(partnerNgos, activeCauses, programmes, members);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<TeamMemberItem>> GetTeamAsync(
        CancellationToken cancellationToken = default)
    {
        var members = await _context.TeamMembers
            .AsNoTracking()
            .Where(member => member.IsActive)
            .OrderBy(member => member.DisplayOrder)
            .ThenBy(member => member.Name)
            .Select(member => new
            {
                member.Name,
                member.Role,
                member.Bio,
                member.PhotoPath,
                member.GroupName
            })
            .ToListAsync(cancellationToken);

        return members
            .Select(member => new TeamMemberItem(
                member.Name,
                member.Role,
                member.Bio,
                string.IsNullOrWhiteSpace(member.PhotoPath) ? null : member.PhotoPath,
                member.GroupName,
                Initials(member.Name)))
            .ToList();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<OpenPositionItem>> GetOpenPositionsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.JobPositions
            .AsNoTracking()
            .Where(position => position.IsActive)
            .OrderBy(position => position.DisplayOrder)
            .ThenBy(position => position.Title)
            .Select(position => new OpenPositionItem(
                position.Title,
                position.EmploymentType,
                position.Location,
                position.Summary))
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<MilestoneItem>> GetMilestonesAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Milestones
            .AsNoTracking()
            .Where(milestone => milestone.IsActive)
            .OrderBy(milestone => milestone.DisplayOrder)
            .ThenByDescending(milestone => milestone.Year)
            .Select(milestone => new MilestoneItem(
                milestone.Year,
                milestone.Title,
                milestone.Description))
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<PartnerItem>> GetPartnersAsync(
        CancellationToken cancellationToken = default)
    {
        var partners = await _context.Partners
            .AsNoTracking()
            .Where(partner => partner.IsActive)
            .OrderBy(partner => partner.Name)
            .Select(partner => new { partner.Name, partner.LogoPath })
            .ToListAsync(cancellationToken);

        return partners
            .Select(partner => new PartnerItem(
                partner.Name,
                string.IsNullOrWhiteSpace(partner.LogoPath) ? null : partner.LogoPath))
            .ToList();
    }

    /// <summary>
    /// Splits the plain-text body into paragraphs on blank lines. Single line breaks stay inside a
    /// paragraph and are shown by the <c>white-space: pre-line</c> rule in the page stylesheet
    /// (P0-09's plain-text rule).
    /// </summary>
    private static IReadOnlyList<string> SplitParagraphs(string? body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            return Array.Empty<string>();
        }

        var normalized = body.Replace("\r\n", "\n").Replace('\r', '\n').Trim();

        return normalized
            .Split("\n\n", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .ToList();
    }

    /// <summary>Up to two initials for the photo placeholder on a team card.</summary>
    private static string Initials(string name)
    {
        var parts = name
            .Split(' ', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

        return parts.Length switch
        {
            0 => string.Empty,
            1 => parts[0][..1].ToUpperInvariant(),
            _ => string.Concat(parts[0][..1], parts[^1][..1]).ToUpperInvariant()
        };
    }
}
