namespace E_project.Models;

/// <summary>
/// A programme or event that belongs to one NGO (ARCHITECTURE Sections 6.2 and 28.3).
/// Named <c>NgoProgram</c> so it does not clash with the applicat
/// ion's <c>Program</c> class;
/// related names keep the word "Program" and the foreign key stays <c>ProgramId</c>.
/// Soft-deleted through <see cref="IsActive"/>.
/// </summary>
public class NgoProgram
{
    public int Id { get; set; }

    public int NgoId { get; set; }

    public int ProgramCategoryId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Overview { get; set; } = string.Empty;

    /// <summary>One goal per line; plain text only.</summary>
    public string Goals { get; set; } = string.Empty;

    public string WhoItHelps { get; set; } = string.Empty;

    /// <summary>One activity per line; plain text only.</summary>
    public string Activities { get; set; } = string.Empty;

    public DateOnly StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public string Location { get; set; } = string.Empty;

    public string? ImagePath { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTimeOffset CreatedAtUtc { get; set; }

    public NGO Ngo { get; set; } = null!;

    public ProgramCategory ProgramCategory { get; set; } = null!;

    public ICollection<ProgramInterest> Interests { get; set; } = new List<ProgramInterest>();

    public ICollection<GalleryItem> GalleryItems { get; set; } = new List<GalleryItem>();
}
