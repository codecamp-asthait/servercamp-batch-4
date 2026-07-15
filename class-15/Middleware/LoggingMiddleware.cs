namespace Class15.Middleware;

public class LoggingMiddleware : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, Func<HttpContext, Task> next)
    {
        Console.WriteLine($"[LOG] >>> BEFORE {context.Request.Method} {context.Request.Path}");

        var sw = System.Diagnostics.Stopwatch.StartNew();

        await next(context);

        sw.Stop();
        Console.WriteLine($"[LOG] <<< AFTER  {context.Request.Method} {context.Request.Path} — {context.Response.StatusCode} ({sw.ElapsedMilliseconds}ms)");
    }
}
