# Class-29: Redis — Data Types, TTL Caching & Distributed Lock

First Redis class: an ASP.NET Core API uses **StackExchange.Redis** (`IConnectionMultiplexer` as a Singleton) to explore each core Redis data type with a small, runnable controller per type.

See [class-29/README.md](./class-29/README.md) for the full guide.

## Concepts covered

| Concept | Meaning |
| --- | --- |
| **String + TTL** | `StringSet`/`StringGet` with JSON serialization and an expiry (`TimeSpan`) so the key auto-expires. |
| **Hash** | Store an object's fields (`name`, `email`, …) under one key (`user:{id}`) with `HashSet`/`HashGetAll`. |
| **Set** | Unique members only (`SetAdd`/`SetLength`) — used here to count unique visitors per day. |
| **List** | Ordered, with trimming — `ListLeftPush` + `ListTrim` keeps only the latest search terms. |
| **Sorted Set** | Members scored and ranked — `SortedSetIncrement` + range-by-rank gives a top-products leaderboard. |
| **Distributed lock** | `LockTake`/`LockRelease` with a GUID token + expiry guards a read-modify-write (inventory decrement) across instances. |
| **Health check** | `/health` endpoint backed by a Redis `PING`. |

## How to run

```bash
# 1. Start a local Redis (the app expects localhost:6379, password=yourpassword — see appsettings.json)
# 2. Run the project (it lives directly in class-29/)
cd class-29
dotnet run            # http://localhost:5139
```

Then use the ready-made requests in [`class-29/learning-redis.http`](./class-29/learning-redis.http) (REST Client in VS Code).
