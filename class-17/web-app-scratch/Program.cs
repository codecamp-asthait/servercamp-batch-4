var builder = WebApplicationFactory.CreateBuilder();

var app = builder.Build();

app.MapGet("/test", (RequestContext context) =>
{
    return "Ok";
});

app.MapPost("/post-call", (RequestContext context) =>
{
    var body = context.Body;
    return "Ok";
});


await app.RunAsync();