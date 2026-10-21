using E_project.Services.Help;

namespace E_project.Services;

/// <summary>
/// Reads the public Help Centre (DESIGN 6.2; ARCHITECTURE Sections 10 and 24). Only published categories
/// and published FAQs are ever returned, and the Admin's display order is preserved (ARCHITECTURE
/// Section 24.3).
/// </summary>
public interface IFaqService
{
    /// <summary>
    /// The published FAQ categories with their published questions, plus the Common Questions set
    /// (at most three items, ARCHITECTURE Section 24.2).
    /// </summary>
    /// <param name="cancellationToken">The request cancellation token.</param>
    Task<HelpContent> GetContentAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Published FAQs whose question or answer contains the term, at most 20 results
    /// (ARCHITECTURE Section 24.4). Case-insensitivity comes from the database collation, so the same
    /// term behaves the same on every request.
    /// </summary>
    /// <param name="term">The trimmed search term (2 to 100 characters).</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    Task<IReadOnlyList<FaqItem>> SearchAsync(string term, CancellationToken cancellationToken = default);
}
