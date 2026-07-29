using web_app_scratch.Core;
using web_app_scratch.DI;
using web_app_scratch.TcpServer;

// This is the main class of our mini web framework.
// It ties together the ServiceCollection (controllers) and Router (endpoints),
// and provides an easy API to register routes or controllers.
public class MiniWebApplication(ServiceProvider services)
{
    /// <summary>
    /// Holds the ServiceProvider instance which contains all registered services
    /// including controllers. This allows the application to resolve controller
    /// instances dynamically when handling requests.
    /// 
    /// In other words, this is the main **dependency container** for the app,
    /// so you can access any service or controller registered in the ServiceCollection.
    /// </summary>
    public readonly ServiceProvider Services = services;

    // Router handles mapping of incoming requests to endpoints
    private readonly Router _router = new();

    // Manually register a GET route
    public Endpoint MapGet(string pattern, Delegate handler)
    {
        return _router.MapGet(pattern, handler);  // Add route to router
    }

    // Manually register a POST route
    public Endpoint MapPost(string pattern, Delegate handler)
    {
        return _router.MapPost(pattern, handler); // Add route to router
    }

    // // Automatically map controller methods as routes
    // public MiniWebApplication MapControllers()
    // {
    //     // Get all controller classes discovered by ServiceCollection
    //     var controllerTypes = Services.GetControllerTypes();

    //     // Loop through each controller class
    //     foreach (var controller in controllerTypes)
    //     {
    //         // Get all public instance methods in the controller
    //         var methods = controller.GetMethods(BindingFlags.Instance | BindingFlags.Public);

    //         foreach (var method in methods)
    //         {
    //             // Check if the method has an HTTP attribute (HttpGet or HttpPost)
    //             var attr = method.GetCustomAttributes<HttpMethodAttribute>().FirstOrDefault();

    //             if (attr != null)
    //             {
    //                 // If it's a GET method, map it in the router
    //                 if (attr.Method == "GET")
    //                     _router.MapGet(attr.Path, (RequestContext ctx) =>
    //                     {
    //                         // Create an instance of the controller
    //                         var instance = Activator.CreateInstance(controller);

    //                         // Invoke the method and get the result
    //                         var result = method.Invoke(instance, null);

    //                         // Return the result as a string
    //                         return result?.ToString() ?? "";
    //                     });

    //                 // If it's a POST method, map it in the router
    //                 else if (attr.Method == "POST")
    //                     _router.MapPost(attr.Path, (RequestContext ctx) =>
    //                     {
    //                         var instance = Activator.CreateInstance(controller);
    //                         var result = method.Invoke(instance, null);
    //                         return result?.ToString() ?? "";
    //                     });
    //             }
    //         }
    //     }

    //     return this; // Allow method chaining
    // }

    // Start the server and listen for incoming requests
    public async Task RunAsync(int port = 0)
    {
        // Create a TCP server with the configured router
        var server = new TcpServer(port, _router, Services);

        // Start listening asynchronously
        await server.StartAsync();
    }
}

// Builder for MiniWebApplication
class MiniWebApplicationBuilder
{
    // Create a ServiceCollection to hold controllers
    public ServiceCollection Services { get; } = new();

    // Build a MiniWebApplication using the registered services
    public MiniWebApplication Build()
    {
        var provider = Services.BuildServiceProvider();
        return new MiniWebApplication(provider);
    }
}

// Factory class to start building an app
internal static class WebApplicationFactory
{
    // Create a new builder
    public static MiniWebApplicationBuilder CreateBuilder()
    {
        return new MiniWebApplicationBuilder();
    }
}