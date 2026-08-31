# Class-22: ASP.NET Core Authentication — Cookies + JWT

The **extended version of Class-21**: cookie authentication plus **JWT**, showing how **multiple authentication schemes** live in one app. The JWT flow is built **twice** — the framework way, then the manual way. See [class-22/README.md](./class-22/README.md) for the full guide.

## Concepts covered

| Concept | Meaning |
| --- | --- |
| **JWT** | A self-contained, signed token (header.payload.signature) that proves identity without server-side sessions. |
| **Bearer token** | Sent by the client as `Authorization: Bearer <token>` on every request. |
| **Multiple schemes** | An app can support cookie AND JWT at once; each protected route chooses which scheme(s) it accepts. |
| **AuthenticationSchemes** | The `AuthorizeAttribute` property that picks the scheme(s) for an endpoint. |
| **TokenValidationParameters** | The rules (lifetime, signing key, issuer/audience) used to validate a token. |
| **JwtSecurityTokenHandler** | Creates and validates JWT strings. |
| **401 vs 403** | 401 = not authenticated, 403 = authenticated but not allowed. |

## Projects

| Project | What it teaches |
| --- | --- |
| [learning-identity-2](./class-22/learning-identity-2/README.md) | Cookie + JWT together using the framework — `AddCookie` + `AddJwtBearer`, per-scheme authorization (`/secure`, `/secure-cookie`, `/secure-jwt`, `/secure-both`). Credentials: `codecamp` / `password`. |
| [learning-identity-2-manual](./class-22/learning-identity-2-manual/README.md) | The JWT flow done **manually** — `JwtSecurityTokenHandler.ValidateToken` by hand, revealing what the JwtBearer middleware does. Credentials: `codecamp` / `password`. |

## Suggested learning order

1. **Start with `learning-identity-2`** — see cookie and JWT schemes working side by side, and how `AuthenticationSchemes` selects between them.
2. **Then open `learning-identity-2-manual`** — build and validate a JWT yourself.
3. **Compare** — the manual project shows the exact steps the `JwtBearer` middleware automates.

## How to run

```bash
cd class-22/learning-identity-2
dotnet run            # http://localhost:5082

cd class-22/learning-identity-2-manual
dotnet run            # http://localhost:5084
```

For JWT endpoints, call `/login-with-jwt`, copy the `token` from the response, then paste it after `Bearer` in the secure request:

```bash
TOKEN=$(curl -s "http://localhost:5082/login-with-jwt?username=codecamp&password=password" | grep -oP '"token": "\K[^"]+')
curl -i -H "Authorization: Bearer $TOKEN" "http://localhost:5082/secure-jwt"
```