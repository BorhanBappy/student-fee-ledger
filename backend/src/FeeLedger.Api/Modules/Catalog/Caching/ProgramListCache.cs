using System.Text.Json;
using FeeLedger.Api.Modules.Catalog.Features;
using StackExchange.Redis;

namespace FeeLedger.Api.Modules.Catalog.Caching;

/// <summary>
/// Caches the program list in Redis. The key carries a version number, so a reader that
/// loaded old data just before a change stores it under a key nobody reads any more.
/// Redis is only a shortcut: when it fails, the database answers.
/// </summary>
public sealed class ProgramListCache(IConnectionMultiplexer redis, ILogger<ProgramListCache> logger)
{
    private const string VersionKey = "catalog:programs:version";
    private static readonly TimeSpan Lifetime = TimeSpan.FromSeconds(60);

    public async Task<IReadOnlyList<ProgramResponse>> GetOrLoad(Func<Task<IReadOnlyList<ProgramResponse>>> load)
    {
        string? key = null;
        try
        {
            var database = redis.GetDatabase();
            var version = (long?)await database.StringGetAsync(VersionKey) ?? 0;
            key = $"catalog:programs:v{version}";

            var cached = await database.StringGetAsync(key);
            if (cached.HasValue)
            {
                return JsonSerializer.Deserialize<List<ProgramResponse>>(cached.ToString())!;
            }
        }
        catch (Exception e) when (IsRedisFailure(e))
        {
            logger.LogWarning(e, "Redis read failed, using the database");
            key = null;
        }

        var programs = await load();

        if (key is not null)
        {
            try
            {
                await redis.GetDatabase().StringSetAsync(key, JsonSerializer.Serialize(programs), Lifetime);
            }
            catch (Exception e) when (IsRedisFailure(e))
            {
                logger.LogWarning(e, "Redis write failed");
            }
        }

        return programs;
    }

    public async Task Invalidate()
    {
        try
        {
            await redis.GetDatabase().StringIncrementAsync(VersionKey);
        }
        catch (Exception e) when (IsRedisFailure(e))
        {
            // The old list can be served until it expires.
            logger.LogWarning(e, "Redis invalidation failed");
        }
    }

    private static bool IsRedisFailure(Exception e) => e is RedisException or TimeoutException;
}
