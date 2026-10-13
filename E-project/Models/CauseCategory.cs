namespace E_project.Models;

/// <summary>
/// A theme a cause belongs to (ARCHITECTURE Sections 6.2 and 28.2).
/// Deactivated rather than deleted (RULES Section 7).
/// </summary>
public class CauseCategory
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string IconKey { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Cause> Causes { get; set; } = new List<Cause>();
}
