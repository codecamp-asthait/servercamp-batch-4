# Class-27: Dukaan — JWT Auth, Products & Tenant Enforcement

The **extended version of Class-25** (same four Clean Architecture projects, same registration flow), adding three features in one session:

1. **JWT authentication** — login issues a token carrying the caller's tenant; product creation is `[Authorize]`d.
2. **Products feature** — `Product`/`Category`/`CategorizedProduct` domain, EF modeling (composite key, self-referencing category tree), migration.
3. **Tenant enforcement v1** — `TenantProvider` + `TenantInterceptor` stamp `TenantId` on new tenant-scoped entities from the JWT claim at `SaveChanges` time.

## Concepts covered

| Concept | Meaning | Where |
| --- | --- | --- |
| **Login** | `AuthService.LoginAsync` delegates to `IUserService.LoginMerchantAsync`: `FindByEmailAsync` + `CheckPasswordAsync`, `UnauthorizedAccessException` on failure. | `Dukaan.Application/Features/Auth/`, `Infrastructure/Data/Services/UserService.cs:29` |
| **Token generation** | Claims `NameIdentifier`, `Email`, `tenant_id`; `SecurityTokenDescriptor` signed `HmacSha256` with `Jwt:Key`, expiring after `Jwt:ExpireInMinutes`. | `UserService.cs:58` |
| **JwtBearer setup** | Default scheme JwtBearer; issuer/audience validation off, lifetime + signing key on. Pipeline calls `UseAuthentication()`/`UseAuthorization()`. | `Dukaan.Host/Program.cs` |
| **Products domain** | `Product : ITenantEntity` (Name/Price/StockQuantity/IsActive), hierarchical `Category` (parent/sub-categories, cascade), `CategorizedProduct` join with composite key `(CategoryId, ProductId)`. | `Dukaan.Domain/Products/`, `Infrastructure/Data/ApplicationDbContext.cs:19` |
| **Create product** | `[Authorize] POST /api/Product` → `ProductService.CreateAsync` via `IRepository<Product>`; response DTO currently returns an empty category list. | `Dukaan.Host/Controllers/ProductController.cs`, `Application/Features/Products/` |
| **Tenant provider** | `ITenantProvider`/`TenantProvider` parses the `tenant_id` claim from `HttpContext.User` (via `IHttpContextAccessor`). | `Infrastructure/Data/Services/TenantProvider.cs` |
| **Tenant interceptor** | `SaveChangesInterceptor` (sync + async): for each Added `ITenantEntity` with empty `TenantId`, stamps the claim tenant — or throws `"Tenant context missing…"`. Wired via `AddDbContext((sp, options) => … .AddInterceptors(...))`. | `Infrastructure/Interceptors/TenantInterceptor.cs`, `Program.cs` |
| **Migrations** | `addedMerchantTenant` (initial Identity/Tenant schema, regenerated for these namespaces) + `addedProductTable`, with model snapshot. | `Dukaan.Infrastructure/Migrations/` |

**Known limitations:** write-side tenant stamping only — there is **no query filter yet**, so reads can still cross tenants; product *creation* is the only product operation (no list/get/update, categories always `[]` in the response); tenant + merchant creation is still not transactional (Class-24/25 caveat carried over); no auth pipeline concerns beyond JwtBearer — registration and login are anonymous by design.

**Snapshot notes:** `Dukaan.Host/appsettings*.json` are committed as taught in this class (including `ConnectionStrings:DefaultConnection` and the `Jwt` section) — supply your own values locally. Three small wiring completions were applied for this branch so the taught flow actually runs: explicit `AddHttpContextAccessor()`, `UseAuthentication()`/`UseAuthorization()` in the pipeline, and `[HttpPost]` on `ProductController.Create`; `Dukaan.Host.http` was refreshed to the real endpoints (register → login → authorized product).

## Suggested learning order

1. **Start with the token round-trip** — `AuthController` → `AuthService` → `UserService.LoginMerchantAsync`/`GenerateToken` → JwtBearer validation in `Program.cs`.
2. **Then tenant enforcement** — follow `tenant_id` from the JWT claim → `TenantProvider` → `TenantInterceptor` → a `Product` saved by `ProductService`.
3. **Compare with Class-25** — same layers and registration flow; the deltas are the Auth/Products features, the interceptor, and the two migrations.

## How to run

```bash
cd class-27
dotnet build dukaan.slnx

# PostgreSQL must be reachable via ConnectionStrings:DefaultConnection
# (Dukaan.Host/appsettings.json), with Jwt:Key / Jwt:ExpireInMinutes alongside it.
dotnet ef database update --project Dukaan.Infrastructure --startup-project Dukaan.Host
dotnet run --project Dukaan.Host     # http://localhost:5295
```

Then follow [`Dukaan.Host/Dukaan.Host.http`](./Dukaan.Host/Dukaan.Host.http) (REST Client in VS Code): register a merchant → login and copy the JWT → `POST /api/Product` with `Authorization: Bearer <token>` (the saved product gets its `TenantId` stamped by the interceptor).
