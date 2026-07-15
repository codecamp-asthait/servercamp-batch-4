namespace Class15.Middleware;

public static class RequestHandler
{
    public static async Task Handle(HttpContext context)
    {
        context.Response.ContentType = "text/plain";
        await context.Response.WriteAsync(
            $"Hello from custom middleware pipeline!\n" +
            $"Request: {context.Request.Method} {context.Request.Path}"
        );
    }
}
