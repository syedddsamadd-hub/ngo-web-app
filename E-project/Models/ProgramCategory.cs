namespace E_project.Models;

/// <summary>
/// A programme area (ARCHITECTURE Sections 6.2 and 28.3). Deactivated rather than deleted
/// (RULES Section 7). Seeded with Education, Health Care, Specially Challenged Children,
/// Welfare, Fundraising Events, and Other.
/// </summary>
public class ProgramCategory
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<NgoProgram> Programs { get; set; } = new List<NgoProgram>();
}
