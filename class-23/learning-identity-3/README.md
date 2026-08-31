# learning-identity-3 — Identity + EF Core + JWT + Policies

The **framework way** of real user management. Users live in a PostgreSQL database managed by **ASP.NET Core Identity**, login issues a **JWT**, and routes are protected by **claim-based policies** derived from the email domain.

## What it demonstrates

- `AddDbContext` + `UseNpgsql` — EF Core with PostgreSQL
- `ApplicationDbContext : IdentityDbContext<IdentityUser>` — the Identity tables
- `AddIdentity<IdentityUser, IdentityRole>` — password hashing, user store, token providers
- `UserManager.CreateAsync` / `FindByEmailAsync` / `CheckPasswordAsync` — registration + login
- JWT with **issuer/audience validation** (unlike Class-22)
- Claims derived from the **email domain**: `org` (ait / optimizely / fieldnation) and `role` (admin / user)
- **Claim-based policies**: inline `RequireClaim(...)` + a named `admin-policy`

## Files

| File | Purpose |
| --- | --- |
| `Program.cs` | Wiring: DbContext, Identity, JwtBearer, policy, middleware. |
| `ApplicationDbContext.cs` | The Identity EF Core context. |
| `Services/IUserService.cs` + `UserService.cs` | Maps email → organization and role claims. |
| `Services/ITokenService.cs` + `TokenService.cs` | Creates signed JWTs (issuer/audience). |
| `Endpoints/AuthEndpoints.cs` | `/register`, `/login` and all protected routes. |
| `Migrations/` | Database schema (Identity tables). |

## How it works, step by step

### 1. Database (`Program.cs` + `ApplicationDbContext.cs`)

```csharp
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddIdentity<IdentityUser, IdentityRole>(options => { /* relaxed demo rules */ })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();
```

`ApplicationDbContext` extends `IdentityDbContext<IdentityUser>`, which adds the `AspNetUsers`, `AspNetRoles`, `AspNetUserClaims`, etc. tables. The password rules are relaxed so students can register simple demo passwords.

### 2. JWT validation with issuer/audience

```csharp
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
            IssuerSigningKey = new SymmetricSecurityKey(key)
        };
    });
```

Unlike Class-22, the token now carries an **issuer** and **audience**, and the JwtBearer middleware validates them. The key/issuer/audience must match what `TokenService` uses to create tokens.

### 3. Register (`Endpoints/AuthEndpoints.cs`)

```csharp
var user = new IdentityUser { UserName = email, Email = email };
var result = await userManager.CreateAsync(user, password);
return !result.Succeeded ? Results.BadRequest(result.Errors) : Results.Ok("User Created");
```

`UserManager` hashes the password and stores the user — you never store or compare plaintext passwords.

### 4. Login — email domain → claims

```csharp
var user = await userManager.FindByEmailAsync(email);
var isPasswordValid = await userManager.CheckPasswordAsync(user, password);

var organization = userService.GetOrganization(email);  // e.g. "ait"
var role = userService.GetRole(email);                  // e.g. "admin"

var claims = new List<Claim>
{
    new(JwtRegisteredClaimNames.Email, email),
    new("org", organization),
    new(ClaimTypes.Role, role)
};
var token = tokenService.CreateToken(claims);
```

| Email | `org` | `role` |
| --- | --- | --- |
| `shafayet@ait.com` | ait | admin |
| `someone@ait.com` | ait | user |
| `anyone@optimizely.com` | optimizely | user |
| `anyone@fieldnation.com` | fieldnation | user |
| `x@unknown.com` | unknown | user |

### 5. Claim-based policies

```csharp
app.MapGet("/ait-admin-resources", () => Results.Ok("AIT admin resources"))
    .RequireAuthorization(policy => policy
        .RequireClaim("org", "ait")
        .RequireClaim(ClaimTypes.Role, "admin"));

app.MapGet("/ait-partial-ceo-resources", () => Results.Ok("AIT CEO resources"))
    .RequireAuthorization("admin-policy");   // named policy from Program.cs
```

> **Why `ClaimTypes.Role`?** The JwtBearer handler maps the JWT `role` claim to `ClaimTypes.Role` (`http://schemas.microsoft.com/.../role`) on inbound. Policies must check the **mapped** claim type, or admin routes would always return 403.

| Route | Required claims |
| --- | --- |
| `/ait-resources` | `org = ait` |
| `/ait-admin-resources` | `org = ait` + `role = admin` |
| `/optimizely-resources` | `org = optimizely` |
| `/fieldnation-resources` | `org = fieldnation` |
| `/ait-partial-ceo-resources` | `admin-policy` (org=ait + role=admin) |

## Test it

Requires PostgreSQL on `localhost:5434` with the migrations applied (`dotnet ef database update`).

```bash
dotnet run   # http://localhost:5086
```

```bash
# Register + login an admin
curl "http://localhost:5086/register?email=shafayet@ait.com&password=password"
TOKEN=$(curl -s "http://localhost:5086/login?email=shafayet@ait.com&password=password" | grep -oP '"token":"\K[^"]+')

curl -i -H "Authorization: Bearer $TOKEN" "http://localhost:5086/ait-admin-resources"   # 200
curl -i -H "Authorization: Bearer $TOKEN" "http://localhost:5086/optimizely-resources"  # 403
```

## Key takeaways

- Identity gives you real users, roles and claims with secure password hashing for free.
- JWT claims become the input for policies — decide access by claims, not by who the user is.
- Issuer/audience validation makes tokens usable across only the intended app.