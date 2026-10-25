using E_project.Data;
using E_project.Models;
using E_project.Services.Content;
using Microsoft.EntityFrameworkCore;

namespace E_project.Services;

/// <summary>
/// The Admin Content module (DESIGN 8.9; TASKS P5-09). Reads and writes stay here: the page receives the
/// records from <c>Services/Content/AdminContentModels.cs</c> and never touches <c>AppDbContext</c>.
/// <para>
/// The seven About pages are seeded by P0-06 and addressed by fixed slugs, so this service can update them
/// but never creates or deletes one. The single <see cref="SiteContact"/> record is the one the public
/// layout already reads, so a save here changes the navbar, the footer, and the Contact Us page together
/// (the P3-14 contract).
/// </para>
/// </summary>
public sealed class AdminContentService : IAdminContentService
{
    /// <summary>The seven approved About pages in the order DESIGN 8.9 lists them.</summary>
    private static readonly string[] ApprovedSlugs =
    {
        "what-we-do",
        "our-mission",
        "our-team",
        "career-with-us",
        "our-achievements",
        "our-supporters",
        "read-about-us"
    };

    private readonly AppDbContext _context;

    public AdminContentService(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<AdminContentPageRow>> GetPagesAsync(
        CancellationToken cancellationToken = default)
    {
        var pages = await _context.ContentPages
            .AsNoTracking()
            .Select(page => new AdminContentPageRow(page.Slug, page.Title, page.UpdatedAtUtc))
            .ToListAsync(cancellationToken);

        // The fixed order keeps the list stable if a slug were ever re-seeded with another key; an
        // unexpected row still appears, after the seven, so nothing Admin-editable is hidden.
        return pages
            .OrderBy(Order)
            .ThenBy(page => page.Title, StringComparer.OrdinalIgnoreCase)
            .ToList();

        int Order(AdminContentPageRow page)
        {
            var index = Array.IndexOf(ApprovedSlugs, page.Slug);
            return index >= 0 ? index : ApprovedSlugs.Length;
        }
    }

    /// <inheritdoc />
    public async Task<AdminContentPageEditor?> GetPageForEditAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        var normalized = NormalizeSlug(slug);
        if (normalized is null)
        {
            return null;
        }

        return await _context.ContentPages
            .AsNoTracking()
            .Where(page => page.Slug == normalized)
            .Select(page => new AdminContentPageEditor(
                page.Slug,
                page.Title,
                page.Summary,
                page.Body,
                page.UpdatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> UpdatePageAsync(
        string slug,
        AdminContentPageInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        var normalized = NormalizeSlug(slug);
        if (normalized is null)
        {
            return false;
        }

        var page = await _context.ContentPages
            .FirstOrDefaultAsync(found => found.Slug == normalized, cancellationToken);

        if (page is null)
        {
            return false;
        }

        page.Title = input.Title.Trim();
        page.Summary = input.Summary.Trim();
        page.Body = input.Body.Trim();
        page.UpdatedAtUtc = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <inheritdoc />
    public async Task<AdminSiteContactEditor> GetContactAsync(CancellationToken cancellationToken = default)
    {
        var contact = await _context.SiteContacts
            .AsNoTracking()
            .OrderBy(found => found.Id)
            .FirstOrDefaultAsync(cancellationToken);

        return contact is null
            ? new AdminSiteContactEditor(string.Empty, string.Empty, string.Empty, string.Empty, null)
            : new AdminSiteContactEditor(
                contact.Address,
                contact.Email,
                contact.Phone,
                contact.OfficeHours,
                contact.UpdatedAtUtc);
    }

    /// <inheritdoc />
    public async Task UpdateContactAsync(
        AdminSiteContactInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        var contact = await _context.SiteContacts
            .OrderBy(found => found.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (contact is null)
        {
            contact = new SiteContact();
            _context.SiteContacts.Add(contact);
        }

        contact.Address = input.Address.Trim();
        contact.Email = input.Email.Trim();
        contact.Phone = input.Phone.Trim();
        contact.OfficeHours = input.OfficeHours.Trim();
        contact.UpdatedAtUtc = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Lower-cases a route value and returns it only when it is one of the seven approved slugs, so a
    /// crafted URL can never reach another row by slug.
    /// </summary>
    private static string? NormalizeSlug(string? slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            return null;
        }

        var trimmed = slug.Trim().ToLowerInvariant();
        return ApprovedSlugs.Contains(trimmed, StringComparer.Ordinal) ? trimmed : null;
    }
}
