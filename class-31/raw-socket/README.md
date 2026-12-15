# raw-socket — Hand-Rolled WebSocket Chat (Class-31 / from Class-30)

A 1-to-1 chat server built **directly on `System.Net.WebSockets`** — no SignalR. This is the Class-30 project carried over unchanged so it can be compared line-by-line with the SignalR version in [`../signalr`](../signalr/README.md).

## How it works

Everything lives in `Program.cs`:

| Step | Code |
| --- | --- |
| Enable WebSockets middleware | `app.UseWebSockets()` |
| Reserve the endpoint | `app.Map("/ws", …)` (hard-coded to `http://localhost:6970`) |
| Upgrade the request | `context.WebSockets.AcceptWebSocketAsync()` (non-WebSocket requests get `400`) |
| Identify the user | `?user=<name>` query string; missing/blank → `400` |
| Track connections | `ConcurrentDictionary<string, WebSocket>` maps username → open socket |
| Receive loop | `ReceiveAsync` into a 1024-byte buffer; `Close` removes the user from the registry, `Text` is decoded as UTF-8 |
| Route the message | Payload format is `sender receiver message…`; the server splits it, looks up the receiver's socket, and `SendAsync`s `Message from {sender}: {msg}` — or replies `Receiver {name} not connected.` to the sender |

## Run it

```bash
cd class-31/raw-socket
dotnet run            # http://localhost:6970/ws?user=<name>
```

Connect **two** WebSocket clients as different users, e.g.:

```bash
websocat ws://localhost:6970/ws?user=alice
websocat ws://localhost:6970/ws?user=bob
```

From alice's client, send the text frame:

```
alice bob hello bob
```

Bob's client receives `Message from alice: hello bob`. Sending to a user who isn't connected gets you the `Receiver … not connected.` reply on your own socket.

## Teaching notes / limitations

This is intentionally minimal demo code, not a production chat:

- The fixed 1024-byte buffer assumes a whole message fits in one frame, and the `sender receiver message` space-splitting is a toy protocol — a real app would send structured frames (JSON) and handle partial receives.
- `TryAdd` silently ignores a second connection reusing a username.
- There is no authentication, persistence, or delivery guarantee — exactly the concerns SignalR (next project) starts to abstract away.

## See also

- [`../signalr`](../signalr/README.md) — the same chat rebuilt with SignalR.
- [`../README.md`](../README.md) — Class-31 overview and comparison.
