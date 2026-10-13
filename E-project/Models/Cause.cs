namespace E_project.Models;

/// <summary>
/// A donation target that belongs to one NGO and one cause category
/// (ARCHITECTURE Sections 6.2 and 28.2). Soft-deleted through <see cref="IsActive"/>.
/// The raised amount is computed from successful donations and is not stored.
/// </summary>
public class Cause
{
    public int Id { get; set; }

    public int NgoId { get; set; }

    public int CauseCategoryId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    /// <summary>One point per line; plain text only.</summary>
    public string? HowItHelps { get; set; }

    public decimal TargetAmount { get; set; }

    public string? ImagePath { get; set; }

    public bool IsFeatured { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTimeOffset CreatedAtUtc { get; set; }

    public NGO Ngo { get; set; } = null!;

    public CauseCategory CauseCategory { get; set; } = null!;

    public ICollection<Donation> Donations { get; set; } = new List<Donation>();
}
