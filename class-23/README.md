# Class-23: ASP.NET Core Identity, EF Core & Authorization Policies

The **extended version of Class-22**. Instead of hard-coded users, users are stored in a real database with **ASP.NET Core Identity** + **EF Core** (PostgreSQL). Login returns a JWT whose claims are derived from the email domain, and protected routes use **claim-based authorization policies**. The multi-scheme auth is also built **manually** to reveal how the framework picks schemes.

## Concepts covered

| Concept                              | Meaning                                                                                                                |
| ------------------------------------ | ---------------------------------------------------------------------------------------------------------------------- |
| **ASP.NET Core Identity**      | The framework's user/role/claim store with password hashing out of the box.                                            |
| **UserManager**                | Service for creating users, finding them and checking passwords.                                                       |
| **IdentityDbContext**          | EF Core context that adds the Identity tables (`AspNetUsers`, `AspNetRoles`, ...).                                 |
| **Migrations**                 | EF Core scripts that create/update the database schema.                                                                |
| **Policy-based authorization** | Named or inline policies that`RequireClaim(...)` to decide access.                                                   |
| **Claim types**                | JWT claims like`email` are mapped to `ClaimTypes.*` by the JwtBearer handler — policies must use the mapped type. |
| **DataProtection**             | ASP.NET Core API for encrypting/decrypting data (used by the manual cookie).                                           |
| **Endpoint metadata**          | `WithMetadata(...)` attaches data to an endpoint that middleware can read.                                           |

## Projects

| Project                                                             | What it teaches                                                                                                                                                                                                                                                                                          |
| ------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| [learning-identity-3](./learning-identity-3/README.md)               | The framework way:**ASP.NET Core Identity + EF Core + PostgreSQL**, `/register` + `/login` (JWT), email-domain claims, and claim-based policies (`/ait-resources`, `/ait-admin-resources`, `/optimizely-resources`, `/fieldnation-resources`, `/ait-partial-ceo-resources`).         |
| [learning-identity-3-manual](./learning-identity-3-manual/README.md) | The**new** under-the-hood lesson: a hand-rolled `ManualAuthMiddleware` that reads per-endpoint `AuthMetadata` (via `WithMetadata`) and authenticates with Cookie (DataProtection) or Bearer (JWT) schemes — recreating `UseAuthentication` + per-scheme `RequireAuthorization` by hand. |

## Suggested learning order

1. **Start with `learning-identity-3`** — see Identity + EF Core managing real users and policies locking down routes.
2. **Then open `learning-identity-3-manual`** — learn how endpoint metadata + a custom middleware can authenticate per route, the concept Class-22's `AuthenticationSchemes` is built on.

## Prerequisites

- PostgreSQL running on `localhost:5434` with database `identity_db`
- Apply the existing migrations once:

```bash
cd class-23/learning-identity-3
dotnet ef database update
```

## How to run

```bash
cd class-23/learning-identity-3
dotnet run            # http://localhost:5086

cd class-23/learning-identity-3-manual
dotnet run            # http://localhost:5087
```

Each project has a `.http` file (REST Client in VS Code) with ready-made requests.
