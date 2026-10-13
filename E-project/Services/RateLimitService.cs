using E_project.Services.RateLimiting;
using Microsoft.Extensions.Caching.Memory;

namespace E_project.Services;

/// <summary>
/// In-memory form rate limiting (ARCHITECTURE Section 29). Each key gets a fixed window that starts at
/// its first attempt and expires with the cache entry, so nothing is persisted and memory stays bounded
/// by the traffic of the current windows.
/// <para>
/// Keys are the raw IP address or email address held in memory only for the length of the window
/// (owner decision, TASKS P0-10); they are trimmed and case-folded so that "User@Example.com" and
/// "user@example.com " cannot be used to dodge a limit.
/// </para>
/// </summary>
public sealed class RateLimitService : IRateLimitService
{
    private readonly IMemoryCache _cache;

    public RateLimitService(IMemoryCache cache)
    {
        _cache = cache;
    }

    /// <inheritdoc />
    public RateLimitResult TryConsume(RateLimitPolicy policy, string? key) =>
        TryConsume(new[] { new RateLimitRequest(policy, key) });

    /// <inheritdoc />
    public RateLimitResult TryConsume(IReadOnlyList<RateLimitRequest> requests)
    {
        ArgumentNullException.ThrowIfNull(requests);

        // Resolve the window for every limit that has something to key on; a limit with no key (a missing
        // email, or an IP address the server could not read) cannot be applied and is skipped.
        var windows = new List<(RateLimitPolicy Policy, Window Window)>(requests.Count);
        foreach (var request in requests)
        {
            var key = NormaliseKey(request.Key);
            if (key is null)
            {
                continue;
            }

            windows.Add((request.Policy, GetWindow(request.Policy, key)));
        }

        // Count against each limit in turn, undoing the earlier counts if a later limit refuses the
        // attempt: a blocked attempt must not spend the counters it passed.
        var consumed = new List<Window>(windows.Count);
        foreach (var (policy, window) in windows)
        {
            var blocked = false;
            lock (window)
            {
                if (window.Count >= policy.Limit)
                {
                    blocked = true;
                }
                else
                {
                    window.Count++;
                    consumed.Add(window);
                }
            }

            if (!blocked)
            {
                continue;
            }

            foreach (var undo in consumed)
            {
                lock (undo)
                {
                    undo.Count--;
                }
            }

            return RateLimitResult.Block(policy.Name, RetryAfter(window));
        }

        return RateLimitResult.Allow();
    }

    private static TimeSpan RetryAfter(Window window)
    {
        var remaining = window.EndsAt - DateTimeOffset.UtcNow;
        return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
    }

    private Window GetWindow(RateLimitPolicy policy, string key)
    {
        // The policy name is part of the cache key, so the same value is counted separately per limit.
        var cacheKey = $"{policy.Name}|{key}";

        return _cache.GetOrCreate(cacheKey, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = policy.Window;
            return new Window { EndsAt = DateTimeOffset.UtcNow + policy.Window };
        })!;
    }

    /// <summary>Trims and case-folds a key, or returns null when there is nothing to count.</summary>
    private static string? NormaliseKey(string? key) =>
        string.IsNullOrWhiteSpace(key) ? null : key.Trim().ToLowerInvariant();

    /// <summary>One window's running count and the moment it expires.</summary>
    private sealed class Window
    {
        public int Count;

        public DateTimeOffset EndsAt;
    }
}
