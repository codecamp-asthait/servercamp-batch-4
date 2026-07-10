// dependency injection

using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
var app = builder.Build();

// Middleware Confdiguration
if (app.Environment.IsDevelopment()) app.MapOpenApi();
app.UseHttpsRedirection();

// Endpoint Configuration
app.MapPost("/product", (HttpContext context, [FromBody] Product product) =>
{
    Console.WriteLine($"Received product: {product.Name}, Price: {product.Price}");
    return Results.Ok(new { Message = "Product added successfully" });
});

app.MapGet("/weatherforecast", (string message) =>
{
    Console.WriteLine($"Received message: {message}");
    return Results.Ok(new { Message = message });
})
.WithName("GetWeatherForecast");

app.Run();

class Product
{
    public string Name { get; set; }
    public decimal Price { get; set; }
}


// Dependency Injection
// Middleware
// Endpoint