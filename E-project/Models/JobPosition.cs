namespace E_project.Models;

/// <summary>
/// An open position shown on the Career With Us page (ARCHITECTURE Sections 6.2 and 28.4).
/// May be permanently deleted by the Admin (RULES Section 7).
/// </summary>
public class JobPosition
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string EmploymentType { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public string Summary { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; } = true;
}
