# Class-29: Redis — Data Types, TTL Caching & Distributed Lock

This class introduces Redis from ASP.NET Core using **StackExchange.Redis**:

- `IConnectionMultiplexer` is registered once as a **Singleton** (`Program.cs`), lazily connected from the `ConnectionStrings:Redis` setting.
- A `/health` endpoint reports Redis reachability via `PingAsync` (`RedisHealthCheck.cs`).
- Each Redis data type gets one small controller + DTO, exercised through `learning-redis.http`.

## Concepts covered

| Concept | Meaning | Where |
| --- | --- | --- |
| **String + TTL** | JSON-serialized value stored with `StringSet(key, value, ttl)`; `StringGet` returns 404 once expired. | `Controllers/StringExampleController.cs` |
| **Hash** | User profile fields stored under `user:{id}` with `HashSet`/`HashGetAll`; `KeyExpireAsync` ages it out after 30 minutes. | `Controllers/HashExampleController.cs` |
| **Set** | `SetAdd` keeps unique IPs only in `unique-visitors:{yyyy-MM-dd}`; `SetLength` is today's unique-visitor count. | `Controllers/SetExampleController.cs` |
| **List** | `ListLeftPush` + `ListTrim(key, 0, 9)` keeps a user's 10 most recent search terms; `ListRange` reads them back. | `Controllers/ListExampleController.cs` |
| **Sorted Set** | `SortedSetIncrement` scores product views; `SortedSetRangeByRankWithScores(..., Descending)` returns the top 5 leaderboard. | `Controllers/SortedSetExampleController.cs` |
| **Distributed lock** | `LockTake` with a GUID token and 50s expiry, `LockRelease` in `finally` (409 if not acquired), makes the inventory read-decrement-write safe under concurrency. | `Controllers/LockExampleController.cs` |
| **Health check** | `IHealthCheck` implementation pinging Redis, mapped at `/health`. | `RedisHealthCheck.cs`, `Program.cs` |

## Project

The project **is** this folder (`class-29/`): `learning-redis.csproj`, `Program.cs`, `Controllers/`, `Dtos/`.

| Example route | Demo |
| --- | --- |
| `POST/GET /string-example` | Cache a product JSON value with a 60s TTL, then read it back (404 after expiry). |
| `POST/GET /hash-example` | Cache a user profile hash, read all fields back. |
| `POST /set-example`, `GET /set-example/unique-count` | Add a visitor IP (duplicates ignored), read today's unique count. |
| `POST /list-example`, `GET /list-example/search/history` | Record and retrieve a user's trimmed search history. |
| `POST /sorted-set-example`, `GET /sorted-set-example/top` | Record a product view, read the top-5 leaderboard. |
| `POST /lock-example/inventory/seed`, `GET .../inventory`, `POST .../inventory/decrement` | Seed stock, inspect it, decrement under the distributed lock. |

## How to run

```bash
# 1. Start a local Redis. appsettings.json expects:
#    "Redis": "localhost:6379,password=yourpassword"
#    (change the connection string if yours differs / has no password)
# 2. Run:
cd class-29
dotnet run            # http://localhost:5139
```

`GET /health` should report the Redis check as Healthy. Then open `learning-redis.http` (REST Client in VS Code) and send the requests in order — String, Hash, Set, List, Sorted Set, Lock.
