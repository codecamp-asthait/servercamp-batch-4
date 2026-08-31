using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.IdentityModel.Tokens;
using learning_identity_3_manual.Middleware;

namespace learning_identity_3_manual.Middleware;

/// <summary>
/// A hand-rolled authentication middleware. On every request it:
///  1. looks at the endpoint's <see cref="AuthMetadata"/> to find the required scheme(s),
///  2. tries to authenticate with each scheme (Cookie or Bearer),
///  3. builds <c>context.User</c> from the identities that succeeded,
///  4. returns 401 if nothing could be authenticated.
/// This is the equivalent of UseAuthentication + per-scheme RequireAuthorization
/// in the framework project, implemented by hand.
/// </summary>
public class ManualAuthMiddleware
{
    private readonly RequestDelegate _next;

    public ManualAuthMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var endpoint = context.GetEndpoint();

        // Routes without AuthMetadata are public — let them through untouched.
        var metadata = endpoint?.Metadata.GetMetadata<AuthMetadata>();
        if (metadata == null)
        {
            await _next(context);
            return;
        }

        // Start from an empty user; each successful scheme adds an identity.
        context.User = new ClaimsPrincipal();

        // AuthMetadata can list several schemes, e.g. "Cookies, Bearer".
        var schemes = metadata.Schemes
            .SelectMany(s => s.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .ToList();

        if (schemes.Count == 0)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Unauthorized: No authentication scheme specified");
            return;
        }

        foreach (var scheme in schemes)
        {
            if (scheme.Equals("Cookies", StringComparison.OrdinalIgnoreCase))
                AuthenticateWithCookie(context);

            if (scheme.Equals("Bearer", StringComparison.OrdinalIgnoreCase))
                AuthenticateWithBearer(context);
        }

        // No scheme produced a valid identity → the request is unauthenticated.
        if (!context.User.Identities.Any())
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Unauthorized: No valid authentication provided.");
            return;
        }

        await _next(context);
    }

    /// <summary>
    /// "Cookies" scheme: unprotect the <c>codecamp</c> cookie and turn its
    /// "key:value,key:value" payload into claims.
    /// </summary>
    private void AuthenticateWithCookie(HttpContext context)
    {
        var protector = context.RequestServices
            .GetRequiredService<IDataProtectionProvider>()
            .CreateProtector(AuthConstants.ProtectorPurpose);

        var cookieHeader = context.Request.Headers.Cookie.ToString();
        if (string.IsNullOrWhiteSpace(cookieHeader)) return;

        // Find our cookie among all the cookies the browser sent.
        var cookie = cookieHeader
            .Split(';', StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim())
            .FirstOrDefault(x => x.StartsWith($"{AuthConstants.CookieName}="));

        if (cookie == null) return;

        try
        {
            // The cookie value was created with protector.Protect("username:...,role:admin").
            // Unprotect it, then split the payload into claims.
            var protectedPayload = cookie[$"{AuthConstants.CookieName}=".Length..];
            var payload = protector.Unprotect(protectedPayload);

            var claims = payload
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(pair => pair.Split(':', 2, StringSplitOptions.RemoveEmptyEntries))
                .Where(parts => parts.Length == 2)
                .Select(parts => new Claim(parts[0], parts[1]));

            context.User.AddIdentity(new ClaimsIdentity(claims, "Cookies"));
        }
        catch
        {
            // Tampered/expired cookie — ignore it and stay unauthenticated.
        }
    }

    /// <summary>
    /// "Bearer" scheme: read the Authorization header and validate the JWT.
    /// </summary>
    private void AuthenticateWithBearer(HttpContext context)
    {
        var authHeader = context.Request.Headers.Authorization.ToString();
        if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer "))
            return;

        var token = authHeader.Replace("Bearer ", "");
        var handler = new JwtSecurityTokenHandler();

        var parameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(AuthConstants.SecretKey))
        };

        try
        {
            var principal = handler.ValidateToken(token, parameters, out _);
            context.User.AddIdentity(new ClaimsIdentity(principal.Claims, "Bearer"));
        }
        catch
        {
            // Invalid token — ignore it and stay unauthenticated.
        }
    }
}