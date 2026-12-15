# Class-30: Redis Pub/Sub & Raw WebSockets

The **extended version of Class-29**: the same Redis data-type demos (String/TTL, Hash, Set, List, Sorted Set, distributed lock, `/health`) stay, and two real-time mechanisms are added on top — first **Redis Pub/Sub** for server-side channel messaging, then a **raw WebSocket** server written by hand with `System.Net.WebSockets` (SignalR, in Class-31, is the framework abstraction over exactly this).

## Concepts covered

| Concept | Meaning | Where |
| --- | --- | --- |
| **Pub/Sub publish** | `GetSubscriber().PublishAsync(RedisChannel.Literal("system-notifications"), message)` from a `POST /pubsub-example` endpoint. | `learning-redis/Controllers/PubSubExampleController.cs` |
| **Pub/Sub subscribe** | `SubscribeAsync("system-notifications", …)` registered at startup; incoming messages are written to the console. | `learning-redis/Program.cs` |
| **WebSocket upgrade** | `app.UseWebSockets()` then `Map("/ws", …)` + `AcceptWebSocketAsync()`; non-WebSocket requests get `400`. | `learning-socket/raw-socket/Program.cs` |
| **Username from query** | `?user=<name>` identifies the connection; missing/blank user → `400`. | `learning-socket/raw-socket/Program.cs` |
| **Connection registry** | `ConcurrentDictionary<string, WebSocket>` maps each registered user to their open socket; removed on `Close`. | `learning-socket/raw-socket/Program.cs` |
| **Receive/send loop** | 1024-byte buffer, UTF-8 text frames; payload `sender receiver message…` is parsed and forwarded to the receiver's socket (`SendAsync`), or the sender is told the receiver is not connected. | `learning-socket/raw-socket/Program.cs` |

## Projects

| Project | What it teaches |
| --- | --- |
| `learning-redis` | Class-29 Redis types (String + TTL, Hash, Set, List, Sorted Set, Lock, `/health`) plus Pub/Sub (`POST /pubsub-example` → console receives it). |
| `raw-socket` | Hand-rolled WebSocket chat: connect two clients as different users, send `alice bob hello` from alice's socket, bob receives `Message from alice: hello`. |

## Suggested learning order

1. **Start with `learning-redis`** — re-run the Class-29 examples, then send `POST /pubsub-example` and watch the server console print the message (publish and subscribe in the same process).
2. **Then `raw-socket`** — run it, connect two WebSocket clients (`ws://localhost:6970/ws?user=alice` and `?user=bob`), and send a text frame `alice bob hello` from alice.
3. **Compare** — notice everything SignalR (Class-31) automates here: connection identity, registry, framing, routing.

## How to run

```bash
# Redis app (expects Redis at localhost:6379, password=yourpassword — see appsettings.json)
cd class-30/learning-redis
dotnet run            # http://localhost:5139 — try learning-redis.http

# Raw WebSocket server (separate terminal)
cd class-30/learning-socket/raw-socket
dotnet run            # http://localhost:6970/ws?user=<name>
```
