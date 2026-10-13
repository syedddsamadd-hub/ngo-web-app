namespace E_project.Models;

/// <summary>Outcome of an invitation email attempt.</summary>
public enum InvitationStatus
{
    Sent = 1,
    Failed = 2
}

/// <summary>
/// A record of one Give-AID invitation email (ARCHITECTURE Sections 11 and 28.3).
/// The optional message is plain text, up to 300 characters, and HTML-encoded in the email.
/// </summary>
public class FriendInvitation
{
    public int Id { get; set; }

    public string SenderUserId { get; set; } = string.Empty;

    public string RecipientEmail { get; set; } = string.Empty;

    public string? Message { get; set; }

    public InvitationStatus Status { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }

    public ApplicationUser SenderUser { get; set; } = null!;
}
