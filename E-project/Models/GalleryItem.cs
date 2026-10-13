namespace E_project.Models;

/// <summary>
/// A programme or activity image with its story (ARCHITECTURE Sections 6.2 and 28.4).
/// Entered by the Admin only; may be permanently deleted, and its local file is removed
/// safely (RULES Sections 7 and 14).
/// </summary>
public class GalleryItem
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string ShortDescription { get; set; } = string.Empty;

    public string DetailedDescription { get; set; } = string.Empty;

    public int NgoId { get; set; }

    public int? ProgramId { get; set; }

    /// <summary>Shown publicly as the month and year.</summary>
    public DateOnly EventDate { get; set; }

    public string Location { get; set; } = string.Empty;

    public string ImagePath { get; set; } = string.Empty;

    public bool ShowInCarousel { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }

    public NGO Ngo { get; set; } = null!;

    public NgoProgram? Program { get; set; }
}
