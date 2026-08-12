using web_app_scratch.Controllers;

var builder = WebApplicationFactory.CreateBuilder();
builder.Services.AddControllers();

var app = builder.Build();
app.MapControllers();

app.Use(async (ctx, next) =>
{
    Console.WriteLine($"{ctx.Method} {ctx.Path}");
    await next(ctx);
    Console.WriteLine($"=> {ctx.Response}");
});

app.MapGet("/test", (RequestContext context) => "Ok");

app.MapPost("/post-call", (RequestContext context) =>
{
    var body = context.Body;
    return "Ok";
});

app.MapPost("/users", (CreateUserRequest request) =>
{
    return $"Created user {request.Name}";
});

await app.RunAsync(5000);

public record CreateUserRequest(string Name, string Email, int Age);