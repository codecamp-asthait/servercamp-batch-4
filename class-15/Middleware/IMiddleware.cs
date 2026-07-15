namespace Class15.Middleware;

public interface IMiddleware
{
    Task InvokeAsync(HttpContext context, Func<HttpContext, Task> next);
}
