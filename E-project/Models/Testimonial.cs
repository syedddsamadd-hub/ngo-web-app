namespace E_project.Models;

/// <summary>
/// A testimonial visitors send from the Contact page and an Admin moderates (ARCHITECTURE Sections 6.2
/// and 28.4). A submission is stored hidden (<see cref="IsActive"/> is <c>false</c>) and only appears on
/// the site once an Admin shows it; shown records are ordered by <see cref="DisplayOrder"/>.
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
