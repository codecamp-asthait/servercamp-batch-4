# Class-31: SignalR — Real-Time Chat over WebSockets

The **extended version of Class-30**: you already built a 1-to-1 chat directly on `System.Net.WebSockets` (accepting the upgrade, tracking sockets in a `ConcurrentDictionary`, parsing `sender receiver message`, forwarding frames). Now the identical flow is rebuilt with **SignalR**, which handles negotiation, framing, and reconnection for you — you only write hub methods.

## Concepts covered

| Concept | Meaning | Where |
| --- | --- | --- |
| **Raw WebSockets (recap)** | `UseWebSockets()` + `Map("/ws")` + `AcceptWebSocketAsync`, manual receive loop and user→socket registry. Carried over from Class-30 unchanged for side-by-side comparison. | `raw-socket/Program.cs` |
| **SignalR registration** | `builder.Services.AddSignalR()` and `app.MapHub<ChatHub>("/chat")` expose the hub over WebSockets (with automatic fallbacks). | `signalr/Program.cs` |
| **Hub method call** | Clients invoke public hub methods by name (`RegisterUser`, `SendMessage`) with arguments; no manual frame parsing. | `signalr/Hubs/ChatHub.cs` |
| **Per-connection state** | `Context.Items["UserName"]` remembers who this connection registered as. | `ChatHub.cs:RegisterUser` |
| **Groups as user identity** | `Groups.AddToGroupAsync(Context.ConnectionId, userName)` puts the connection in a group named after the user, so `Clients.Group(receiver)` reaches that user regardless of connection id. | `ChatHub.cs:RegisterUser` / `SendMessage` |
| **Caller vs group** | `Clients.Caller.SendAsync("ReceiveMessage", …)` answers only the sender (system notices); `Clients.Group(receiver).SendAsync("ReceiveMessage", sender, message)` delivers the chat message. | `ChatHub.cs` |
| **Friend check (stub)** | `IsFriend(sender, receiver)` gates sending, but is a demonstration stub returning `true` (a real implementation would check a database/collection). | `ChatHub.cs:IsFriend` |

## Projects

| Project | What it teaches |
| --- | --- |
| [raw-socket](./raw-socket/README.md) | Class-30's hand-rolled WebSocket chat, unchanged: `/ws?user=<name>`, text format `sender receiver message…`. |
| [signalr](./signalr/README.md) | The same chat with SignalR: call `RegisterUser("alice")`, then `SendMessage("bob", "hello")` — bob's client receives the `ReceiveMessage` event with `(sender, message)`. |

## Suggested learning order

1. **Start with `signalr`** — read `ChatHub` top to bottom: register → join group → send to group. Compare each line with the manual equivalent in `raw-socket/Program.cs`.
2. **Then re-run `raw-socket`** — feel how much of Class-30's code (registry dictionary, buffer loop, string splitting, not-connected reply) SignalR replaces with `Context`, `Groups`, and `Clients`.
3. **Compare** — the raw version gives full control (and full responsibility); SignalR trades that for convention and built-in negotiation/reconnect.

## How to run

```bash
# SignalR chat (new in this class)
cd class-31/signalr
dotnet run            # http://localhost:6970/chat — connect a SignalR client, invoke RegisterUser / SendMessage

# Raw WebSocket version (Class-30, same port — run one at a time)
cd class-31/raw-socket
dotnet run            # http://localhost:6970/ws?user=alice
```
