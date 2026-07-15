namespace Class15.Middleware;

public delegate Task MiddlewareDelegate(HttpContext context, Func<HttpContext, Task> next);

public class PipelineBuilder
{
    private readonly List<MiddlewareDelegate> _middlewares = new();

    public PipelineBuilder Use(MiddlewareDelegate middleware)
    {
        _middlewares.Add(middleware);
        return this;
    }

    public PipelineBuilder Use<T>() where T : IMiddleware, new()
    {
        var middleware = new T();
        _middlewares.Add(middleware.InvokeAsync);
        return this;
    }

    public Func<HttpContext, Task> Build(Func<HttpContext, Task> terminal)
    {
        var pipeline = terminal;

        for (var i = _middlewares.Count - 1; i >= 0; i--)
        {
            var current = _middlewares[i];
            var next = pipeline;
            pipeline = ctx => current(ctx, next);
        }

        return pipeline;
    }
}
