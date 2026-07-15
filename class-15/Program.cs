using Class15.Middleware;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var pipeline = new PipelineBuilder()
    .Use<HeaderMiddleware>()
    .Use<AuthMiddleware>()
    .Use<LoggingMiddleware>()
    .Build(RequestHandler.Handle);

app.Run(ctx => pipeline(ctx));

app.Run();