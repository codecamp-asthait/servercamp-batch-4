# Class-27: Dukaan — JWT Auth, Products & Tenant Enforcement

The next evolution of the Clean Architecture Dukaan (Class-25): this class adds **JWT authentication** (register → login → authorized requests), a tenant-scoped **Products** feature (Product/Category domain), and the first **runtime tenant isolation** — a `SaveChangesInterceptor` that stamps `TenantId` from the caller's JWT claim.

See [class-27/README.md](./class-27/README.md) for the full guide.

## Concepts covered

| Concept | Meaning |
| --- | --- |
| **JWT login** | `UserManager` password check → signed token (`HmacSha256`, `Jwt:Key`/`Jwt:ExpireInMinutes` config) carrying `NameIdentifier`, `Email`, and **`tenant_id`** claims. |
| **JwtBearer validation** | `AddAuthentication(JwtBearer)` + `TokenValidationParameters` (lifetime + signing key validated, issuer/audience off) and `[Authorize]` endpoints. |
| **Products domain** | `Product : ITenantEntity`, self-referencing hierarchical `Category`, and the `CategorizedProduct` join entity with a composite key. |
| **Tenant stamping at save** | `TenantInterceptor : SaveChangesInterceptor` sets `TenantId` on every Added `ITenantEntity` from the current user's claim — throws if the tenant context is missing. |
| **Tenant provider** | `TenantProvider` reads `tenant_id` from `HttpContext.User` via `IHttpContextAccessor` (registered explicitly). |
| **Migrations** | `addedMerchantTenant` + `addedProductTable` with the EF model snapshot (PostgreSQL). |

## How to run

```bash
cd class-27
dotnet build dukaan.slnx
# Needs PostgreSQL via ConnectionStrings:DefaultConnection (Dukaan.Host/appsettings.json)
# and the migrations applied, e.g.:
dotnet ef database update --project Dukaan.Infrastructure --startup-project Dukaan.Host
dotnet run --project Dukaan.Host     # http://localhost:5295
# Then follow Dukaan.Host/Dukaan.Host.http: register → login (copy JWT) → create product
```
