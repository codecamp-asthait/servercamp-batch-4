# learning-identity-manual — Manual Cookie Authentication

This project re-implements the login flow from `learning-identity` **by hand**. Instead of `AddCookie`/`SignInAsync`, a custom middleware reads the raw cookie, parses it, and builds the `ClaimsPrincipal` itself.

Credentials: `shafayet` / `password`

> **This is intentionally simplified and insecure** (no encryption, expiry, or tamper-proofing). Its only job is to reveal what the framework does for you under the hood. Do not use this in a real app.

## What it demonstrates

- A custom `IMiddleware`-style class: `ManualCookieAuthMiddleware`
- Reading the `Cookie` request header directly
- Parsing a hand-rolled cookie format: `codecamp-4=secret:0123456789`
- Building `Claims` → `ClaimsIdentity` → `ClaimsPrincipal` manually
- Setting a raw cookie via the `Set-Cookie` response header
- Reading claims from `HttpContext.User` manually (no `RequireAuthorization`)

## Files

| File | Purpose |
| --- | --- |
| `Program.cs` | Registers the middleware and defines `/login` + `/cookie-authorized`. |
| `Middleware/ManualCookieAuthMiddleware.cs` | Parses the raw cookie and sets `context.User`. |
| `Services/IUserService.cs` / `Services/UserService.cs` | Same user-validation service as the other project. |
| `learning-identity-manual.http` | Ready-made requests to test login and the protected endpoint. |

## How it works, step by step

### 1. Login sets a raw cookie (`Program.cs`)

```csharp
app.MapGet("/login", (string username, string password, HttpContext context, IUserService userService) =>
{
    if (!userService.IsValid(username, password)) return Results.Unauthorized();

    var secret = $"secret:0123456789";
    context.Response.Headers["set-cookie"] = $"codecamp-4={secret}";

    return Results.Ok("Login Successful");
});
```

No framework magic here — we just write a `Set-Cookie` header ourselves. The cookie's value is our own hand-rolled format:

```
codecamp-4 = secret:0123456789
             └─key──┘ └──value─┘
```

### 2. Middleware reads the cookie on every request

```csharp
app.UseMiddleware<ManualCookieAuthMiddleware>();
```

`ManualCookieAuthMiddleware.InvokeAsync` runs on every request, before the endpoints:

```csharp
// 1. Find the codecamp-4 cookie in the Cookie header
var authCookie = context.Request.Headers
    .Cookie.FirstOrDefault(c => c?.StartsWith(CookieName, StringComparison.Ordinal) == true);

// 2. Split the payload "secret:0123456789" into key and value
var payload = authCookie.Split("=").Last();     // "secret:0123456789"
var parts = payload.Split(":");                 // ["secret", "0123456789"]
var key = parts[0];
var value = parts[1];

// 3. Validate and build the user identity
if (key == SecretKey && value == SecretValue)
{
    var claims = new List<Claim> { new(key, value) };
    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    context.User = new ClaimsPrincipal(claimsIdentity);
}

await _next(context);
```

This is the equivalent of what `UseAuthentication()` + `AddCookie` did in the other project — but we are doing it ourselves, reading the cookie byte-for-byte.

### 3. Endpoint checks the claim manually

```csharp
app.MapGet("/cookie-authorized", (HttpContext context) =>
{
    var claim = context.User.FindFirst("secret");

    if (claim == null || claim.Value != "0123456789") return Results.Unauthorized();

    return Results.Ok("You're authenticated");
});
```

There is no `.RequireAuthorization()` here. The endpoint looks up the claim itself and returns **401** if it is missing or wrong.

## Compare with `learning-identity`

| Step | Framework version | Manual version |
| --- | --- | --- |
| Store cookie on login | `SignInAsync` (encrypted, safe) | raw `Set-Cookie` header |
| Read cookie per request | `UseAuthentication` | `ManualCookieAuthMiddleware` |
| Build identity | automatic | manual claim building |
| Validate cookie | built-in (signature/expiry) | simple string compare |
| Protect endpoint | `.RequireAuthorization()` | manual `FindFirst` check |

## Test it

Run and click through `learning-identity-manual.http`, or use curl:

```bash
dotnet run   # http://localhost:5083
```

```bash
# Login — cookie is codecamp-4=secret:0123456789
curl -i "http://localhost:5083/login?username=shafayet&password=password"

# Without a cookie → 401
curl -i "http://localhost:5083/cookie-authorized"

# With the cookie → 200 "You're authenticated"
curl -i -b "codecamp-4=secret:0123456789" "http://localhost:5083/cookie-authorized"

# Wrong value → 401
curl -i -b "codecamp-4=secret:0000000000" "http://localhost:5083/cookie-authorized"
```

## Key takeaways

- Every request carries the cookie; the middleware runs first and decides who `context.User` is.
- The framework's cookie scheme does **all** of this for you — plus encryption, expiry and tamper detection.
- The identity model (`Claims` → `ClaimsIdentity` → `ClaimsPrincipal`) is the same in both projects.