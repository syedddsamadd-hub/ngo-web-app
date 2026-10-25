using E_project.Data;
using E_project.Helpers;
using E_project.Models;
using E_project.Services.Help;
using Microsoft.EntityFrameworkCore;

namespace E_project.Services;

/// <summary>
/// The Admin side of the Help Centre (DESIGN 8.10; TASKS P5-11). Every Admin read and write of the two FAQ
/// tables lives here; the public Help Centre reads the same rows through <see cref="IFaqService"/>.
/// <para>
/// The FAQ list follows the public order (display order, then key) and is paged at 15 rows (ARCHITECTURE
/// Section 29). A category may be permanently deleted only while it has no FAQs (RULES Section 7); an FAQ
/// may always be deleted permanently, because that rule names FAQs. Nothing here changes the public page
/// beyond the rows it stores, so one save is visible on the next request.
/// </para>
/// </summary>
public sealed class AdminFaqService : IAdminFaqService
{
    /// <summary>The Admin list page size (ARCHITECTURE Section 29 allows 10 to 20).</summary>
    private const int PageSize = 15;

    /// <summary>The highest display order the form accepts, matching the view models.</summary>
    private const int MaxDisplayOrder = 999;

    private readonly AppDbContext _context;

    public AdminFaqService(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<AdminFaqListing> GetFaqsAsync(
        AdminFaqQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var search = string.IsNullOrWhiteSpace(query.Search) ? null : query.Search.Trim();

        var faqs = _context.Faqs.AsNoTracking();

        if (search is not null)
        {
            faqs = faqs.Where(faq => faq.Question.Contains(search));
        }

        faqs = query.Status switch
        {
            AdminFaqStatusFilter.Published => faqs.Where(faq => faq.IsPublished),
            AdminFaqStatusFilter.Unpublished => faqs.Where(faq => !faq.IsPublished),
            _ => faqs
        };

        if (query.CategoryId is int categoryId)
        {
            faqs = faqs.Where(faq => faq.FaqCategoryId == categoryId);
        }

        var totalCount = await faqs.CountAsync(cancellationToken);
        var totalItemCount = await _context.Faqs.AsNoTracking().CountAsync(cancellationToken);

        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));
        var page = Math.Clamp(query.Page, 1, totalPages);

        // The public Help Centre orders a category's questions by display order and then key, so the Admin
        // list shows the same order instead of a second reading.
        var rows = await faqs
            .OrderBy(faq => faq.DisplayOrder)
            .ThenBy(faq => faq.Id)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .Select(faq => new AdminFaqRow(
                faq.Id,
                faq.Question,
                faq.FaqCategory.Name,
                faq.IsCommon,
                faq.DisplayOrder,
                faq.IsPublished))
            .ToListAsync(cancellationToken);

        return new AdminFaqListing(
            new PagedResult<AdminFaqRow>(rows, page, PageSize, totalCount),
            search,
            query.Status,
            query.CategoryId,
            totalItemCount);
    }

    /// <inheritdoc />
    public async Task<AdminFaqEditor?> GetFaqAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return null;
        }

        return await _context.Faqs
            .AsNoTracking()
            .Where(faq => faq.Id == id)
            .Select(faq => new AdminFaqEditor(
                faq.Id,
                faq.Question,
                faq.Answer,
                faq.FaqCategoryId,
                faq.DisplayOrder,
                faq.IsPublished,
                faq.IsCommon))
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<AdminFaqFormOptions> GetFormOptionsAsync(CancellationToken cancellationToken = default)
    {
        var categories = await _context.FaqCategories
            .AsNoTracking()
            .OrderBy(category => category.DisplayOrder)
            .ThenBy(category => category.Name)
            .ThenBy(category => category.Id)
            .Select(category => new AdminFaqCategoryOption(
                category.Id,
                category.Name,
                category.IsPublished))
            .ToListAsync(cancellationToken);

        return new AdminFaqFormOptions(categories, await NextFaqOrderAsync(cancellationToken));
    }

    /// <inheritdoc />
    public async Task<AdminFaqSaveResult> CreateFaqAsync(
        AdminFaqInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (!await _context.FaqCategories.AnyAsync(
                category => category.Id == input.FaqCategoryId,
                cancellationToken))
        {
            return AdminFaqSaveResult.RefusedCategory();
        }

        var faq = new Faq
        {
            Question = input.Question.Trim(),
            Answer = input.Answer.Trim(),
            FaqCategoryId = input.FaqCategoryId,
            DisplayOrder = input.DisplayOrder,
            IsPublished = input.IsPublished,
            IsCommon = input.IsCommon
        };

        _context.Faqs.Add(faq);
        await _context.SaveChangesAsync(cancellationToken);

        return AdminFaqSaveResult.Saved(faq.Id);
    }

    /// <inheritdoc />
    public async Task<AdminFaqSaveResult> UpdateFaqAsync(
        int id,
        AdminFaqInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        var faq = id <= 0
            ? null
            : await _context.Faqs.FirstOrDefaultAsync(found => found.Id == id, cancellationToken);

        if (faq is null)
        {
            return AdminFaqSaveResult.Missing();
        }

        if (!await _context.FaqCategories.AnyAsync(
                category => category.Id == input.FaqCategoryId,
                cancellationToken))
        {
            return AdminFaqSaveResult.RefusedCategory();
        }

        faq.Question = input.Question.Trim();
        faq.Answer = input.Answer.Trim();
        faq.FaqCategoryId = input.FaqCategoryId;
        faq.DisplayOrder = input.DisplayOrder;
        faq.IsPublished = input.IsPublished;
        faq.IsCommon = input.IsCommon;

        await _context.SaveChangesAsync(cancellationToken);
        return AdminFaqSaveResult.Saved(faq.Id);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteFaqAsync(int id, CancellationToken cancellationToken = default)
    {
        var faq = id <= 0
            ? null
            : await _context.Faqs.FirstOrDefaultAsync(found => found.Id == id, cancellationToken);

        if (faq is null)
        {
            return false;
        }

        _context.Faqs.Remove(faq);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> SetFaqPublishedAsync(
        int id,
        bool isPublished,
        CancellationToken cancellationToken = default)
    {
        var faq = id <= 0
            ? null
            : await _context.Faqs.FirstOrDefaultAsync(found => found.Id == id, cancellationToken);

        if (faq is null)
        {
            return false;
        }

        faq.IsPublished = isPublished;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <inheritdoc />
    public async Task<AdminFaqCategoryListing> GetCategoriesAsync(
        CancellationToken cancellationToken = default)
    {
        var rows = await _context.FaqCategories
            .AsNoTracking()
            .OrderBy(category => category.DisplayOrder)
            .ThenBy(category => category.Name)
            .ThenBy(category => category.Id)
            .Select(category => new AdminFaqCategoryRow(
                category.Id,
                category.Name,
                category.DisplayOrder,
                category.Faqs.Count,
                category.IsPublished,
                category.Faqs.Count == 0))
            .ToListAsync(cancellationToken);

        var highest = await _context.FaqCategories
            .AsNoTracking()
            .MaxAsync(category => (int?)category.DisplayOrder, cancellationToken);

        return new AdminFaqCategoryListing(rows, NextOrder(highest));
    }

    /// <inheritdoc />
    public async Task<AdminFaqCategoryEditor?> GetCategoryAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return null;
        }

        return await _context.FaqCategories
            .AsNoTracking()
            .Where(category => category.Id == id)
            .Select(category => new AdminFaqCategoryEditor(
                category.Id,
                category.Name,
                category.DisplayOrder,
                category.IsPublished))
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<int> CreateCategoryAsync(
        AdminFaqCategoryInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        var category = new FaqCategory
        {
            Name = input.Name.Trim(),
            DisplayOrder = input.DisplayOrder,
            IsPublished = input.IsPublished
        };

        _context.FaqCategories.Add(category);
        await _context.SaveChangesAsync(cancellationToken);

        return category.Id;
    }

    /// <inheritdoc />
    public async Task<bool> UpdateCategoryAsync(
        int id,
        AdminFaqCategoryInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        var category = id <= 0
            ? null
            : await _context.FaqCategories.FirstOrDefaultAsync(found => found.Id == id, cancellationToken);

        if (category is null)
        {
            return false;
        }

        category.Name = input.Name.Trim();
        category.DisplayOrder = input.DisplayOrder;
        category.IsPublished = input.IsPublished;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> SetCategoryPublishedAsync(
        int id,
        bool isPublished,
        CancellationToken cancellationToken = default)
    {
        var category = id <= 0
            ? null
            : await _context.FaqCategories.FirstOrDefaultAsync(found => found.Id == id, cancellationToken);

        if (category is null)
        {
            return false;
        }

        category.IsPublished = isPublished;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <inheritdoc />
    public async Task<AdminFaqCategoryDeleteOutcome> DeleteCategoryAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var category = id <= 0
            ? null
            : await _context.FaqCategories.FirstOrDefaultAsync(found => found.Id == id, cancellationToken);

        if (category is null)
        {
            return AdminFaqCategoryDeleteOutcome.NotFound;
        }

        // RULES Section 7: an FAQ category is deleted only when it has no FAQs; otherwise it is unpublished.
        // The check runs here as well as in the view, so a crafted POST cannot orphan a question.
        if (await _context.Faqs.AnyAsync(faq => faq.FaqCategoryId == id, cancellationToken))
        {
            return AdminFaqCategoryDeleteOutcome.NotEmpty;
        }

        _context.FaqCategories.Remove(category);
        await _context.SaveChangesAsync(cancellationToken);
        return AdminFaqCategoryDeleteOutcome.Deleted;
    }

    /// <summary>The next free FAQ display order, capped at the form's ceiling.</summary>
    private async Task<int> NextFaqOrderAsync(CancellationToken cancellationToken)
    {
        var highest = await _context.Faqs
            .AsNoTracking()
            .MaxAsync(faq => (int?)faq.DisplayOrder, cancellationToken);

        return NextOrder(highest);
    }

    /// <summary>One past the highest stored order, never above the form's ceiling.</summary>
    private static int NextOrder(int? highest) =>
        Math.Min((highest ?? 0) + 1, MaxDisplayOrder);
}
