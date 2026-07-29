// Represents an HTTP-level error that should be returned as a status code response.
// Thrown by the reader/parser layers and caught by TcpServer to send the appropriate
// error response to the client (e.g. 413 for oversized requests).
public class HttpException : Exception
{
    // The HTTP status code to return (e.g. 400, 413)
    public int StatusCode { get; }
    public HttpException(int code, string message) : base(message) => StatusCode = code;
}
