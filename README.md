# Class-30: Redis Pub/Sub & Raw WebSockets

Continuation of Class-29 (same Redis data-type examples) with two new **real-time** topics: Redis **Pub/Sub** messaging inside the Redis app, then a first **raw WebSocket** chat server built directly on `System.Net.WebSockets` (no SignalR yet — that's Class-31).

See [class-30/README.md](./class-30/README.md) for the full guide.

## Concepts covered

| Concept | Meaning |
| --- | --- |
| **Redis Pub/Sub** | Fire-and-forget channel messaging: `PublishAsync(channel, message)` / `SubscribeAsync(channel, handler)` on the channel `system-notifications`. |
| **WebSocket handshake** | `UseWebSockets()` + `AcceptWebSocketAsync()` upgrades an HTTP request to a persistent, full-duplex connection at `/ws`. |
| **Connection registry** | Open sockets tracked by username in a `ConcurrentDictionary<string, WebSocket>` so one user can message another. |
| **Receive loop** | `ReceiveAsync` into a byte buffer; handle `Text` frames, and clean up the registry on `Close`. |
| **Direct routing** | Message text is `sender receiver message…` — the server forwards it to the receiver's socket, or replies "not connected". |

## Projects

| Project | What it teaches |
| --- | --- |
| `learning-redis` | All Class-29 Redis types (String/TTL, Hash, Set, List, Sorted Set, Lock, health check) **plus Pub/Sub** publish/subscribe. |
| `raw-socket` | Raw `System.Net.WebSockets` 1-to-1 chat server on `http://localhost:6970/ws?user=<name>`. |

## How to run

```bash
# Redis app (needs a local Redis — see appsettings.json connection string)
cd class-30/learning-redis && dotnet run        # http://localhost:5139

# Raw WebSocket server (separate terminal)
cd class-30/learning-socket/raw-socket && dotnet run   # http://localhost:6970/ws?user=alice
```
