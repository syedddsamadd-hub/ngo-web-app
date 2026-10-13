namespace E_project.Models;

/// <summary>
/// Contact details shared by the navbar, footer, and Contact Us page
/// (ARCHITECTURE Sections 6.2 and 28.4). A single record.
/// </summary>
public class SiteContact
{
    public int Id { get; set; }

    public string Address { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string OfficeHours { get; set; } = string.Empty;

    public DateTimeOffset UpdatedAtUtc { get; set; }
}
