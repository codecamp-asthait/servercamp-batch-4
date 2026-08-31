using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

// HMAC signing key. The SAME key must be used for creating and validating tokens.
var key = "secret-key-secret-key-secret-key-12345";

// ---- JWT LOGIN ---------------------------------------------------------
// Creates a signed token manually and returns it as JSON. The client must
// send it back in the "Authorization: Bearer <token>" header.
app.MapGet("/login-with-jwt", (string username, string password) =>
{
    if (username != "codecamp" || password != "password")
    {
        return Results.Unauthorized();
    }

    var claims = new List<Claim>
    {
        new(ClaimTypes.Name, username),
        new(ClaimTypes.Role, "admin")
    };

    // Describe what goes inside the token: claims, expiry and how it is signed.
    var tokenDescription = new SecurityTokenDescriptor
    {
        Subject = new ClaimsIdentity(claims),
        Expires = DateTime.UtcNow.AddMinutes(30),
        SigningCredentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256Signature)
    };

    var handler = new JwtSecurityTokenHandler();
    var token = handler.CreateToken(tokenDescription);
    var jwt = handler.WriteToken(token);

    return Results.Ok(new { token = jwt });
});

// ---- SECURE ------------------------------------------------------------
// Validates the Bearer token MANUALLY — no JwtBearer middleware involved.
// This reveals what the framework does for you under the hood.
app.MapGet("/secure", (HttpContext context) =>
{
    var authHeader = context.Request.Headers.Authorization.ToString();

    // 1) Is there a "Bearer ..." header at all?
    if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer "))
    {
        return Results.Unauthorized();
    }

    // 2) Pull the token out of the header.
    var token = authHeader.Replace("Bearer ", "");
    var handler = new JwtSecurityTokenHandler();

    // 3) Describe the rules the token must satisfy.
    var parameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
    };

    // 4) Validate. If the signature, expiry or format is wrong -> 401.
    try
    {
        var principal = handler.ValidateToken(token, parameters, out _);

        var username = principal.FindFirst(ClaimTypes.Name)?.Value;
        var role = principal.FindFirst(ClaimTypes.Role)?.Value;

        return Results.Ok(new
        {
            message = "Access Granted! Your token is valid.",
            username,
            role
        });
    }
    catch
    {
        return Results.Unauthorized();
    }
});

app.Run();