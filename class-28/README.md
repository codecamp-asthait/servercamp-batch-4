# Class-28: Redis Intro — Setup, Health Check & String/TTL

The first evening with Redis (~40 minutes): scaffold a Web API, connect it to a local Redis with **StackExchange.Redis**, verify it through a health check, and demonstrate the **String** data type with TTL expiry. This is the exact starting point that Class-29 (`class-29-redis`) later expanded with Hash, Set, List, Sorted Set, and a distributed lock — diffing the two branches shows the progression file by file.

## Concepts covered

| Concept | Meaning | Where |
| --- | --- | --- |
| **Singleton connection** | `IConnectionMultiplexer` registered as a Singleton; a `Lazy<ConnectionMultiplexer>` defers `Connect(connectionString)` until first use, and the connection string comes from `ConnectionStrings:Redis` (missing → startup exception). | `Program.cs:6` |
| **Health check** | `RedisHealthCheck : IHealthCheck` runs `PingAsync` and reports Healthy/Unhealthy; mapped at `GET /health`. | `RedisHealthCheck.cs`, `Program.cs:15` |
| **String + TTL (write)** | `StringSet(key, JsonSerializer.Serialize(value), TimeSpan.FromSeconds(ttl))` — e.g. caching `product:42` for 60 seconds. | `Controllers/StringExampleController.cs:19` |
| **String + TTL (read)** | `StringGet(key)`; `IsNullOrEmpty` (missing or expired) → `404 "Key not found or expired."`, otherwise the JSON is deserialized back to `JsonElement`. | `Controllers/StringExampleController.cs:36` |

## Project

The project **is** this folder (`class-28/`): `learning-redis.csproj` (StackExchange.Redis 3.3.1), `Program.cs`, `RedisHealthCheck.cs`, `Controllers/StringExampleController.cs`, `Dtos/StringExampleRequest.cs` (`Key`, `Value` as `JsonElement`, `TtlSeconds`).

| Route | Demo |
| --- | --- |
| `POST /string-example` | Store a JSON value under a key with a TTL (sample: `product:42`, 60s). |
| `GET /string-example/{key}` | Read it back — or 404 once expired/missing. |
| `GET /health` | Redis reachability check. |

## How to run

```bash
# 1. Start a local Redis. appsettings.json expects:
#    "Redis": "localhost:6379,password=yourpassword"
# 2. Run:
cd class-28
dotnet run            # http://localhost:5139
```

POST the sample in `learning-redis.http`, GET it back immediately, then again after 60 seconds to see the TTL expiry (404). For the full set of Redis data types, continue on the **`class-29-redis`** branch, which grows this same project.
