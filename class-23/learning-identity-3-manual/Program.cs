using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.IdentityModel.Tokens;
using learning_identity_3_manual;
using learning_identity_3_manual.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Register DataProtection so IDataProtectionProvider can be injected.
// /login-with-cookie uses it to ENCRYPT the cookie, and ManualAuthMiddleware
// uses it to DECRYPT the cookie on later requests.
builder.Services.AddDataProtection();

var app = builder.Build();

// Our hand-rolled multi-scheme authentication middleware.
app.UseMiddleware<ManualAuthMiddleware>();

// ---- COOKIE LOGIN -----------------------------------------------------
// Encrypts "username:...,role:admin" with DataProtection and stores it in a
// cookie. On later requests ManualAuthMiddleware unprotects it and builds claims.
app.MapGet("/login-with-cookie", (string username, string password, HttpContext context, IDataProtectionProvider idp) =>
{
    if (username != "codecamp" || password != "password")
    {
        return Results.Unauthorized();
    }

    var protector = idp.CreateProtector(AuthConstants.ProtectorPurpose);
    var encryptedData = protector.Protect($"username:{username},role:admin");

    context.Response.Headers["set-cookie"] = $"{AuthConstants.CookieName}={encryptedData};HttpOnly;Path=/";
    return Results.Ok("Logged in with Cookie!");
});

// ---- JWT LOGIN --------------------------------------------------------
// Creates a signed token the same way as before. The client must send it as
// "Authorization: Bearer <token>".
app.MapGet("/login-with-jwt", (string username, string password) =>
{
    if (username != "codecamp" || password != "password")
    {
        return Results.Unauthorized();
    }

    var claims = new List<Claim>
    {
        new(ClaimTypes.Name, username),
        new(ClaimTypes.Role, "admin"),
        new("auth_type", "jwt")
    };

    var tokenDescriptor = new SecurityTokenDescriptor
    {
        Subject = new ClaimsIdentity(claims),
        Expires = DateTime.UtcNow.AddMinutes(30),
        SigningCredentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(AuthConstants.SecretKey)),
            SecurityAlgorithms.HmacSha256Signature)
    };

    var handler = new JwtSecurityTokenHandler();
    return Results.Ok(new { token = handler.WriteToken(handler.CreateToken(tokenDescriptor)) });
});

// ---- PROTECTED ROUTES -------------------------------------------------
// Instead of RequireAuthorization, we attach AuthMetadata via WithMetadata.
// ManualAuthMiddleware reads it and picks which schemes to try.
app.MapGet("/secure-cookie", () => "Access via Cookie only")
    .WithMetadata(new AuthMetadata("Cookies"));

app.MapGet("/secure-jwt", () => "Access via JWT only")
    .WithMetadata(new AuthMetadata("Bearer"));

app.Run();