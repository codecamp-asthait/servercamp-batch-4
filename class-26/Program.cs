using FluentValidation;
using FluentValidation.AspNetCore;
using learning_validation_mediatr;
using learning_validation_mediatr.Middlewares;
using learning_validation_mediatr.Stores;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Services.AddMediatR(config =>
{
    config.AddOpenBehavior(typeof(ValidationBehavior<,>));
    config.RegisterServicesFromAssemblyContaining<Program>();
});

builder.Services.AddOpenApi();
builder.Services.AddSingleton<IProductStore, InMemoryProductStore>();
builder.Services.AddControllers();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseMiddleware<GlobalExceptionHandler>();
app.MapControllers();

app.Run();
