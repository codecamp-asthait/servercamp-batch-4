# learning-identity-3-manual — Manual Multi-Scheme Auth (AuthMetadata)

This is the **new** under-the-hood lesson. It re-implements what `UseAuthentication` + per-scheme `RequireAuthorization` do, by hand:

- endpoints declare which scheme(s) they accept via **endpoint metadata** (`WithMetadata(new AuthMetadata("Cookies"))`)
- a custom **`ManualAuthMiddleware`** reads that metadata on every request and authenticates with the matching scheme
- **Cookie** scheme: decrypts the `codecamp` cookie with **DataProtection**
- **Bearer** scheme: validates the JWT manually

Credentials: `codecamp` / `password`

> **Intentionally simplified and insecure** — its job is to show how endpoint metadata drives authentication, the same idea behind `AuthorizeAttribute.AuthenticationSchemes`.

## Files

| File | Purpose |
| --- | --- |
| `Program.cs` | Adds DataProtection, registers the middleware, login + protected endpoints. |
| `AuthConstants.cs` | Shared cookie name, protector purpose and JWT key. |
| `Middleware/AuthMetadata.cs` | The endpoint-metadata class holding the required scheme names. |
| `Middleware/ManualAuthMiddleware.cs` | The hand-rolled authentication middleware. |

## How it works, step by step

### 1. Endpoints declare their schemes (`Program.cs`)

```csharp
app.MapGet("/secure-cookie", () => "Access via Cookie only")
    .WithMetadata(new AuthMetadata("Cookies"));

app.MapGet("/secure-jwt", () => "Access via JWT only")
    .WithMetadata(new AuthMetadata("Bearer"));
```

`WithMetadata` attaches an `AuthMetadata` object to the endpoint. This is the manual equivalent of:

```csharp
.RequireAuthorization(new AuthorizeAttribute { AuthenticationSchemes = "Cookies" })
```

### 2. Middleware reads the metadata (`ManualAuthMiddleware`)

```csharp
var endpoint = context.GetEndpoint();
var metadata = endpoint?.Metadata.GetMetadata<AuthMetadata>();
if (metadata == null) { await _next(context); return; }   // public route
```

For protected routes it:

1. Starts with an empty `ClaimsPrincipal`.
2. Reads the scheme names from the metadata (supports `"Cookies, Bearer"`).
3. Tries each scheme and adds a `ClaimsIdentity` on success.
4. Returns **401** if no scheme produced an identity.

### 3. Cookie scheme — DataProtection

`/login-with-cookie` encrypts claims with DataProtection and stores them in a cookie:

```csharp
var protector = idp.CreateProtector("codecamp-protector");
var encryptedData = protector.Protect($"username:{username},role:admin");
context.Response.Headers["set-cookie"] = $"codecamp={encryptedData};HttpOnly;Path=/";
```

On the next request the middleware finds the `codecamp` cookie, **unprotects** it, and parses the `key:value,key:value` payload into claims:

```csharp
var payload = protector.Unprotect(protectedPayload);              // "username:codecamp,role:admin"
var claims = payload.Split(',').Select(pair => ...);              // -> 2 claims
context.User.AddIdentity(new ClaimsIdentity(claims, "Cookies"));
```

### 4. Bearer scheme — manual JWT validation

Same as Class-22's manual project: read `Authorization: Bearer <token>`, `handler.ValidateToken(...)`, add the claims as a `"Bearer"` identity. A tampered or expired token is swallowed and the route stays unauthenticated.

## Compare with `learning-identity-3`

| Concern | Framework (`learning-identity-3`) | Manual (`learning-identity-3-manual`) |
| --- | --- | --- |
| Declare accepted schemes | `RequireAuthorization(new AuthorizeAttribute { AuthenticationSchemes = ... })` | `.WithMetadata(new AuthMetadata("Cookies"))` |
| Read schemes per route | `UseAuthentication` + authorization middleware | `ManualAuthMiddleware` reading endpoint metadata |
| Cookie encryption | cookie auth handler (DataProtection built-in) | explicit `protector.Protect(...)` / `Unprotect(...)` |
| Bearer validation | `AddJwtBearer` middleware | `JwtSecurityTokenHandler.ValidateToken` |
| 401 on failure | automatic | manual status-code + write |
| Users | real database (Identity + EF Core) | hard-coded `codecamp` / `password` |

## Test it

```bash
dotnet run   # http://localhost:5087
```

```bash
# Cookie flow
curl -i "http://localhost:5087/login-with-cookie?username=codecamp&password=password"
curl -i -b "codecamp=<cookie-value>" "http://localhost:5087/secure-cookie"   # 200
curl -i "http://localhost:5087/secure-cookie"                                  # 401

# JWT flow
TOKEN=$(curl -s "http://localhost:5087/login-with-jwt?username=codecamp&password=password" | grep -oP '"token":"\K[^"]+')
curl -i -H "Authorization: Bearer $TOKEN" "http://localhost:5087/secure-jwt"   # 200
curl -i -H "Authorization: Bearer $TOKEN" "http://localhost:5087/secure-cookie" # 401 (cookie-only route)
```

## Key takeaways

- **Endpoint metadata** is how the framework knows which schemes a route accepts — `WithMetadata` is the low-level version of `AuthenticationSchemes`.
- A middleware can authenticate with *multiple* schemes and combine their identities into one `ClaimsPrincipal`.
- DataProtection is what actually encrypts cookie values in real apps.