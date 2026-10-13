namespace E_project.Models;

/// <summary>
/// A team member shown on the Our Team page (ARCHITECTURE Sections 6.2 and 28.4).
/// May be permanently deleted by the Admin (RULES Section 7).
/// </summary>
public class TeamMember
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public string Bio { get; set; } = string.Empty;

    public string? PhotoPath { get; set; }

    public string GroupName { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; } = true;
}
