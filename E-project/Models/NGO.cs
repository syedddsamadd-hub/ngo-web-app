namespace E_project.Models;

/// <summary>
/// An NGO listed on the platform (ARCHITECTURE Sections 6.2 and 28.2).
/// Soft-deleted through <see cref="IsActive"/>; never permanently deleted.
/// </summary>
public class NGO
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string? LogoPath { get; set; }

    public string? CoverImagePath { get; set; }

    public string ContactEmail { get; set; } = string.Empty;

    public string ContactPhone { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string Province { get; set; } = string.Empty;

    public string? RegistrationNumber { get; set; }

    public string? WebsiteUrl { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTimeOffset CreatedAtUtc { get; set; }

    public ICollection<Cause> Causes { get; set; } = new List<Cause>();

    public ICollection<NgoProgram> Programs { get; set; } = new List<NgoProgram>();

    public ICollection<GalleryItem> GalleryItems { get; set; } = new List<GalleryItem>();
}
