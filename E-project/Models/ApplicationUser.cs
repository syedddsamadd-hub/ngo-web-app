using Microsoft.AspNetCore.Identity;

namespace E_project.Models;

/// <summary>
/// Application user (ARCHITECTURE Sections 7.1 and 28.1).
/// Full Name, email, and password are supplied at registration; the remaining profile fields
/// are collected on the Complete Profile page after the first sign-in, so they stay nullable
/// until <see cref="ProfileCompletedAtUtc"/> is set. Column lengths and indexes are configured
/// in P0-04.
/// </summary>
public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;

    public string? Address { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public string? Profession { get; set; }

    /// <summary>
    /// Set when the Complete Profile step is saved. The step is shown only until it is set.
    /// </summary>
    public DateTimeOffset? ProfileCompletedAtUtc { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }

    public ICollection<Donation> Donations { get; set; } = new List<Donation>();

    public ICollection<ProgramInterest> ProgramInterests { get; set; } = new List<ProgramInterest>();

    public ICollection<FriendInvitation> FriendInvitations { get; set; } = new List<FriendInvitation>();

    public ICollection<ContactQuery> ContactQueries { get; set; } = new List<ContactQuery>();
}
