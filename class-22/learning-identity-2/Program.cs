using System.Text;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using learning_identity.Endpoints;
using learning_identity.Services;

var builder = WebApplication.CreateBuilder(args);

// 1) REGISTER BOTH AUTHENTICATION SCHEMES
// Cookie is the DEFAULT scheme; JwtBearer is registered as an additional scheme.
// A client can authenticate with EITHER a cookie OR a Bearer token.
var key = "secret-key-secret-key-secret-key-secret-key-secret-key-secret-key";

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        // By default the cookie handler REDIRECTS to a login page when a request
        // is unauthenticated. For an API we want plain 401/403 status codes instead.
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };

        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    })
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
    {
        // Tell the JwtBearer middleware how to validate the tokens it receives.
        // Issuer/Audience are skipped for this demo; lifetime + signing key are validated.
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
        };
    });

// 2) REGISTER AUTHORIZATION AND OUR SERVICES (dependency injection)
builder.Services.AddAuthorization();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITokenService, TokenService>();

var app = builder.Build();

// 3) ADD THE MIDDLEWARE
// UseAuthentication runs on EVERY request: it tries the cookie scheme first,
// and if no cookie is present, tries the JWT Bearer header.
// UseAuthorization then enforces RequireAuthorization() on the endpoints.
app.UseAuthentication();
app.UseAuthorization();

// 4) MAP ALL AUTH ENDPOINTS (login + protected routes)
app.MapAuthEndpoints();

app.Run();