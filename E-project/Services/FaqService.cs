using System.Text;
using E_project.Data;
using E_project.Services.Help;
using Microsoft.EntityFrameworkCore;

namespace E_project.Services;

/// <summary>
/// Reads the public Help Centre (DESIGN 6.2; ARCHITECTURE Sections 10, 24.3, and 24.4). FAQ content is
/// Admin-entered; only published categories and published FAQs are exposed, in the Admin's order, and the
/// public search runs on the server with the approved 2-to-100-character term and 20-result cap.
/// </summary>
public sealed class FaqService : IFaqService
{
    /// <summary>The Common Questions group holds at most three items (ARCHITECTURE Section 24.2).</summary>
    private const int CommonQuestionLimit = 3;

    /// <summary>A search returns at most 20 FAQs (ARCHITECTURE Section 24.4).</summary>
    private const int SearchLimit = 20;

    private readonly AppDbContext _context;

    public FaqService(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<HelpContent> GetContentAsync(CancellationToken cancellationToken = default)
    {
        // One query for the categories with their published FAQs; the projection keeps the admin order and
        // avoids loading unpublished rows at all (ARCHITECTURE Section 24.3).
        var categories = await _context.FaqCategories
            .AsNoTracking()
            .Where(category => category.IsPublished)
            .OrderBy(category => category.DisplayOrder)
            .ThenBy(category => category.Name)
            .Select(category => new
            {
                category.Name,
                Faqs = category.Faqs
                    .Where(faq => faq.IsPublished)
                    .OrderBy(faq => faq.DisplayOrder)
                    .ThenBy(faq => faq.Id)
                    .Select(faq => new { faq.Id, faq.Question, faq.Answer })
                    .ToList()
            })
            .ToListAsync(cancellationToken);

        var groups = categories
            .Where(category => category.Faqs.Count > 0)
            .Select(category => new FaqGroup(
                category.Name,
                GroupAnchor(category.Name),
                category.Faqs
                    .Select(faq => new FaqItem(faq.Id, faq.Question, faq.Answer))
                    .ToList()))
            .ToList();

        // The Common Questions set follows the same published-only rule and keeps the Admin's order.
        var common = await _context.Faqs
            .AsNoTracking()
            .Where(faq => faq.IsPublished && faq.IsCommon && faq.FaqCategory.IsPublished)
            .OrderBy(faq => faq.FaqCategory.DisplayOrder)
            .ThenBy(faq => faq.FaqCategory.Name)
            .ThenBy(faq => faq.DisplayOrder)
            .ThenBy(faq => faq.Id)
            .Take(CommonQuestionLimit)
            .Select(faq => new FaqItem(faq.Id, faq.Question, faq.Answer))
            .ToListAsync(cancellationToken);

        return new HelpContent(groups, common);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<FaqItem>> SearchAsync(
        string term,
        CancellationToken cancellationToken = default)
    {
        var trimmed = term.Trim();

        if (trimmed.Length < 2)
        {
            return Array.Empty<FaqItem>();
        }

        // Contains runs on the server and EF escapes the LIKE wildcards, so "%" and "_" are matched
        // literally instead of turning the term into a pattern.
        return await _context.Faqs
            .AsNoTracking()
            .Where(faq => faq.IsPublished
                && faq.FaqCategory.IsPublished
                && (faq.Question.Contains(trimmed) || faq.Answer.Contains(trimmed)))
            .OrderBy(faq => faq.FaqCategory.DisplayOrder)
            .ThenBy(faq => faq.FaqCategory.Name)
            .ThenBy(faq => faq.DisplayOrder)
            .ThenBy(faq => faq.Id)
            .Take(SearchLimit)
            .Select(faq => new FaqItem(faq.Id, faq.Question, faq.Answer))
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// The in-page anchor of a category group, derived from its Admin-entered name so the approved
    /// Donors/NGOs/Partners cards can jump to it (DESIGN 6.2).
    /// </summary>
    private static string GroupAnchor(string name)
    {
        var builder = new StringBuilder(name.Length);
        var previousWasDash = false;

        foreach (var character in name.Trim().ToLowerInvariant())
        {
            if (char.IsLetterOrDigit(character))
            {
                builder.Append(character);
                previousWasDash = false;
            }
            else if (!previousWasDash && builder.Length > 0)
            {
                builder.Append('-');
                previousWasDash = true;
            }
        }

        var slug = builder.ToString().TrimEnd('-');

        return slug.Length == 0 ? "faq-group" : $"faq-group-{slug}";
    }
}
