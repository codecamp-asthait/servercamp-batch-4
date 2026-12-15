using StackExchange.Redis;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace learning_redis;

public class RedisHealthCheck(IConnectionMultiplexer redis) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var db = redis.GetDatabase();
            var pong = await db.PingAsync();

            return pong != TimeSpan.Zero
                ? HealthCheckResult.Healthy("Redis is reachable")
                : HealthCheckResult.Unhealthy("Redus ping failed");
        }
        catch (Exception ex)
        {
            return  HealthCheckResult.Unhealthy("Redis connection failed.", ex);
        }
    }
}