namespace E_project.Models;

/// <summary>Where a query sits in the Admin reply workflow.</summary>
public enum ContactQueryStatus
{
    New = 1,
    Replied = 2,
    Closed = 3
}

/// <summary>
/// A guest or user query raised through the Query Form (ARCHITECTURE Sections 24.5 and 28.4).
/// Queries are never deleted. A query raised while signed in is linked to the user's account;
/// guest queries have no user. The message body is never logged.
/// </summary>
public class ContactQuery
{
    public int Id { get; set; }

    public string? UserId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? Phone { get; set; }

    public string Subject { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public ContactQueryStatus Status { get; set; } = ContactQueryStatus.New;

    public string? ReplyText { get; set; }

    public DateTimeOffset? RepliedAtUtc { get; set; }

    public string? RepliedByUserId { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }

    public ApplicationUser? User { get; set; }

    public ApplicationUser? RepliedByUser { get; set; }
}
