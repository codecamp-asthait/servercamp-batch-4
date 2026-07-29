using System.Text;

// Parses the raw body bytes of an HTTP request into a string.
// Currently supports only UTF-8 text decoding. In the future, this class can be
// extended to handle different Content-Types:
//   - application/json  →  JSON deserialization
//   - application/x-www-form-urlencoded  →  form parsing
//   - multipart/form-data  →  file upload parsing
// The class takes a reference to the parsed headers so it can inspect Content-Type
// to choose the right decoding strategy.
public class HttpBodyParser
{
    // Parses the raw body bytes based on the request headers.
    // Returns an empty string if there is no body.
    public static string Parse(byte[] rawBody, Dictionary<string, string> headers)
    {
        if (rawBody.Length == 0)
            return string.Empty;

        // For now, default to UTF-8 text decoding regardless of Content-Type.
        return Encoding.UTF8.GetString(rawBody);
    }
}
