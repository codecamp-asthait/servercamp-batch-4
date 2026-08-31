# learning-identity-2 — Cookie + JWT with the Framework

This project shows the **framework way** of supporting **two authentication schemes at once**: the cookie scheme (from Class-21) **plus** JWT bearer tokens. Clients can authenticate with a cookie *or* a token, and each protected endpoint decides which scheme(s) it accepts.

Credentials: `codecamp` / `password`

## What it demonstrates

- Registering **two schemes**: `AddCookie` (default) + `AddJwtBearer`
- Replacing cookie **redirects** with plain `401/403` status codes (API-style)
- `TokenValidationParameters` — how the JwtBearer middleware validates tokens
- `AuthenticationSchemes` on `AuthorizeAttribute` — per-endpoint scheme selection
- A `ClaimsPrincipal` with **multiple identities** (main claims + education claims)
- `IUserService`, `ITokenService`, `AuthEndpoints` — code extracted out of `Program.cs`

## Files

| File | Purpose |
| --- | --- |
| `Program.cs` | Registers both schemes, the middleware, and wires services. |
| `Services/IUserService.cs` + `UserService.cs` | Validates the demo user and builds claims. |
| `Services/ITokenService.cs` + `TokenService.cs` | Creates signed JWT tokens. |
| `Endpoints/AuthEndpoints.cs` | All login + protected endpoints, as an extension method. |
| `learning-identity-2.http` | Ready-made requests for all six endpoints. |

## How it works, step by step

### 1. Register both schemes (`Program.cs`)

```csharp
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
        // ...OnRedirectToAccessDenied -> 403
    })
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
        };
    });
```

- Cookie is the **default** scheme; JwtBearer is added as a **second** scheme.
- By default the cookie handler *redirects* to a login page when unauthenticated — for an API we override the events to return `401/403` JSON-style status codes instead.
- `TokenValidationParameters` tells the JwtBearer middleware the rules for validating tokens (here: check lifetime + signature, skip issuer/audience for the demo).

### 2. Login — two ways

**Cookie** (`/login-with-cookie`) — builds a principal with **two identities** and stores it in a cookie:

```csharp
var mainIdentity = new ClaimsIdentity(userService.GetClaims(username, "cookie"), "Cookies");
var educationIdentity = new ClaimsIdentity(userService.GetEducationClaims(), "Cookies");
var claimsPrincipal = new ClaimsPrincipal([mainIdentity, educationIdentity]);
await context.SignInAsync("Cookies", claimsPrincipal);
```

A user holding two `ClaimsIdentity` objects is like carrying a national ID plus a passport — both are about you, but they contain different claims.

**JWT** (`/login-with-jwt`) — returns a signed token instead of a cookie:

```csharp
var claims = userService.GetClaims(username, "jwt");
return Results.Ok(new { token = tokenService.CreateToken(claims) });
```

`TokenService.CreateToken` packs the claims into a `SecurityTokenDescriptor` (claims + 30-min expiry + HMAC signing key) and serializes it with `JwtSecurityTokenHandler`.

### 3. Protect endpoints per scheme (`Endpoints/AuthEndpoints.cs`)

| Endpoint | Scheme(s) required | `AuthenticationSchemes` value |
| --- | --- | --- |
| `/secure` | default (cookie) | *(none — uses the configured default)* |
| `/secure-cookie` | cookie only | `"Cookies"` |
| `/secure-jwt` | JWT only | `"Bearer"` |
| `/secure-both` | cookie **or** JWT | `"Cookies, Bearer"` |

```csharp
app.MapGet("/secure-jwt", () => "Access via JWT only")
    .RequireAuthorization(new AuthorizeAttribute { AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme });
```

When multiple schemes are registered, `AuthenticationSchemes` decides which one(s) a route accepts. `UseAuthentication` tries the cookie first, then the Bearer header.

## Test it

Run and click through `learning-identity-2.http`, or use curl:

```bash
dotnet run   # http://localhost:5082
```

```bash
# Cookie flow
curl -i "http://localhost:5082/login-with-cookie?username=codecamp&password=password"
curl -i -b "codecamp=<cookie-value>" "http://localhost:5082/secure-cookie"   # 200
curl -i "http://localhost:5082/secure-cookie"                                 # 401

# JWT flow
TOKEN=$(curl -s "http://localhost:5082/login-with-jwt?username=codecamp&password=password" | grep -oP '"token": "\K[^"]+')
curl -i -H "Authorization: Bearer $TOKEN" "http://localhost:5082/secure-jwt"  # 200
curl -i -H "Authorization: Bearer $TOKEN" "http://localhost:5082/secure-cookie" # 401 (cookie-only route)
```

## Key takeaways

- One app can support **cookie and JWT at the same time**; `AuthenticationSchemes` picks per endpoint.
- `UseAuthentication` tries each registered scheme in order until one succeeds.
- The JWT signing key must be the **same** everywhere it is created and validated.