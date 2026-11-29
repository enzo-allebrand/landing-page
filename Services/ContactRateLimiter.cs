using System.Collections.Concurrent;
using System.Threading.RateLimiting;

namespace EnzoAllebrand.Services;

public sealed record RateLimitDecision(bool IsAllowed, int RetryAfterSeconds);

public interface IContactRateLimiter
{
    RateLimitDecision TryAcquire(string clientKey);
}

/// <summary>
/// Limita o envio de mensagens de contato para no máximo 2 envios por minuto por IP
/// e um teto global de segurança para proteger a cota SMTP contra abuso distribuído.
/// </summary>
public sealed class SlidingWindowContactRateLimiter : IContactRateLimiter, IDisposable
{
    private const int PermitLimitPerIp = 2;
    private const int GlobalPermitLimit = 10;
    private static readonly TimeSpan Window = TimeSpan.FromMinutes(1);
    private static readonly TimeSpan StaleEntryTtl = TimeSpan.FromMinutes(10);

    private readonly ConcurrentDictionary<string, ClientBucket> _ipBuckets = new(StringComparer.OrdinalIgnoreCase);
    private readonly SlidingWindowRateLimiter _globalLimiter;
    private long _lastCleanupTicks = DateTimeOffset.UtcNow.Ticks;

    public SlidingWindowContactRateLimiter()
    {
        _globalLimiter = new SlidingWindowRateLimiter(new SlidingWindowRateLimiterOptions
        {
            PermitLimit = GlobalPermitLimit,
            Window = Window,
            SegmentsPerWindow = 4,
            QueueLimit = 0,
            AutoReplenishment = true
        });
    }

    public RateLimitDecision TryAcquire(string clientKey)
    {
        var key = string.IsNullOrWhiteSpace(clientKey) ? "unknown" : clientKey.Trim();
        var now = DateTimeOffset.UtcNow;

        CleanupStaleBucketsIfNeeded(now);

        var bucket = _ipBuckets.GetOrAdd(key, _ => new ClientBucket(CreatePerIpLimiter(), now));
        bucket.LastSeenUtc = now;

        using var ipLease = bucket.Limiter.AttemptAcquire(1);
        if (!ipLease.IsAcquired)
        {
            var retryAfter = ResolveRetryAfterSeconds(ipLease);
            return new RateLimitDecision(IsAllowed: false, RetryAfterSeconds: retryAfter);
        }

        using var globalLease = _globalLimiter.AttemptAcquire(1);
        if (!globalLease.IsAcquired)
        {
            var retryAfter = ResolveRetryAfterSeconds(globalLease);
            return new RateLimitDecision(IsAllowed: false, RetryAfterSeconds: retryAfter);
        }

        return new RateLimitDecision(IsAllowed: true, RetryAfterSeconds: 0);
    }

    private static SlidingWindowRateLimiter CreatePerIpLimiter() =>
        new(new SlidingWindowRateLimiterOptions
        {
            PermitLimit = PermitLimitPerIp,
            Window = Window,
            SegmentsPerWindow = 4,
            QueueLimit = 0,
            AutoReplenishment = true
        });

    private static int ResolveRetryAfterSeconds(RateLimitLease lease)
    {
        if (lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter) && retryAfter.TotalSeconds >= 1)
        {
            return (int)Math.Ceiling(retryAfter.TotalSeconds);
        }

        return 60;
    }

    private void CleanupStaleBucketsIfNeeded(DateTimeOffset now)
    {
        var lastCleanup = Interlocked.Read(ref _lastCleanupTicks);
        if (now.Ticks - lastCleanup < TimeSpan.FromMinutes(5).Ticks)
        {
            return;
        }

        if (Interlocked.CompareExchange(ref _lastCleanupTicks, now.Ticks, lastCleanup) != lastCleanup)
        {
            return;
        }

        foreach (var entry in _ipBuckets)
        {
            if (now - entry.Value.LastSeenUtc > StaleEntryTtl && _ipBuckets.TryRemove(entry.Key, out var removed))
            {
                removed.Limiter.Dispose();
            }
        }
    }

    public void Dispose()
    {
        _globalLimiter.Dispose();
        foreach (var entry in _ipBuckets.Values)
        {
            entry.Limiter.Dispose();
        }
        _ipBuckets.Clear();
    }

    private sealed class ClientBucket(SlidingWindowRateLimiter limiter, DateTimeOffset lastSeenUtc)
    {
        public SlidingWindowRateLimiter Limiter { get; } = limiter;
        public DateTimeOffset LastSeenUtc { get; set; } = lastSeenUtc;
    }
}
