using System.Security.Claims;
using learning_identity_manual.Middleware;
using learning_identity_manual.Services;

var builder = WebApplication.CreateBuilder(args);

// Register our user service for dependency injection.
// NOTE: there is NO AddAuthentication/AddCookie here — authentication is
// handled manually by the custom middleware registered below.
builder.Services.AddScoped<IUserService, UserService>();

var app = builder.Build();

// Run our custom middleware on EVERY request.
// It reads the raw codecamp-4 cookie and sets context.User manually,
// playing the role that UseAuthentication + AddCookie filled in learning-identity.
app.UseMiddleware<ManualCookieAuthMiddleware>();

// PROTECTED ENDPOINT (manual check)
// No RequireAuthorization() here — the endpoint looks up the claim itself
// and returns 401 when the cookie is missing or carries the wrong value.
app.MapGet("/cookie-authorized", (HttpContext context) =>
{
    var claim = context.User.FindFirst("secret");

    if (claim == null || claim.Value != "0123456789") return Results.Unauthorized();

    return Results.Ok("You're authenticated");
});

// LOGIN ENDPOINT (manual cookie)
// Instead of SignInAsync we write the Set-Cookie header directly,
// using our own cookie format:  codecamp-4=secret:0123456789
app.MapGet("/login", (string username, string password, HttpContext context, IUserService userService) =>
{
    if (!userService.IsValid(username, password)) return Results.Unauthorized();

    var secret = $"secret:0123456789";

    context.Response.Headers["set-cookie"] = $"codecamp-4={secret}";

    return Results.Ok("Login Successful");
});

app.Run();