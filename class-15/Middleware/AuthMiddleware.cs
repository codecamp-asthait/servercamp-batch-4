namespace Class15.Middleware;

public class AuthMiddleware : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, Func<HttpContext, Task> next)
    {
        if (!context.Request.Headers.ContainsKey("X-Auth"))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Unauthorized");
            return;
        }

        await next(context);
    }
}
