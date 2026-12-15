# Class-24: Dukaan — Multi-Tenant Foundation with ASP.NET Core Identity & EF Core

The first **Dukaan** class: a two-project solution (`dukaan.slnx` at this folder's root) that models a multi-tenant shop system.

- **`dukaan.service`** (class library) — domain + data: `Tenant`/`Merchant` entities, Identity `ApplicationDbContext`, generic repository, `TenantService`, DTOs, EF migrations.
- **`dukaan.host`** (Web API) — composition root: registers the service's components in DI, configures EF Core (Npgsql) + Identity, and exposes `POST /Tenants/register`.

## Concepts covered

| Concept | Meaning | Where |
| --- | --- | --- |
| **Tenant** | A store: `Id (Guid)`, `StoreName`, `Slug`, `Category`, `Country`, `CreatedAt`. | `dukaan.service/Entities/Tenant.cs` |
| **Merchant** | An `IdentityUser<Guid>` belonging to one tenant (`TenantId`), with `RegisteredAt`; implements `ITenantEntity`. | `dukaan.service/Entities/Merchant.cs`, `ITenantEntity.cs` |
| **DbContext** | `IdentityDbContext<Merchant, IdentityRole<Guid>, Guid>`, `DbSet<Tenant> Tenants`, `Merchant` mapped to table `Merchants`. | `dukaan.service/Data/ApplicationDbContext.cs` |
| **Repository pattern** | `IRepository<T>` (`AddAsync`/`SaveChangesAsync`) implemented by `Repository<T>` over `_context.Set<T>()`. | `dukaan.service/Repositories/` |
| **Registration service** | `TenantService.RegisterMerchantAsync(RegisterDto)`: create + save the `Tenant`, then `UserManager<Merchant>.CreateAsync(merchant, password)` with `TenantId` set; returns `RegisterResponseDto(tenantId, storeName)`. | `dukaan.service/Services/TenantService.cs` |
| **Host ↔ service mapping** | `TenantsController.Register(RegisterRequest)` maps the host DTO field-by-field into the service `RegisterDto`, calls `RegisterMerchantAsync`, and returns `Ok(result)` / `BadRequest({ message })` on exception. | `dukaan.host/Controllers/TenantsController.cs`, `Dtos/RegisterRequest.cs` |
| **Host wiring** | `AddScoped<ITenantService, TenantService>()`, open-generic `IRepository<> → Repository<>`, `AddDbContext` (Npgsql, `DefaultConnection`), `AddIdentity<Merchant, IdentityRole<Guid>>().AddEntityFrameworkStores<…>()`, controllers. | `dukaan.host/Program.cs` |
| **Migration** | `addedMerchantTenant` — initial schema for Tenants + Identity (Merchants) tables. | `dukaan.service/Migrations/` |

**Known limitations (foundation stage):** tenancy is modelled but not yet enforced (no tenant query filter / `SaveChanges` interceptor despite `ITenantEntity`); tenant creation and merchant creation are not transactional (a failed merchant creation can leave an orphan tenant); there is no auth pipeline yet — registration is the first endpoint.

## Projects

| Project | Role |
| --- | --- |
| `dukaan.host` | ASP.NET Core Web API (`http://localhost:5034`): DI composition root, `TenantsController`, `RegisterRequest` DTO, `appsettings*.json` (`ConnectionStrings:DefaultConnection`). |
| `dukaan.service` | Class library referenced by the host: entities, `ApplicationDbContext`, repository, `TenantService`, `RegisterDto`/`RegisterResponseDto`, migrations. |

## Suggested learning order

1. **Start with the entities + DbContext** in `dukaan.service` — see how `Tenant` and `Merchant (IdentityUser<Guid>)` share `Guid` keys.
2. **Follow the registration flow** — `TenantsController.Register` → `RegisterDto` → `TenantService.RegisterMerchantAsync` → `IRepository<Tenant>` + `UserManager<Merchant>`.
3. **Check the host wiring** in `dukaan.host/Program.cs` — every service dependency is registered there; note the host owns *no* business logic.

## How to run

```bash
# 1. PostgreSQL must be reachable; ConnectionStrings:DefaultConnection is configured
#    in dukaan.host/appsettings.json (Host/Port/Database/Username/Password).
# 2. Apply the migration if your database is empty, e.g.:
#    dotnet ef database update --project dukaan.service --startup-project dukaan.host
# 3. Build & run:
cd class-24
dotnet build dukaan.slnx
dotnet run --project dukaan.host     # http://localhost:5034
```

Then send `POST /Tenants/register` from [`dukaan.host/dukaan.host.http`](./dukaan.host/dukaan.host.http) (REST Client in VS Code) — it creates a tenant and its first merchant and returns `{ tenantId, storeName }`.
