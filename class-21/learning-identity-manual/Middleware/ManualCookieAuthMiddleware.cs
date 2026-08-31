using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace learning_identity_manual.Middleware;

/// <summary>
/// Reads the raw "codecamp-4" cookie on every request and, if its hand-rolled
/// payload is valid, builds the <see cref="ClaimsPrincipal"/> manually.
/// This re-implements (insecurely) what UseAuthentication + AddCookie do in the
/// learning-identity project — purely for learning what the framework does under the hood.
/// </summary>
public class ManualCookieAuthMiddleware
{
    private const string CookieName = "codecamp-4";
    private const string SecretKey = "secret";
    private const string SecretValue = "0123456789";

    private readonly RequestDelegate _next;

    public ManualCookieAuthMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // 1) FIND THE COOKIE
        // The Cookie header can contain multiple cookies separated by "; ".
        // Pick the one that starts with our cookie name.
        var authCookie = context.Request.Headers
            .Cookie.FirstOrDefault(c => c?.StartsWith(CookieName, StringComparison.Ordinal) == true);

        if (authCookie is not null)
        {
            // 2) PARSE THE PAYLOAD
            // Raw cookie looks like:  codecamp-4=secret:0123456789
            // After '='  -> "secret:0123456789"
            // Split on ':' -> key = "secret", value = "0123456789".
            var payload = authCookie.Split("=").Last();
            var parts = payload.Split(":");
            var key = parts[0];
            var value = parts[1];

            // 3) VALIDATE AND BUILD THE USER IDENTITY
            // Only if the key/value match do we treat the request as authenticated.
            if (key == SecretKey && value == SecretValue)
            {
                var claims = new List<Claim> { new(key, value) };
                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                context.User = new ClaimsPrincipal(claimsIdentity);
            }
        }

        // Always let the request continue; the endpoint decides authorization itself.
        await _next(context);
    }
}