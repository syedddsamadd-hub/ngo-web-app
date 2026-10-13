namespace E_project.Services.RateLimiting;

/// <summary>
/// One approved submission limit (ARCHITECTURE Section 29). The numbers live here so that no form or
/// controller carries its own copy of a limit, and so a limit can only be changed in one place.
/// </summary>
/// <param name="Name">Short name used for the counter key and for safe logs (never the IP or email).</param>
/// <param name="Limit">How many attempts are allowed inside the window.</param>
/// <param name="Window">How long one window lasts, counted from the first attempt for that key.</param>
public sealed record RateLimitPolicy(string Name, int Limit, TimeSpan Window)
{
    /// <summary>Query form: at most 5 queries per hour per IP address.</summary>
    public static RateLimitPolicy QueryPerIpAddress { get; } = new("query-ip", 5, TimeSpan.FromHours(1));

    /// <summary>Query form: at most 3 queries per day per email address.</summary>
    public static RateLimitPolicy QueryPerEmailAddress { get; } = new("query-email", 3, TimeSpan.FromDays(1));

    /// <summary>Newsletter signup: at most 5 attempts per hour per IP address.</summary>
    public static RateLimitPolicy NewsletterPerIpAddress { get; } = new("newsletter-ip", 5, TimeSpan.FromHours(1));

    /// <summary>Password reset requests: at most 3 per hour per email address.</summary>
    public static RateLimitPolicy PasswordResetPerEmailAddress { get; } = new("reset-email", 3, TimeSpan.FromHours(1));

    /// <summary>Password reset requests: at most 10 per hour per IP address.</summary>
    public static RateLimitPolicy PasswordResetPerIpAddress { get; } = new("reset-ip", 10, TimeSpan.FromHours(1));

    /// <summary>
    /// Friend invitations: at most 5 per user per 24 hours. The second invitation rule, "the same
    /// recipient at most once every 7 days", is checked against the recorded <c>FriendInvitation</c> rows
    /// by the invitation service (P3-13), because those rows already hold that history.
    /// </summary>
    public static RateLimitPolicy InvitationPerUser { get; } = new("invitation-user", 5, TimeSpan.FromDays(1));
}
