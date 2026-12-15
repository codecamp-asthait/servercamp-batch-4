# Class-25: Dukaan in Clean Architecture

The **Clean Architecture conversion of Class-24**: the exact same Dukaan registration flow (create a Tenant + its first Merchant) is restructured into the four classic layers, with dependencies pointing inward — Domain knows nothing, Application depends only on Domain + abstractions, Infrastructure implements those abstractions (EF Core, Identity), and Host is only the composition root.

See [class-25/README.md](./class-25/README.md) for the full guide.

## Concepts covered

| Concept | Meaning |
| --- | --- |
| **Dependency rule** | Source dependencies point inward only: `Host → Application + Infrastructure`, `Infrastructure → Application`, `Application → Domain`, Domain → nothing. |
| **Domain** | Pure core entities (`Tenant`, `ITenantEntity`) with no framework references. |
| **Application** | Use cases (`TenantService`) written against *interfaces* (`IRepository<T>`, `IUserService`) it declares itself. |
| **Infrastructure** | EF Core (`ApplicationDbContext`, `Repository<T>`) and Identity (`Merchant`, `UserService : UserManager<Merchant>`) implementing the Application interfaces. |
| **Inversion of Identity** | Application no longer touches `UserManager` directly — `IUserService.CreateMerchantAsync` hides it. |
| **Composition root** | `Dukaan.Host/Program.cs` wires everything (`AddScoped<ITenantService, TenantService>()`, open-generic repository, custom `IUserService`); no business logic lives there. |

## Projects

| Project | Layer | What it holds |
| --- | --- | --- |
| `Dukaan.Domain` | Domain | `Tenant`, `ITenantEntity` |
| `Dukaan.Application` | Application | `TenantService`, `ITenantService`, `IRepository`/`IUserService` interfaces, DTOs |
| `Dukaan.Infrastructure` | Infrastructure | `ApplicationDbContext`, `Merchant`, `Repository<T>`, `UserService` |
| `Dukaan.Host` | Host | `Program.cs` wiring, `TenantsController` (`POST /Tenants/register`), `RegisterRequest` |

## How to run

```bash
cd class-25
dotnet build dukaan.slnx
# Supply your own ConnectionStrings:DefaultConnection (PostgreSQL) in Dukaan.Host/appsettings.json,
# generate the first migration (none is committed in this layer yet), then:
dotnet run --project Dukaan.Host    # http://localhost:5295
```
