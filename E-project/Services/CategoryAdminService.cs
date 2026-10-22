using System.Text;
using E_project.Data;
using E_project.Models;
using E_project.Services.Categories;
using Microsoft.EntityFrameworkCore;

namespace E_project.Services;

/// <summary>
/// The Admin category module (DESIGN 8.5; TASKS P5-03). One service serves the cause categories page and
/// the programme categories page because their rules are the same; the two kinds differ only in their
/// table, their usage count, and the cause category's icon key.
/// <para>
/// Categories are deactivated, never deleted (RULES Section 7), so no method here removes a row. The
/// name is unique in the database (ARCHITECTURE Section 28.2 and 28.3), so a duplicate is reported as a
/// form error instead of letting the insert fail.
/// </para>
/// </summary>
public sealed class CategoryAdminService : ICategoryAdminService
{
    /// <summary>The stored column lengths (ARCHITECTURE Section 28.2 and 28.3).</summary>
    private const int MaxNameLength = 80;
    private const int MaxIconKeyLength = 40;

    /// <summary>The highest display order a form may submit; the list stays a simple ordered list.</summary>
    private const int MaxDisplayOrder = 999;

    private readonly AppDbContext _context;

    public CategoryAdminService(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<AdminCategoryList> GetListAsync(
        AdminCategoryKind kind,
        CancellationToken cancellationToken = default)
    {
        var rows = kind == AdminCategoryKind.Cause
            ? await _context.CauseCategories
                .AsNoTracking()
                .OrderBy(category => category.DisplayOrder)
                .ThenBy(category => category.Name)
                .Select(category => new AdminCategoryRow(
                    category.Id,
                    category.Name,
                    category.IconKey,
                    category.DisplayOrder,
                    category.Causes.Count(),
                    category.IsActive))
                .ToListAsync(cancellationToken)
            : await _context.ProgramCategories
                .AsNoTracking()
                .OrderBy(category => category.DisplayOrder)
                .ThenBy(category => category.Name)
                .Select(category => new AdminCategoryRow(
                    category.Id,
                    category.Name,
                    null,
                    category.DisplayOrder,
                    category.Programs.Count(),
                    category.IsActive))
                .ToListAsync(cancellationToken);

        var nextOrder = rows.Count == 0
            ? 1
            : Math.Min(rows.Max(row => row.DisplayOrder) + 1, MaxDisplayOrder);

        return new AdminCategoryList(rows, nextOrder);
    }

    /// <inheritdoc />
    public async Task<AdminCategoryEditor?> GetForEditAsync(
        AdminCategoryKind kind,
        int id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return null;
        }

        if (kind == AdminCategoryKind.Cause)
        {
            return await _context.CauseCategories
                .AsNoTracking()
                .Where(category => category.Id == id)
                .Select(category => new AdminCategoryEditor(
                    category.Id,
                    category.Name,
                    category.IconKey,
                    category.DisplayOrder,
                    category.IsActive))
                .FirstOrDefaultAsync(cancellationToken);
        }

        return await _context.ProgramCategories
            .AsNoTracking()
            .Where(category => category.Id == id)
            .Select(category => new AdminCategoryEditor(
                category.Id,
                category.Name,
                null,
                category.DisplayOrder,
                category.IsActive))
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<AdminCategorySaveResult> CreateAsync(
        AdminCategoryKind kind,
        AdminCategoryInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        var name = NormalizeName(input.Name);

        if (await NameExistsAsync(kind, name, excludedId: null, cancellationToken))
        {
            return AdminCategorySaveResult.Duplicate();
        }

        if (kind == AdminCategoryKind.Cause)
        {
            var category = new CauseCategory
            {
                Name = name,
                IconKey = IconKeyFor(kind, input.IconKey, name),
                DisplayOrder = NormalizeOrder(input.DisplayOrder),
                IsActive = input.IsActive
            };

            _context.CauseCategories.Add(category);
            await _context.SaveChangesAsync(cancellationToken);
            return AdminCategorySaveResult.Saved(category.Id);
        }

        var programCategory = new ProgramCategory
        {
            Name = name,
            DisplayOrder = NormalizeOrder(input.DisplayOrder),
            IsActive = input.IsActive
        };

        _context.ProgramCategories.Add(programCategory);
        await _context.SaveChangesAsync(cancellationToken);
        return AdminCategorySaveResult.Saved(programCategory.Id);
    }

    /// <inheritdoc />
    public async Task<AdminCategorySaveResult> UpdateAsync(
        AdminCategoryKind kind,
        int id,
        AdminCategoryInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        var name = NormalizeName(input.Name);

        if (await NameExistsAsync(kind, name, id, cancellationToken))
        {
            return AdminCategorySaveResult.Duplicate();
        }

        if (kind == AdminCategoryKind.Cause)
        {
            var category = await _context.CauseCategories
                .FirstOrDefaultAsync(found => found.Id == id, cancellationToken);

            if (category is null)
            {
                return AdminCategorySaveResult.Missing();
            }

            category.Name = name;
            // A blank icon key keeps the stored one, so renaming a category never wipes its icon.
            category.IconKey = string.IsNullOrWhiteSpace(input.IconKey)
                ? category.IconKey
                : IconKeyFor(kind, input.IconKey, name);
            category.DisplayOrder = NormalizeOrder(input.DisplayOrder);
            category.IsActive = input.IsActive;

            await _context.SaveChangesAsync(cancellationToken);
            return AdminCategorySaveResult.Saved(category.Id);
        }

        var programCategory = await _context.ProgramCategories
            .FirstOrDefaultAsync(found => found.Id == id, cancellationToken);

        if (programCategory is null)
        {
            return AdminCategorySaveResult.Missing();
        }

        programCategory.Name = name;
        programCategory.DisplayOrder = NormalizeOrder(input.DisplayOrder);
        programCategory.IsActive = input.IsActive;

        await _context.SaveChangesAsync(cancellationToken);
        return AdminCategorySaveResult.Saved(programCategory.Id);
    }

    /// <inheritdoc />
    public async Task<bool> SetActiveAsync(
        AdminCategoryKind kind,
        int id,
        bool isActive,
        CancellationToken cancellationToken = default)
    {
        if (kind == AdminCategoryKind.Cause)
        {
            var category = id <= 0
                ? null
                : await _context.CauseCategories.FirstOrDefaultAsync(found => found.Id == id, cancellationToken);

            if (category is null)
            {
                return false;
            }

            if (category.IsActive == isActive)
            {
                // A repeated submit is not an error and writes nothing.
                return true;
            }

            category.IsActive = isActive;
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        var programCategory = id <= 0
            ? null
            : await _context.ProgramCategories.FirstOrDefaultAsync(found => found.Id == id, cancellationToken);

        if (programCategory is null)
        {
            return false;
        }

        if (programCategory.IsActive == isActive)
        {
            return true;
        }

        programCategory.IsActive = isActive;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <summary>
    /// True when another category of the same kind already uses the name. SQL Server's default
    /// collation is case-insensitive, which is the same rule the unique index enforces.
    /// </summary>
    private async Task<bool> NameExistsAsync(
        AdminCategoryKind kind,
        string name,
        int? excludedId,
        CancellationToken cancellationToken) =>
        kind == AdminCategoryKind.Cause
            ? await _context.CauseCategories
                .AsNoTracking()
                .AnyAsync(category => category.Name == name && (excludedId == null || category.Id != excludedId), cancellationToken)
            : await _context.ProgramCategories
                .AsNoTracking()
                .AnyAsync(category => category.Name == name && (excludedId == null || category.Id != excludedId), cancellationToken);

    /// <summary>Trims the submitted name and applies the stored column limit.</summary>
    private static string NormalizeName(string name)
    {
        var trimmed = (name ?? string.Empty).Trim();

        return trimmed.Length <= MaxNameLength ? trimmed : trimmed[..MaxNameLength];
    }

    /// <summary>
    /// The stored icon key: lower-case words joined by hyphens ("special-needs"). A blank key on a new
    /// category falls back to the name, so the required column is never empty.
    /// </summary>
    private static string IconKeyFor(AdminCategoryKind kind, string? iconKey, string name)
    {
        if (kind != AdminCategoryKind.Cause)
        {
            return string.Empty;
        }

        var source = string.IsNullOrWhiteSpace(iconKey) ? name : iconKey;
        var builder = new StringBuilder(source.Length);
        var lastWasHyphen = false;

        foreach (var character in source.Trim().ToLowerInvariant())
        {
            if (char.IsLetterOrDigit(character))
            {
                builder.Append(character);
                lastWasHyphen = false;
            }
            else if (!lastWasHyphen && builder.Length > 0)
            {
                builder.Append('-');
                lastWasHyphen = true;
            }
        }

        var normalized = builder.ToString().TrimEnd('-');

        if (normalized.Length == 0)
        {
            normalized = "category";
        }

        return normalized.Length <= MaxIconKeyLength
            ? normalized
            : normalized[..MaxIconKeyLength].TrimEnd('-');
    }

    /// <summary>Keeps the submitted order inside the range the form allows.</summary>
    private static int NormalizeOrder(int displayOrder) => Math.Clamp(displayOrder, 0, MaxDisplayOrder);
}
