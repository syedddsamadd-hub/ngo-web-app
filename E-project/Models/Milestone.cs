namespace E_project.Models;

/// <summary>
/// An achievement milestone shown on the Our Achievements page
/// (ARCHITECTURE Sections 6.2 and 28.4). May be permanently deleted by the Admin.
/// </summary>
public class Milestone
{
    public int Id { get; set; }

    public int Year { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; } = true;
}
