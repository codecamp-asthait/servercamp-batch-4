using consumer.Workers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHostedService<LogConsumer>();

var app = builder.Build();
app.UseHttpsRedirection();

await app.RunAsync();
