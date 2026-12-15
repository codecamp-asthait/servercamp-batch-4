using System.Collections.Concurrent;
using System.Net.WebSockets;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:6970");

var app = builder.Build();
app.UseWebSockets();

var _connections = new ConcurrentDictionary<string, WebSocket>();

app.Map("/ws", async context =>
{
    if (context.WebSockets.IsWebSocketRequest)
    {
        using var connection = await context.WebSockets.AcceptWebSocketAsync();
        string userName = context.Request.Query["user"]!;

        if(string.IsNullOrWhiteSpace(userName))
        {
            context.Response.StatusCode = 400;
            return;
        }

        _connections.TryAdd(userName, connection);
        Console.WriteLine("Websocket connection established for user: " + userName);

        var buffer = new byte[1024];
        while (true)
        {
            var result = await connection.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);

            if(result.MessageType == WebSocketMessageType.Close)
            {
                _connections.TryRemove(userName, out _);
                Console.WriteLine("Websocket connection closed for user: " + userName);
                break;
            }

            if(result.MessageType == WebSocketMessageType.Text)
            {
                var message = System.Text.Encoding.UTF8.GetString(buffer, 0, result.Count);
                Console.WriteLine($"Received message from {userName}: {message}");

                // sender reciver message
                var splitted = message.Split(" ");
                var sender = splitted[0];
                var reciver = splitted[1];
                var msg = string.Join(" ", splitted, 2, splitted.Length - 2);

                Console.WriteLine($"Sender: {sender}, Receiver: {reciver}, Message: {msg}");

                var recieverConnection = _connections.TryGetValue(reciver, out var recieverSocket) ? recieverSocket : null;
                if (recieverConnection == null)
                {
                    Console.WriteLine($"Receiver {reciver} not connected.");
                    await connection.SendAsync(
                        System.Text.Encoding.UTF8.GetBytes($"Receiver {reciver} not connected."), 
                        WebSocketMessageType.Text, 
                        true, 
                        CancellationToken.None);
                }
                else
                {
                    var msqBytes = System.Text.Encoding.UTF8.GetBytes($"Message from {sender}: {msg}");
                    await recieverConnection.SendAsync(
                        new ArraySegment<byte>(msqBytes),
                        WebSocketMessageType.Text,
                        true,
                        CancellationToken.None);
                }
            }
        }

    }
    else
    {
        context.Response.StatusCode = 400;
    }
});

app.Run();
