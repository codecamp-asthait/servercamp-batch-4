using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using learning_identity.Services;

var builder = WebApplication.CreateBuilder(args);

// 1) REGISTER THE COOKIE AUTHENTICATION SCHEME
// AddAuthentication tells the app that "Cookies" is the default authentication scheme.
// AddCookie lets us configure how the cookie behaves (here, its name is codecamp-4).
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "codecamp-4";
    });

// 2) REGISTER AUTHORIZATION AND OUR USER SERVICE (dependency injection)
// AddAuthorization registers the authorization engine used by RequireAuthorization().
// AddScoped<IUserService, UserService> lets endpoints receive our service via DI.
builder.Services.AddAuthorization();
builder.Services.AddScoped<IUserService, UserService>();

var app = builder.Build();

// 3) ADD THE MIDDLEWARE
// UseAuthentication runs on EVERY request: it looks for the codecamp-4 cookie,
// validates it, and restores the user into HttpContext.User.
// UseAuthorization then checks whether the request is allowed.
// Order matters: authentication before authorization, both before the endpoints.
app.UseAuthentication();
app.UseAuthorization();

// 4) PROTECTED ENDPOINT
// RequireAuthorization() blocks anonymous requests -> 401 if no valid cookie is sent.
app.MapGet("/cookie-authorized", () =>
{
    return Results.Ok("You're authenticated by cookie");
})
.RequireAuthorization();

// 5) LOGIN ENDPOINT
// Build the identity model in three layers:
//   ClaimsPrincipal (the user)
//     -> ClaimsIdentity (set of claims + the auth type "Cookies")
//       -> Claims (e.g. username, batch)
// SignInAsync serializes the principal into the codecamp-4 cookie
// and sends it to the browser via a Set-Cookie header.
app.MapGet("/login", async (string username, string password, HttpContext context, IUserService userService) =>
{
    if (!userService.IsValid(username, password))
    {
        return Results.Unauthorized();
    }

    var claims = userService.GetClaims(username);
    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

    await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal);
    return Results.Ok("Login successful");
});

app.Run();