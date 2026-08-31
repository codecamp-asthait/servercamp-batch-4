# Class-21: ASP.NET Core Authentication & Identity

This repository contains projects and coursework for learning authentication and identity concepts in ASP.NET Core. You will build the **same login flow twice**:

1. The **proper way** — using the built-in Cookie Authentication scheme.
2. The **manual way** — a custom middleware that parses the raw cookie yourself.

By comparing the two, you understand exactly what the framework does behind the scenes.

## Concepts covered

| Concept | Meaning |
| --- | --- |
| **Authentication** | *Who are you?* Proving a user's identity (e.g. via a login). |
| **Authorization** | *What can you do?* Deciding if an authenticated user is allowed to access something. |
| **Claim** | A single statement about a user, stored as a name/value pair (e.g. `username = shafayet`). |
| **ClaimsIdentity** | A set of claims plus the authentication *type* that produced them. |
| **ClaimsPrincipal** | The logged-in user. It can hold one or more `ClaimsIdentity` objects. |
| **Cookie** | The carrier that stores the authentication ticket on the client between requests. |
| **SignInAsync** | Framework method that serializes the principal into a cookie and sends it to the browser. |
| **UseAuthentication** | Middleware that runs on every request, reads the cookie and restores `HttpContext.User`. |
| **UseAuthorization** | Middleware that enforces authorization requirements (e.g. `[RequireAuthorization]`). |

## Projects

| Project | What it teaches |
| --- | --- |
| [learning-identity](./class-21/learning-identity/README.md) | The ASP.NET Core Cookie Authentication scheme — `AddAuthentication`/`AddCookie`, `SignInAsync`, `UseAuthentication`/`UseAuthorization`, `RequireAuthorization`. Credentials: `username` / `password`. |
| [learning-identity-manual](./class-21/learning-identity-manual/README.md) | The same login flow done **manually** — a custom `ManualCookieAuthMiddleware` parses the raw cookie and builds the `ClaimsPrincipal`. Credentials: `shafayet` / `password`. |

## Suggested learning order

1. **Start with `learning-identity`** — see how easy the framework makes it (a few lines of config).
2. **Then open `learning-identity-manual`** — re-implement the same result by hand.
3. **Compare the two** — the manual version shows the raw cookie format and every step the framework was doing for you (with less security, on purpose).

## How to run

```bash
cd class-21/learning-identity
dotnet run            # http://localhost:5082

cd class-21/learning-identity-manual
dotnet run            # http://localhost:5083
```

Test each project with the bundled `.http` file (REST Client in VS Code) or with curl:

```bash
# 1. Login to get the cookie
curl -i "http://localhost:5082/login?username=username&password=password"

# 2. Call the protected endpoint using the cookie from the login response
curl -i -b "codecamp-4=<cookie-value>" "http://localhost:5082/cookie-authorized"
```

The `.http` files already contain both requests — clicking them in sequence shows login, then the authorized call.