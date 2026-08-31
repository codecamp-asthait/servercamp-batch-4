using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using learning_identity;
using learning_identity.Endpoints;
using learning_identity.Services;

var builder = WebApplication.CreateBuilder(args);

// 1) DATABASE — PostgreSQL via EF Core.
// The connection string lives in appsettings.json (ConnectionStrings:DefaultConnection).
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// 2) ASP.NET CORE IDENTITY — users, roles and password hashing.
// Password rules are relaxed here so students can register weak demo passwords.
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 1;
    options.Password.RequiredUniqueChars = 0;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// 3) JWT BEARER AUTHENTICATION — validates the tokens issued by /login.
// JwtBearer is set as the DEFAULT scheme so UseAuthentication and
// RequireAuthorization() work without naming a scheme everywhere.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "learning-identity-framework",
            ValidAudience = "learning-identity-framework",
            IssuerSigningKey = new SymmetricSecurityKey("a-very-long-and-secure-secret-key-at-least-32-chars"u8.ToArray())
        };
    });

// 4) AUTHORIZATION — a named policy used by /ait-partial-ceo-resources.
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("admin-policy", policy =>
    {
        policy.RequireClaim("org", "ait");
        policy.RequireClaim(ClaimTypes.Role, "admin");
    });
});

// 5) OUR SERVICES (dependency injection)
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITokenService, TokenService>();

var app = builder.Build();

// 6) MIDDLEWARE — restores the user from the Bearer token, then enforces policies.
app.UseAuthentication();
app.UseAuthorization();

// 7) ALL AUTH ENDPOINTS
app.MapAuthEndpoints();

app.Run();