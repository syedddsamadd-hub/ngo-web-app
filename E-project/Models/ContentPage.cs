namespace E_project.Models;

/// <summary>
/// Editable public content (ARCHITECTURE Sections 6.2 and 28.4), identified by a unique slug
/// such as <c>what-we-do</c>, <c>our-mission</c>, <c>our-supporters</c>, or <c>read-about-us</c>.
/// Plain text only; never rendered as raw HTML.
/// </summary>
public class ContentPage
{
    public int Id { get; set; }

    public string Slug { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Summary { get; set; } = string.Empty;

    public string Body { get; set; } = string.Empty;

    public DateTimeOffset UpdatedAtUtc { get; set; }
}
