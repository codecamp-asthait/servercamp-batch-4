// Represents the parsed HTTP request — method, path, headers, and body.
// This is a simplified version of ASP.NET's HttpContext, built from scratch.
public class RequestContext
{
    // The HTTP method, e.g. "GET", "POST", "PUT", "DELETE"
    public string Method { get; set; } = "";
    // The request path, e.g. "/index.html" or "/api/users"
    public string Path { get; set; } = "";
    // The HTTP version string, e.g. "HTTP/1.1"
    public string Version { get; set; } = "";
    // Parsed HTTP headers as key-value pairs (case-sensitive as sent by client)
    public Dictionary<string, string> Headers { get; set; } = new();
    // The raw request body decoded as UTF-8 text
    public string Body { get; set; } = "";
    // The response string set by the middleware pipeline
    public string? Response { get; set; }
}
