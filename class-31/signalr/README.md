# signalr — SignalR Chat Hub (Class-31)

The Class-30 raw WebSocket chat, rebuilt with **ASP.NET Core SignalR** (`ChatHub`). SignalR takes over everything the raw version did by hand — WebSocket negotiation, framing, connection registry, reconnects — leaving only the chat logic in hub methods.

## How it works

| Step | Code |
| --- | --- |
| Register SignalR | `builder.Services.AddSignalR()` in `Program.cs` |
| Expose the hub | `app.MapHub<ChatHub>("/chat")` (the app listens on `http://localhost:6970`) |
| Register a user | Client calls `RegisterUser(userName)`: the name is stored in `Context.Items["UserName"]` and the connection joins a group **named after the user** (`Groups.AddToGroupAsync(Context.ConnectionId, userName)`), so the user stays reachable even if their connection id changes. A `ReceiveMessage` system reply confirms registration to the caller only (`Clients.Caller`). |
| Send a message | Client calls `SendMessage(receiver, message)`: the sender is read back from `Context.Items`, the (stub) `IsFriend` check gates sending, and the message is delivered with `Clients.Group(receiver).SendAsync("ReceiveMessage", sender, message)`. |
| Client event | All server→client traffic uses the `"ReceiveMessage"` event with `(sender, message)` arguments. |

`IsFriend(sender, receiver)` currently always returns `true` — it's a marked demo stub where a real database/collection check would go. Unregistered senders (`sender == null`) are told to register first.

## Run it

```bash
cd class-31/signalr
dotnet run            # http://localhost:6970/chat
```

Then connect one or more SignalR clients. Minimal browser/JavaScript client:

```js
const connection = new signalR.HubConnectionBuilder()
    .withUrl("http://localhost:6970/chat")
    .build();

connection.on("ReceiveMessage", (sender, message) => {
    console.log(`${sender}: ${message}`);
});

await connection.start();
await connection.invoke("RegisterUser", "alice");   // join as "alice"
await connection.invoke("SendMessage", "bob", "hello bob"); // deliver to bob's group
```

Register a second client as `bob` first, and bob's `ReceiveMessage` handler prints `alice: hello bob`.

## Raw WebSockets vs SignalR

| Concern | `raw-socket` (Class-30/31 recap) | `signalr` (this project) |
| --- | --- | --- |
| Upgrade & framing | Manual: `AcceptWebSocketAsync`, byte buffers, `ReceiveAsync` loop | Automatic (`AddSignalR` + `MapHub`) |
| Who is connected | Hand-maintained `ConcurrentDictionary` | SignalR connections + `Context`/`Groups` |
| Message format | Toy text protocol: `sender receiver message…`, split by spaces | Method invocation by name; server pushes typed events |
| Addressing a user | Look up their socket in the dictionary | `Clients.Group(userName)` |
| Reconnection | None — a dropped socket is gone | Built-in negotiation/reconnect support |

## See also

- [`../raw-socket`](../raw-socket/README.md) — the hand-rolled version this replaces.
- [`../README.md`](../README.md) — Class-31 overview and comparison.
