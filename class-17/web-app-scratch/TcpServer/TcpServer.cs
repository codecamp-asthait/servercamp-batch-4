using System.Net;
using System.Text;
using System.Net.Sockets;
using web_app_scratch.Core;
using web_app_scratch.DI;

namespace web_app_scratch.TcpServer;

// A minimal TCP/HTTP server built from scratch using raw TcpListener.
// No ASP.NET or framework dependencies — this exists to understand what happens
// under the hood when a web server receives and processes HTTP requests.
//
// Architecture:
//   TcpServer          — accepts connections, dispatches to background tasks
//   HttpRequestReader  — reads raw bytes from TCP stream
//   HttpHeaderParser   — parses header bytes into RequestContext
//   HttpBodyParser     — decodes body bytes into string
//   RequestContext     — holds the parsed request data

class TcpServer
{
    private readonly int _port;
    private readonly Router _router;
    private readonly ServiceProvider _serviceProvider;

    public TcpServer(int port, Router router, ServiceProvider serviceProvider)
    {
        _port = port;
        _router = router;
        _serviceProvider = serviceProvider;
    }

    // Starts the server loop. Listens for incoming TCP connections on the
    // configured port and dispatches each one to a background task so the
    // main loop can immediately accept the next client.
    public async Task StartAsync()
    {
        var listener = new TcpListener(IPAddress.Loopback, _port);
        listener.Start();
        var activePort = ((IPEndPoint)listener.LocalEndpoint).Port;
        Console.WriteLine($"Server started on port {activePort}");

        while (true)
        {
            var client = await listener.AcceptTcpClientAsync();
            // Fire-and-forget: each client runs on its own background task.
            // This provides basic concurrency — one slow client won't block others.
            _ = Task.Run(() => HandleClient(client));
        }
    }

    // Handles a single client connection: read the request, process it, send a response.
    private async Task HandleClient(TcpClient client)
    {
        using var stream = client.GetStream();

        // Read and parse the request. If anything goes wrong at the HTTP level,
        // return an appropriate error response instead of crashing.
        RequestContext context;
        try
        {
            var (rawHeader, rawBody) = await HttpRequestReader.ReadAsync(stream);
            context = HttpHeaderParser.Parse(rawHeader);
            context.Body = HttpBodyParser.Parse(rawBody, context.Headers);
        }
        catch (HttpException ex)
        {
            await SendError(stream, ex.StatusCode, ex.Message);
            client.Close();
            return;
        }
        catch (Exception ex)
        {
            await SendError(stream, 400, ex.Message);
            client.Close();
            return;
        }

        // Build and send a simple response
        var responseText = _router.Resolve(context);
        var responseBytes = Encoding.UTF8.GetBytes(
            "HTTP/1.1 200 OK\r\n" +
            "Content-Length: " + responseText.Length + "\r\n\r\n" +
            responseText
        );

        await stream.WriteAsync(responseBytes);
        client.Close();
    }

    // Sends an HTTP error response with the given status code and message.
    private async Task SendError(NetworkStream stream, int statusCode, string message)
    {
        var body = $"{statusCode} {message}";
        var response = Encoding.UTF8.GetBytes(
            $"HTTP/1.1 {statusCode} {GetStatusText(statusCode)}\r\n" +
            "Content-Length: " + body.Length + "\r\n\r\n" +
            body
        );
        await stream.WriteAsync(response);
    }

    // Maps numeric HTTP status codes to their standard reason phrases
    private static string GetStatusText(int code) => code switch
    {
        400 => "Bad Request",
        413 => "Request Entity Too Large",
        500 => "Internal Server Error",
        _ => "Unknown"
    };
}