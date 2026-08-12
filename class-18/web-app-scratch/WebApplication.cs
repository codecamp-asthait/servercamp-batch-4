using System.Reflection;
using web_app_scratch.Attributes;
using web_app_scratch.Core;
using web_app_scratch.DI;
using web_app_scratch.Middleware;
using web_app_scratch.ModelBinder;
using web_app_scratch.TcpServer;

public class MiniWebApplication(ServiceProvider services)
{
    public readonly ServiceProvider Services = services;
    private readonly Router _router = new();
    private readonly PipelineBuilder _pipelineBuilder = new();

    public Endpoint MapGet(string pattern, Delegate handler)
    {
        return _router.MapGet(pattern, handler);
    }

    public Endpoint MapPost(string pattern, Delegate handler)
    {
        return _router.MapPost(pattern, handler);
    }

    // Automatically map controller methods as routes
    public MiniWebApplication MapControllers()
    {
        // Get all controller classes discovered by ServiceCollection
        var controllerTypes = Services.GetControllerTypes();

        // Loop through each controller class
        foreach (var controller in controllerTypes)
        {
            // Get all public instance methods in the controller
            var methods = controller.GetMethods(BindingFlags.Instance | BindingFlags.Public);

            foreach (var method in methods)
            {
                // Check if the method has an HTTP attribute (HttpGet or HttpPost)
                var attr = method.GetCustomAttributes<HttpMethodAttribute>().FirstOrDefault();

                if (attr != null)
                {
                    // If it's a GET method, map it in the router
                    if (attr.Method == "GET")
                        _router.MapGet(attr.Path, (RequestContext ctx) =>
                        {
                            var invoker = new HandlerInvoker(Services);
                            // Create an instance of the controller
                            var instance = Activator.CreateInstance(controller);
                            var result = invoker.InvokeMethod(method, instance, ctx);

                            // Return the result as a string
                            return result;
                        });

                    // If it's a POST method, map it in the router
                    else if (attr.Method == "POST")
                        _router.MapPost(attr.Path, (RequestContext ctx) =>
                        {
                            var invoker = new HandlerInvoker(Services);
                            // Create an instance of the controller
                            var instance = Activator.CreateInstance(controller);
                            var result = invoker.InvokeMethod(method, instance, ctx);

                            return result;
                        });
                }
            }
        }

        return this; // Allow method chaining
    }

    public void Use(MiddlewareDelegate middleware)
    {
        _pipelineBuilder.Use(middleware);
    }

    public void Use<T>() where T : IMiddleware, new()
    {
        _pipelineBuilder.Use<T>();
    }

    public async Task RunAsync(int port = 0)
    {
        Func<RequestContext, Task> terminal = async (ctx) =>
        {
            var invoker = new HandlerInvoker(Services);
            ctx.Response = _router.Resolve(ctx, invoker);
        };

        var pipeline = _pipelineBuilder.Build(terminal);
        var server = new TcpServer(port, pipeline);
        await server.StartAsync();
    }
}

class MiniWebApplicationBuilder
{
    public ServiceCollection Services { get; } = new();


    public MiniWebApplication Build()
    {
        var provider = Services.BuildServiceProvider();
        return new MiniWebApplication(provider);
    }
}

internal static class WebApplicationFactory
{
    public static MiniWebApplicationBuilder CreateBuilder()
    {
        return new MiniWebApplicationBuilder();
    }
}
