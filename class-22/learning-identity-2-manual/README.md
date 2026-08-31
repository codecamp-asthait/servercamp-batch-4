# learning-identity-2-manual — Manual JWT Authentication

This project re-implements the JWT flow from `learning-identity-2` **by hand** — no `AddJwtBearer` middleware. `/login-with-jwt` creates a signed token and `/secure` validates it manually with `JwtSecurityTokenHandler.ValidateToken`.

Credentials: `codecamp` / `password`

> **Intentionally simplified** (short key, no issuer/audience, no logging). Its job is to reveal what the `JwtBearer` middleware does for you under the hood.

## What it demonstrates

- Building a JWT manually: `SecurityTokenDescriptor` → `JwtSecurityTokenHandler`
- Reading the `Authorization: Bearer <token>` header directly
- `TokenValidationParameters` — the validation rules
- `handler.ValidateToken(...)` — verifying signature + expiry by hand
- Returning `401` when the token is missing, malformed, or expired

## Files

| File | Purpose |
| --- | --- |
| `Program.cs` | Both endpoints in one file, heavily commented for learning. |
| `learning-identity-2-manual.http` | Ready-made requests to login and call the secure endpoint. |

## How it works, step by step

### 1. Login creates the token (`Program.cs`)

```csharp
var tokenDescription = new SecurityTokenDescriptor
{
    Subject = new ClaimsIdentity(claims),          // claims to embed
    Expires = DateTime.UtcNow.AddMinutes(30),      // lifetime
    SigningCredentials = new SigningCredentials(   // how it is signed
        new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
        SecurityAlgorithms.HmacSha256Signature)
};

var handler = new JwtSecurityTokenHandler();
var jwt = handler.WriteToken(handler.CreateToken(tokenDescription));
return Results.Ok(new { token = jwt });
```

The result is a JWT string with three parts separated by dots:

```
eyJhbGciOiJIUzI1NiJ9.eyJuYW1lIjoiY29kZWNhbXAiLCJy... .cJ7...signature
└──── header ────┘└───────────── payload (claims) ─────────┘└─ signature ─┘
```

### 2. Secure validates the token manually

```csharp
// 1) Is there a "Bearer ..." header at all?
var authHeader = context.Request.Headers.Authorization.ToString();
if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer "))
    return Results.Unauthorized();

// 2) Pull the token out of the header.
var token = authHeader.Replace("Bearer ", "");

// 3) The rules the token must satisfy.
var parameters = new TokenValidationParameters
{
    ValidateIssuer = false,
    ValidateAudience = false,
    ValidateLifetime = true,
    ValidateIssuerSigningKey = true,
    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
};

// 4) Validate — any failure (bad signature, expired, wrong format) -> 401.
try
{
    var principal = handler.ValidateToken(token, parameters, out _);
    var username = principal.FindFirst(ClaimTypes.Name)?.Value;
    var role = principal.FindFirst(ClaimTypes.Role)?.Value;
    return Results.Ok(new { message = "Access Granted!", username, role });
}
catch
{
    return Results.Unauthorized();
}
```

This is exactly what the `JwtBearer` middleware did in `learning-identity-2`: read the header, check the scheme, validate the token, and populate `context.User`.

## Compare with `learning-identity-2`

| Step | Framework version | Manual version |
| --- | --- | --- |
| Create token | `ITokenService.CreateToken` | `JwtSecurityTokenHandler` inline |
| Read the header | `UseAuthentication` + `AddJwtBearer` | manual `Headers.Authorization` parsing |
| Validate token | configured `TokenValidationParameters` | `handler.ValidateToken` by hand |
| Build `context.User` | automatic | only inside the endpoint |
| Protect endpoint | `.RequireAuthorization(...)` | `try/catch` around validation |

## Test it

Run and click through `learning-identity-2-manual.http`, or use curl:

```bash
dotnet run   # http://localhost:5084
```

```bash
# Get a token
TOKEN=$(curl -s "http://localhost:5084/login-with-jwt?username=codecamp&password=password" | grep -oP '"token": "\K[^"]+')

# Valid token -> 200 "Access Granted!"
curl -i -H "Authorization: Bearer $TOKEN" "http://localhost:5084/secure"

# Missing header -> 401
curl -i "http://localhost:5084/secure"

# Tampered token -> 401
curl -i -H "Authorization: Bearer ${TOKEN}x" "http://localhost:5084/secure"
```

## Key takeaways

- A JWT is just a signed blob of claims — validation is: check the header, verify the signature, check the expiry.
- `AddJwtBearer` automates every step shown here (and adds security hardening you should keep).
- The signing key must match between creation and validation, or validation always fails.