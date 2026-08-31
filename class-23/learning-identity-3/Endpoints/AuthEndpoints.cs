using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.JsonWebTokens;
using learning_identity.Services;

namespace learning_identity.Endpoints;

/// <summary>
/// Maps the auth endpoints: registration, login, and the claim-based
/// protected routes for each organization.
/// </summary>
public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        // ---- REGISTER ---------------------------------------------------
        // Creates a user in the database via ASP.NET Core Identity.
        // UserManager handles password hashing and validation for us.
        app.MapGet("/register", async (string email, string password, UserManager<IdentityUser> userManager) =>
        {
            var user = new IdentityUser
            {
                UserName = email,
                Email = email
            };

            var result = await userManager.CreateAsync(user, password);
            return !result.Succeeded ? Results.BadRequest(result.Errors) : Results.Ok("User Created");
        });

        // ---- LOGIN ------------------------------------------------------
        // Verifies the password against the stored hash, derives the
        // organization/role claims from the email domain, and returns a JWT.
        app.MapGet("/login", async (string email, string password, UserManager<IdentityUser> userManager, IUserService userService, ITokenService tokenService) =>
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return Results.Unauthorized();

            var user = await userManager.FindByEmailAsync(email);
            if (user is null) return Results.Unauthorized();

            var isPasswordValid = await userManager.CheckPasswordAsync(user, password);
            if (!isPasswordValid) return Results.Unauthorized();

            var organization = userService.GetOrganization(email);
            var role = userService.GetRole(email);

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Email, email),
                new("org", organization),
                new(ClaimTypes.Role, role)
            };

            var token = tokenService.CreateToken(claims);
            return Results.Ok(new { token });
        });

        // ---- PROTECTED ROUTES (claim-based authorization) --------------
        // Each route requires specific claims in the token.
        // Note: role is referenced as ClaimTypes.Role here so it matches the
        // claim the JwtBearer handler produces after inbound claim mapping.

        // AIT resources — anyone with org=ait.
        app.MapGet("/ait-resources", () => Results.Ok("You have accessed AIT resources"))
            .RequireAuthorization(policy => policy.RequireClaim("org", "ait"));

        // AIT admin resources — org=ait AND role=admin.
        app.MapGet("/ait-admin-resources", () => Results.Ok("You have accessed AIT admin resources"))
            .RequireAuthorization(policy => policy
                .RequireClaim("org", "ait")
                .RequireClaim(ClaimTypes.Role, "admin"));

        // Optimizely resources — org=optimizely.
        app.MapGet("/optimizely-resources", () => Results.Ok("You have accessed Optimizely resources"))
            .RequireAuthorization(policy => policy.RequireClaim("org", "optimizely"));

        // Fieldnation resources — org=fieldnation.
        app.MapGet("/fieldnation-resources", () => Results.Ok("You have accessed Fieldnation resources"))
            .RequireAuthorization(policy => policy.RequireClaim("org", "fieldnation"));

        // AIT partial CEO resources — uses the named "admin-policy"
        // registered in Program.cs (org=ait + role=admin).
        app.MapGet("/ait-partial-ceo-resources", () => Results.Ok("You have accessed AIT CEO resources"))
            .RequireAuthorization("admin-policy");
    }
}