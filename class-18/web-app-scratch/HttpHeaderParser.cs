using System.Text;

// Parses the raw header bytes of an HTTP request into a structured RequestContext.
// This operates on the bytes returned by HttpRequestReader after the full header
// section has been accumulated.
// This class is a pure parser — no I/O, no stream interaction. It takes bytes in,
// produces a RequestContext out.
public class HttpHeaderParser
{
    // Parses the raw header bytes (everything up to and including the \r\n\r\n)
    // and extracts the request line + all header key-value pairs.
    public static RequestContext Parse(byte[] rawHeader)
    {
        var text = Encoding.UTF8.GetString(rawHeader);
        // SplitRemoveEmptyEntries skips the trailing empty entry after \r\n\r\n
        var lines = text.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        // The first line is the request line: "GET /path HTTP/1.1"
        var requestLine = lines[0].Split(' ');
        var ctx = new RequestContext
        {
            Method = requestLine[0],
            Path = requestLine[1],
            Version = requestLine.Length > 2 ? requestLine[2] : "HTTP/1.1"
        };

        // Remaining lines (skipping the last one which is empty after split removal)
        // are header fields in the format "Key: Value"
        for (var i = 1; i < lines.Length - 1; i++)
        {
            var colon = lines[i].IndexOf(':');
            if (colon > 0)
            {
                var key = lines[i][..colon].Trim();
                var value = lines[i][(colon + 1)..].Trim();
                ctx.Headers[key] = value;
            }
        }

        return ctx;
    }
}
