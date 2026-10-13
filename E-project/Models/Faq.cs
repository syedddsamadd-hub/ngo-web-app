namespace E_project.Models;

/// <summary>
/// A Help Centre question and answer (ARCHITECTURE Sections 24.3 and 28.4).
/// Answers are plain text. Only published records are shown publicly, and
/// <see cref="IsCommon"/> marks the small Common Questions set.
/// </summary>
public class Faq
{
    public int Id { get; set; }

    public int FaqCategoryId { get; set; }

    public string Question { get; set; } = string.Empty;

    public string Answer { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }

    public bool IsPublished { get; set; } = true;

    public bool IsCommon { get; set; }

    public FaqCategory FaqCategory { get; set; } = null!;
}
