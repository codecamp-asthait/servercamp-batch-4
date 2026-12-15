# Class-31: SignalR — Real-Time Chat over WebSockets

The **framework version of Class-30's raw WebSocket server**: the same 1-to-1 chat is rebuilt with **ASP.NET Core SignalR**, which automates connection management, message framing, and client routing that Class-30 did by hand. The raw-socket project from Class-30 is carried over unchanged for comparison.

See [class-31/README.md](./class-31/README.md) for the full guide.

## Concepts covered

| Concept | Meaning |
| --- | --- |
| **Hub** | A server class (`ChatHub : Hub`) whose public methods are callable from clients over the persistent connection. |
| **Connection context** | `Context.ConnectionId` identifies the socket; `Context.Items` stores per-connection state (here, the registered username). |
| **Groups** | Named connection sets — a user joins a group named after them, so they can be messaged even as their `ConnectionId` changes. |
| **Caller / Group send** | `Clients.Caller.SendAsync(...)` replies to the sender only; `Clients.Group(receiver).SendAsync(...)` delivers to one specific user. |
| **Typed event name** | Server→client calls use a string event (`"ReceiveMessage"`) the client subscribes to. |

## Projects

| Project | What it teaches |
| --- | --- |
| [raw-socket](./class-31/raw-socket/README.md) | Class-30's hand-rolled WebSocket chat (carried over unchanged) on `http://localhost:6970/ws?user=<name>`. |
| [signalr](./class-31/signalr/README.md) | The same chat via SignalR: `AddSignalR()` + `MapHub<ChatHub>("/chat")`, `RegisterUser` → group join, `SendMessage` → group delivery. |

## How to run

```bash
# SignalR chat (new in this class)
cd class-31/signalr && dotnet run    # http://localhost:6970/chat

# Raw WebSocket version (Class-30, for comparison — same port, run one at a time)
cd class-31/raw-socket && dotnet run # http://localhost:6970/ws?user=alice
```
