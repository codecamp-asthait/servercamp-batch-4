# Class-22: ASP.NET Core Authentication — Cookies + JWT

This is the **extended version of Class-21**. You already learned cookie authentication; now you add **JWT (JSON Web Token)** authentication alongside it and see how **multiple authentication schemes** live in the same app.

Like Class-21, the flow is built **twice**:

1. The **framework way** — `AddCookie` + `AddJwtBearer` together, with scheme-specific authorization.
2. The **manual way** — creating and validating a JWT by hand to see what the JwtBearer middleware does under the hood.

## Concepts covered

| Concept | Meaning |
| --- | --- |
| **JWT** | A self-contained, signed token (header.payload.signature) that proves identity without server-side sessions. |
| **Bearer token** | Sent by the client as `Authorization: Bearer <token>` on every request. |
| **Multiple schemes** | An app can support cookie AND JWT at once; each protected route chooses which scheme(s) it accepts. |
| **AuthenticationSchemes** | The `AuthorizeAttribute` property that picks the scheme(s) for an endpoint. |
| **TokenValidationParameters** | The rules (lifetime, signing key, issuer/audience) used to validate a token. |
| **SecurityTokenDescriptor** | Describes what goes inside a token: claims, expiry, signing credentials. |
| **JwtSecurityTokenHandler** | Creates and validates JWT strings. |
| **401 vs 403** | 401 = not authenticated, 403 = authenticated but not allowed. |

## Projects

| Project | What it teaches |
| --- | --- |
| [learning-identity-2](./learning-identity-2/README.md) | Cookie + JWT together using the framework: `AddCookie` + `AddJwtBearer`, both schemes configured, and endpoints protected per-scheme (`/secure`, `/secure-cookie`, `/secure-jwt`, `/secure-both`). Credentials: `codecamp` / `password`. |
| [learning-identity-2-manual](./learning-identity-2-manual/README.md) | The same JWT flow done **manually** — `/login-with-jwt` creates a signed token and `/secure` calls `JwtSecurityTokenHandler.ValidateToken` by hand, revealing what the JwtBearer middleware does. Credentials: `codecamp` / `password`. |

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

Each project has a `.http` file (REST Client in VS Code) with ready-made requests. For JWT endpoints, call `/login-with-jwt`, copy the `token` from the response, then paste it after `Bearer` in the secure request.