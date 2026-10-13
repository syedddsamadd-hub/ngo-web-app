namespace E_project.Models;

/// <summary>
/// A user's participation interest (ARCHITECTURE Sections 12 and 28.3).
/// Withdrawing sets <see cref="ProgramInterestStatus.Withdrawn"/>; the record is never deleted,
/// and showing interest again sets the status back to Active.
/// </summary>
public enum ProgramInterestStatus
{
    Active = 1,
    Withdrawn = 2
}

/// <summary>
/// A non-binding interest submission for one upcoming programme
/// (ARCHITECTURE Sections 12 and 28.3). Unique per user and programme.
/// </summary>
public class ProgramInterest
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;

    public int ProgramId { get; set; }

    public ProgramInterestStatus Status { get; set; } = ProgramInterestStatus.Active;

    public DateTimeOffset CreatedAtUtc { get; set; }

    public DateTimeOffset? WithdrawnAtUtc { get; set; }

    public ApplicationUser User { get; set; } = null!;

    public NgoProgram Program { get; set; } = null!;
}
