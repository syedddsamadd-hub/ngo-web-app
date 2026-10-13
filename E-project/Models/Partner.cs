namespace E_project.Models;

/// <summary>
/// A corporate partner or supporter (ARCHITECTURE Sections 6.2 and 28.4).
/// May be permanently deleted by the Admin (POST + anti-forgery, RULES Section 7).
/// </summary>
public class Partner
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string LogoPath { get; set; } = string.Empty;

    /// <summary>Absolute http or https link only.</summary>
    public string? WebsiteUrl { get; set; }

    public string Description { get; set; } = string.Empty;

    public string PartnershipType { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTimeOffset CreatedAtUtc { get; set; }
}
