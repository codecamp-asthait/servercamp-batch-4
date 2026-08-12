using System.Net.Sockets;
using System.Text;

// Reads the raw bytes of an HTTP request from a TCP stream.
// Handles two phases:
//   1. Accumulate bytes until the end-of-headers marker (\r\n\r\n)
//   2. If Content-Length is present, read exactly that many body bytes
// This avoids the common pitfall of a single ReadAsync call that may return
// partial data (TCP is a stream protocol — data can arrive in fragments).
public class HttpRequestReader
{
    // Safety limits to prevent malicious or malformed requests from consuming
    // unbounded memory. Adjust as needed for your application.
    private const int MaxHeaderSize = 32 * 1024;
    private const int MaxBodySize = 10 * 1024 * 1024;

    // Reads the full HTTP request from the given stream.
    // Returns the raw header bytes and raw body bytes separately so that
    // downstream parsers can process them without re-reading the stream.
    public static async Task<(byte[] Header, byte[] Body)> ReadAsync(NetworkStream stream)
    {
        // --- Phase 1: Read headers until we find \r\n\r\n ---
        // TCP can deliver data in arbitrary-sized chunks, so we loop,
        // accumulating bytes until the end-of-headers marker is found.

        using var buffer = new MemoryStream();
        var staging = new byte[4096];
        var headerEnd = -1;

        while (true)
        {
            var read = await stream.ReadAsync(staging);
            if (read == 0)
                throw new EndOfStreamException("Client disconnected before completing request");

            buffer.Write(staging, 0, read);
            var raw = buffer.ToArray();

            // Scan for the \r\n\r\n sequence that terminates HTTP headers.
            // We iterate up to raw.Length - 3 so that i+3 is always in bounds.
            for (var i = 0; i < raw.Length - 3; i++)
            {
                if (raw[i] == '\r' && raw[i + 1] == '\n' &&
                    raw[i + 2] == '\r' && raw[i + 3] == '\n')
                {
                    headerEnd = i + 4;
                    break;
                }
            }

            if (headerEnd != -1)
                break;

            // Prevent header bombing (attacker sending infinite headers)
            if (buffer.Length > MaxHeaderSize)
                throw new HttpException(413, "Request header too large");
        }

        // Extract just the header portion (up to and including \r\n\r\n)
        var headerBytes = buffer.ToArray()[..headerEnd];

        // --- Phase 2: Determine body length from Content-Length header ---
        // We don't support Transfer-Encoding: chunked in this version.
        // If the request has no Content-Length (e.g. GET), there is no body.

        var headerText = Encoding.UTF8.GetString(headerBytes);
        var contentLength = 0;
        foreach (var line in headerText.Split("\r\n"))
        {
            if (line.StartsWith("Content-Length:", StringComparison.OrdinalIgnoreCase))
            {
                _ = int.TryParse(line["Content-Length:".Length..].Trim(), out contentLength);
                break;
            }
        }

        // --- Phase 3: Read the body (if any) ---
        // The first read may have already pulled in some body bytes past \r\n\r\n
        // (common when the request arrives in a single TCP segment). We must use
        // those bytes before issuing more reads from the stream.

        byte[] bodyBytes = [];
        if (contentLength > 0)
        {
            if (contentLength > MaxBodySize)
                throw new HttpException(413, "Request body too large");

            using var bodyBuf = new MemoryStream();

            // Use any body bytes already buffered from phase 1
            var alreadyRead = (int)buffer.Length - headerEnd;
            if (alreadyRead > 0)
                bodyBuf.Write(buffer.ToArray(), headerEnd, alreadyRead);

            // Read remaining body bytes in a loop. ReadAsync is not guaranteed
            // to return all requested bytes in one call — TCP can still fragment.
            var total = alreadyRead;
            while (total < contentLength)
            {
                var n = await stream.ReadAsync(staging, 0,
                    Math.Min(staging.Length, contentLength - total));
                if (n == 0)
                    throw new EndOfStreamException("Client disconnected during body read");
                bodyBuf.Write(staging, 0, n);
                total += n;
            }
            bodyBytes = bodyBuf.ToArray();
        }

        return (headerBytes, bodyBytes);
    }
}
