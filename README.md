# Class-28: Redis Intro — Setup, Health Check & String/TTL

The introductory Redis session: a fresh ASP.NET Core API wired to a local Redis via **StackExchange.Redis**, with a `/health` check and the first data type — **String with TTL** (JSON value + auto-expiry). Four days later this exact project was extended into Class-29 (`class-29-redis`) with Hash, Set, List, Sorted Set and a distributed lock; this branch preserves the Sep 25 stopping point.

See [class-28/README.md](./class-28/README.md) for the full guide.

## Concepts covered

| Concept | Meaning |
| --- | --- |
| **Connection as a Singleton** | `IConnectionMultiplexer` registered once, lazily connected from `ConnectionStrings:Redis`. |
| **Health check** | `/health` endpoint backed by a Redis `PING` (`RedisHealthCheck`). |
| **String + TTL** | `StringSet(key, json, ttl)` / `StringGet(key)` — JSON-serialized values that expire automatically. |

## How to run

```bash
# 1. Start a local Redis (appsettings.json expects localhost:6379, password=yourpassword)
# 2. Run:
cd class-28
dotnet run            # http://localhost:5139
# Then use learning-redis.http (POST then GET /string-example)
```
