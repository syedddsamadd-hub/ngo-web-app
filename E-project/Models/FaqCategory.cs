namespace E_project.Models;

/// <summary>
/// A Help Centre FAQ category (ARCHITECTURE Sections 24.3 and 28.4).
/// A category may be permanently deleted only when it has no FAQs; otherwise it is unpublished.
/// </summary>
public class FaqCategory
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }

    public bool IsPublished { get; set; } = true;

    public ICollection<Faq> Faqs { get; set; } = new List<Faq>();
}
