using learning_redis;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
{
    var connectionString = sp.GetRequiredService<IConfiguration>().GetConnectionString("Redis")
                           ?? throw new InvalidOperationException("Redis connection string is missing");

    var lazy = new Lazy<ConnectionMultiplexer>(() => ConnectionMultiplexer.Connect(connectionString));
    return lazy.Value;
});

builder.Services.AddHealthChecks()
    .AddCheck<RedisHealthCheck>("Redis");

builder.Services.AddControllers();

var app = builder.Build();
app.MapHealthChecks("/health");
app.MapControllers();

app.UseHttpsRedirection();

var subscriber = app.Services
    .GetRequiredService<IConnectionMultiplexer>()
    .GetSubscriber();

await subscriber.SubscribeAsync(RedisChannel.Literal("system-notifications"), (channel, message) =>
{
    Console.WriteLine($"Received message: {message}");
});

app.Run();
