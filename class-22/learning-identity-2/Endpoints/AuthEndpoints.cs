using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using learning_identity.Services;

namespace learning_identity.Endpoints;

/// <summary>
/// Maps all authentication endpoints: two login methods (cookie + JWT) and
/// four protected routes that show how multiple authentication schemes work together.
/// </summary>
public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        // ---- COOKIE LOGIN -------------------------------------------------
        // Two ClaimsIdentity objects are attached to one ClaimsPrincipal to show
        // that a user can hold multiple identities at once (e.g. a national ID
        // plus a passport). SignInAsync writes them all into the cookie.
        app.MapGet("/login-with-cookie", async (string username, string password, HttpContext context, IUserService userService) =>
        {
            if (!userService.IsValid(username, password))
            {
                return Results.Unauthorized();
            }

            var mainIdentity = new ClaimsIdentity(
                userService.GetClaims(username, "cookie"),
                CookieAuthenticationDefaults.AuthenticationScheme);
            var educationIdentity = new ClaimsIdentity(
                userService.GetEducationClaims(),
                CookieAuthenticationDefaults.AuthenticationScheme);

            var claimsPrincipal = new ClaimsPrincipal([mainIdentity, educationIdentity]);
            await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal);

            return Results.Ok("Logged in with Cookie!");
        });

        // ---- JWT LOGIN ----------------------------------------------------
        // No cookie is written. Instead a signed token is returned; the client
        // must send it back in the "Authorization: Bearer <token>" header.
        app.MapGet("/login-with-jwt", (string username, string password, IUserService userService, ITokenService tokenService) =>
        {
            if (!userService.IsValid(username, password))
            {
                return Results.Unauthorized();
            }

            var claims = userService.GetClaims(username, "jwt");
            return Results.Ok(new { token = tokenService.CreateToken(claims) });
        });

        // ---- PROTECTED BY THE DEFAULT SCHEME (cookie) --------------------
        app.MapGet("/secure", () => "This is secure route")
            .RequireAuthorization();

        // ---- PROTECTED BY THE COOKIE SCHEME ONLY --------------------------
        app.MapGet("/secure-cookie", () => "Access via Cookie only")
            .RequireAuthorization(new AuthorizeAttribute { AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme });

        // ---- PROTECTED BY THE JWT SCHEME ONLY -----------------------------
        app.MapGet("/secure-jwt", () => "Access via JWT only")
            .RequireAuthorization(new AuthorizeAttribute { AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme });

        // ---- PROTECTED BY EITHER SCHEME -----------------------------------
        app.MapGet("/secure-both", () => "Access via both cookie and jwt")
            .RequireAuthorization(new AuthorizeAttribute
            {
                AuthenticationSchemes = $"{CookieAuthenticationDefaults.AuthenticationScheme}, {JwtBearerDefaults.AuthenticationScheme}"
            });
    }
}