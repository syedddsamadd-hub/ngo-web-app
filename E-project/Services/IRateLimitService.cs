using E_project.Services.RateLimiting;

namespace E_project.Services;

/// <summary>
/// The only place form submission limits are counted (ARCHITECTURE Sections 24.5 and 29; RULES 9).
/// Counters live in memory and expire with their window, so no IP address or email address is written to
/// the database. Sign-in lockout is separate and stays with ASP.NET Core Identity.
/// </summary>
public interface IRateLimitService
{
    /// <summary>
    /// Counts one attempt against a single limit. An attempt that is over the limit is refused without
    /// being counted, so repeated blocked attempts never extend the window.
    /// </summary>
    RateLimitResult TryConsume(RateLimitPolicy policy, string? key);

    /// <summary>
    /// Applies several limits together, as the query form (per IP and per email) and password reset
    /// (per email and per IP) require. The attempt is counted against every limit only when all of them
    /// allow it, so a refused attempt does not spend the other counters.
    /// </summary>
    RateLimitResult TryConsume(IReadOnlyList<RateLimitRequest> requests);
}
