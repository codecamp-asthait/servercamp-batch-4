namespace Class15.Middleware;

public class HeaderMiddleware : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, Func<HttpContext, Task> next)
    {
        context.Response.Headers["X-Powered-By"] = "CustomPipeline";

        var originalBody = context.Response.Body;
        using var buffer = new MemoryStream();
        context.Response.Body = buffer;

        await next(context);

        // After next — we can read and modify the response body
        buffer.Seek(0, SeekOrigin.Begin);
        var bodyText = await new StreamReader(buffer).ReadToEndAsync();
        var modifiedBody = bodyText.Replace("Hello from", "🥷 Modified by middleware after next — Hello from");

        context.Response.Body = originalBody;
        await context.Response.WriteAsync(modifiedBody);
    }
}
