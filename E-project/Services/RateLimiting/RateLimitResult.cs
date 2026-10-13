namespace E_project.Services.RateLimiting;

/// <summary>One limit to apply to one key, used when a form has to satisfy several limits at once.</summary>
/// <param name="Policy">The approved limit.</param>
/// <param name="Key">The IP address or email address to count against; null or blank is skipped.</param>
public readonly record struct RateLimitRequest(RateLimitPolicy Policy, string? Key);

/// <summary>
/// The outcome of a rate-limit check. A blocked attempt is a normal result, not an error, so forms can
/// show the approved message instead of failing.
/// </summary>
/// <param name="Allowed">Whether the attempt may go ahead.</param>
/// <param name="PolicyName">Which limit blocked the attempt; null when it was allowed.</param>
/// <param name="RetryAfter">
/// How long until the blocking window ends; null when the attempt was allowed. Suitable for a
/// "try again" message and never stored.
/// </param>
public sealed record RateLimitResult(bool Allowed, string? PolicyName, TimeSpan? RetryAfter)
{
    public static RateLimitResult Allow() => new(true, null, null);

    public static RateLimitResult Block(string policyName, TimeSpan retryAfter) =>
        new(false, policyName, retryAfter);
}
