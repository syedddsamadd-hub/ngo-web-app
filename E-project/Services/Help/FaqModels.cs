namespace E_project.Services.Help;

/// <summary>
/// One Help Centre FAQ (ARCHITECTURE Section 28.4). The answer is plain text and is always rendered
/// encoded; <see cref="Anchor"/> is the in-page deep link the Common Questions and search results use.
/// </summary>
/// <param name="Id">The FAQ key.</param>
/// <param name="Question">The question shown as the disclosure summary.</param>
/// <param name="Answer">The full plain-text answer.</param>
public sealed record FaqItem(int Id, string Question, string Answer)
{
    /// <summary>The stable in-page target used by category cards, Common Questions, and search results.</summary>
    public string Anchor => $"faq-{Id}";
}

/// <summary>
/// One FAQ category with its published questions, ordered for the accordion (DESIGN 6.2; ARCHITECTURE
/// Sections 24.3 and 28.4). A category with no published FAQ is not returned.
/// </summary>
/// <param name="Name">The category title (Donors, NGOs, Partners, and so on).</param>
/// <param name="Anchor">The group's in-page target, derived from the category name.</param>
/// <param name="Items">The published FAQs in display order.</param>
public sealed record FaqGroup(string Name, string Anchor, IReadOnlyList<FaqItem> Items);

/// <summary>
/// The Help Centre content (DESIGN 6.2; ARCHITECTURE Section 24.2): the published categories with their
/// questions, and the Common Questions set (at most three).
/// </summary>
/// <param name="Groups">The published categories, in display order.</param>
/// <param name="CommonQuestions">The flagged common questions, in category and display order.</param>
public sealed record HelpContent(
    IReadOnlyList<FaqGroup> Groups,
    IReadOnlyList<FaqItem> CommonQuestions);
