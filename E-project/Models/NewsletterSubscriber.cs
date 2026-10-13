namespace E_project.Models;

/// <summary>
/// A newsletter subscriber (ARCHITECTURE Sections 12.5 and 28.4). The address is stored
/// lowercase with a unique index; subscribers are never deleted, only deactivated.
/// </summary>
public class NewsletterSubscriber
{
    public int Id { get; set; }

    public string Email { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTimeOffset SubscribedAtUtc { get; set; }

    public DateTimeOffset? UnsubscribedAtUtc { get; set; }

    /// <summary>Random, unique token used by the unsubscribe link.</summary>
    public string UnsubscribeToken { get; set; } = string.Empty;
}
