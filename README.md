# Class-23: ASP.NET Core Identity, EF Core & Authorization Policies

The **extended version of Class-22**: instead of hard-coded users, users live in a real PostgreSQL database managed by **ASP.NET Core Identity** + **EF Core**. Login returns a JWT whose claims are derived from the **email domain**, and routes are protected by **claim-based policies**. The multi-scheme auth is also built **manually** with endpoint metadata. See [class-23/README.md](./class-23/README.md) for the full guide.

## Concepts covered

| Concept | Meaning |
| --- | --- |
| **ASP.NET Core Identity** | The framework's user/role/claim store with password hashing. |
| **UserManager** | Service for creating users, finding them and checking passwords. |
| **IdentityDbContext** | EF Core context that adds the Identity tables (`AspNetUsers`, ...). |
| **Migrations** | EF Core scripts that create/update the database schema. |
| **Policy-based authorization** | `RequireClaim(...)` policies that decide access by claims. |
| **Claim types** | JWT claims are mapped to `ClaimTypes.*` by the JwtBearer handler — policies must use the mapped type. |
| **DataProtection** | Encrypts/decrypts data (used by the manual cookie). |
| **Endpoint metadata** | `WithMetadata(...)` attaches scheme requirements to an endpoint. |

## Projects

| Project | What it teaches |
| --- | --- |
| [learning-identity-3](./class-23/learning-identity-3/README.md) | Framework way: Identity + EF Core + PostgreSQL, `/register` + `/login` (JWT), email-domain claims, claim-based policies. |
| [learning-identity-3-manual](./class-23/learning-identity-3-manual/README.md) | Manual `ManualAuthMiddleware` that reads per-endpoint `AuthMetadata` and authenticates with Cookie (DataProtection) or Bearer (JWT) schemes. |

## Suggested learning order

1. **Start with `learning-identity-3`** — Identity + EF Core managing real users, policies locking down routes.
2. **Then open `learning-identity-3-manual`** — how endpoint metadata + a custom middleware authenticate per route.

## Prerequisites

- PostgreSQL running on `localhost:5434` with database `identity_db`
- Apply migrations once: `dotnet ef database update` (in `class-23/learning-identity-3`)

## How to run

```bash
cd class-23/learning-identity-3
dotnet run            # http://localhost:5086

cd class-23/learning-identity-3-manual
dotnet run            # http://localhost:5087
```

Each project has a `.http` file (REST Client in VS Code) with ready-made requests.