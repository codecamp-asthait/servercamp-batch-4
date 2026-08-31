# learning-identity — Cookie Authentication Scheme

This project shows the **framework way** of doing cookie authentication. With just a few lines of setup, ASP.NET Core handles reading, validating and decrypting the cookie for you.

Credentials: `username` / `password`

## What it demonstrates

- `AddAuthentication` + `AddCookie` — register the cookie authentication scheme
- `Claims`, `ClaimsIdentity`, `ClaimsPrincipal` — the user identity model
- `SignInAsync` — create the auth cookie on login
- `UseAuthentication` / `UseAuthorization` — restore identity on each request and enforce rules
- `RequireAuthorization()` — protect an endpoint
- `IUserService` / `UserService` — user validation extracted out of `Program.cs`

## Files

| File | Purpose |
| --- | --- |
| `Program.cs` | All the wiring: auth scheme, middleware, endpoints. |
| `Services/IUserService.cs` | Contract for user validation and claim building. |
| `Services/UserService.cs` | Hard-coded demo user + claims. Swap this for a real database later. |
| `learning-identity.http` | Ready-made requests to test login and the protected endpoint. |

## How it works, step by step

### 1. Register the scheme (`Program.cs`)

```csharp
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "codecamp-4";
    });
```

This tells the app: *"cookie authentication is the default scheme, and the cookie is called `codecamp-4`."*

```csharp
builder.Services.AddAuthorization();
builder.Services.AddScoped<IUserService, UserService>();
```

`AddAuthorization` registers the authorization engine. `AddScoped<IUserService, UserService>` registers our service so endpoints can request it via DI.

### 2. Add the middleware (`Program.cs`)

```csharp
app.UseAuthentication();
app.UseAuthorization();
```

- `UseAuthentication()` — runs on **every request**. It looks for the `codecamp-4` cookie, validates it, and if valid, restores the user into `HttpContext.User`.
- `UseAuthorization()` — after the identity is known, checks whether the request is allowed.

> Order matters: authentication must come **before** authorization, and both before your endpoints.

### 3. Login (`Program.cs`)

```csharp
app.MapGet("/login", async (string username, string password, HttpContext context, IUserService userService) =>
{
    if (!userService.IsValid(username, password))
    {
        return Results.Unauthorized();
    }

    var claims = userService.GetClaims(username);
    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

    await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal);
    return Results.Ok("Login successful");
});
```

The identity model has three layers:

```
ClaimsPrincipal  (the user)
  └── ClaimsIdentity  (set of claims + the auth type: "Cookies")
        └── Claims  (e.g. username=shafayet, batch=codecamp-4)
```

`SignInAsync` is the magic line — it serializes the `ClaimsPrincipal` into the `codecamp-4` cookie (protected/encrypted) and adds a `Set-Cookie` header to the response.

### 4. Protect an endpoint (`Program.cs`)

```csharp
app.MapGet("/cookie-authorized", () => Results.Ok("You're authenticated by cookie"))
.RequireAuthorization();
```

`RequireAuthorization()` blocks anonymous requests. If no valid cookie is present, the user gets **401 Unauthorized** — the `UseAuthorization` middleware did the checking, no manual code needed.

## Test it

Run and click through `learning-identity.http`, or use curl:

```bash
dotnet run   # http://localhost:5082
```

```bash
# Login — copy the codecamp-4 value from the Set-Cookie header
curl -i "http://localhost:5082/login?username=username&password=password"

# Without a cookie → 401
curl -i "http://localhost:5082/cookie-authorized"

# With the cookie → 200 "You're authenticated by cookie"
curl -i -b "codecamp-4=<cookie-value>" "http://localhost:5082/cookie-authorized"
```

## Key takeaways

- You never touch the raw cookie — the framework handles parsing, decryption and validation.
- `HttpContext.User` is a `ClaimsPrincipal` automatically populated by `UseAuthentication`.
- Authorization is declarative: `.RequireAuthorization()` and the framework enforces it.