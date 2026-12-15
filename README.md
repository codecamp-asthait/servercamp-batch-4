# Class-24: Dukaan — Multi-Tenant Foundation with ASP.NET Core Identity & EF Core

First project class after the identity series (21–23): start building **Dukaan**, a multi-tenant shop backend where each **Tenant** is a store and each **Merchant** is an Identity user belonging to exactly one tenant. This class lays the foundation — entities, DbContext, repository/service split, and the merchant-registration flow — in a two-project solution.

See [class-24/README.md](./class-24/README.md) for the full guide.

## Concepts covered

| Concept | Meaning |
| --- | --- |
| **Multi-tenancy model** | One database, many stores: `Tenant` (store: name/slug/category/country) owns many `Merchant` users via `TenantId`. |
| **Tenant entity marker** | `ITenantEntity` marks entities that belong to a tenant (`Merchant` implements it). |
| **Identity with Guid keys** | `Merchant : IdentityUser<Guid>` + `IdentityDbContext<Merchant, IdentityRole<Guid>, Guid>` so users and tenants share `Guid` keys. |
| **Repository pattern** | Generic `IRepository<T>` / `Repository<T>` over `DbSet<T>` (`AddAsync`, `SaveChangesAsync`), injected into services. |
| **Service layer** | `TenantService.RegisterMerchantAsync` creates the Tenant, then the Merchant via `UserManager<Merchant>` — the host only maps HTTP ↔ DTOs. |
| **EF Core migration** | `addedMerchantTenant` migration + model snapshot for the Tenant/Merchant schema (PostgreSQL via Npgsql). |

## Projects

| Project | What it teaches |
| --- | --- |
| `dukaan.host` | Web API shell: `Program.cs` wiring (DI, DbContext, Identity, controllers), `TenantsController` (`POST /Tenants/register`), host-side `RegisterRequest` DTO. |
| `dukaan.service` | Class library with the domain: `Tenant`/`Merchant` entities, `ApplicationDbContext`, generic repository, `TenantService`, DTOs, and EF migrations. |

## How to run

```bash
# Needs PostgreSQL — set ConnectionStrings:DefaultConnection in dukaan.host/appsettings.json
cd class-24
dotnet build dukaan.slnx
dotnet run --project dukaan.host     # http://localhost:5034
# Then send the request in dukaan.host/dukaan.host.http (POST /Tenants/register)
```
