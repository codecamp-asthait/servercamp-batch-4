using System.Net;
using System.Text;
using System.Net.Sockets;

namespace web_app_scratch.TcpServer;

class TcpServer
{
    private readonly int _port;
    private readonly Func<RequestContext, Task> _pipeline;

    public TcpServer(int port, Func<RequestContext, Task> pipeline)
    {
        _port = port;
        _pipeline = pipeline;
    }

    public async Task StartAsync()
    {
        var listener = new TcpListener(IPAddress.Loopback, _port);
        listener.Start();
        var activePort = ((IPEndPoint)listener.LocalEndpoint).Port;
        Console.WriteLine($"Server started on port {activePort}");

        while (true)
        {
            var client = await listener.AcceptTcpClientAsync();
            _ = Task.Run(() => HandleClient(client));
        }
    }

    private async Task HandleClient(TcpClient client)
    {
        using var stream = client.GetStream();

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

        try
        {
            await _pipeline(context);
        }
        catch (HttpException ex)
        {
            await SendError(stream, ex.StatusCode, ex.Message);
            client.Close();
            return;
        }
        catch (Exception ex)
        {
            await SendError(stream, 500, ex.Message);
            client.Close();
            return;
        }

        var responseText = context.Response ?? "";
        var responseBytes = Encoding.UTF8.GetBytes(
            "HTTP/1.1 200 OK\r\n" +
            "Content-Length: " + responseText.Length + "\r\n\r\n" +
            responseText
        );

        await stream.WriteAsync(responseBytes);
        client.Close();
    }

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

    private static string GetStatusText(int code) => code switch
    {
        400 => "Bad Request",
        413 => "Request Entity Too Large",
        500 => "Internal Server Error",
        _ => "Unknown"
    };
}
