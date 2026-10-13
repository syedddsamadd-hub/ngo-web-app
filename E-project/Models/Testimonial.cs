namespace E_project.Models;

/// <summary>
/// An Admin-entered testimonial shown on Home (ARCHITECTURE Sections 6.2 and 28.4).
/// There is no public submission and no fabricated content; only active records are shown,
/// ordered by <see cref="DisplayOrder"/>.
/// </summary>
public class Testimonial
{
    public int Id { get; set; }

    public string AuthorName { get; set; } = string.Empty;

    public string RoleOrOrganization { get; set; } = string.Empty;

    public string Quote { get; set; } = string.Empty;

    public string? AvatarPath { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTimeOffset CreatedAtUtc { get; set; }
}
