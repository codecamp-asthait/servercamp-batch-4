# Class-25: Dukaan in Clean Architecture

The **extended (restructured) version of Class-24**: identical behaviour — `POST /Tenants/register` creates a Tenant and its first Merchant — but the two-project layout (`dukaan.host` + `dukaan.service`) is converted into four Clean Architecture layers so each concern depends only inward.

```
Dukaan.Host ──────────────► Dukaan.Application ──► Dukaan.Domain
     │                              ▲
     └────────────► Dukaan.Infrastructure ────────┘
```

## Layers & dependency rule

| Project | References | Holds |
| --- | --- | --- |
| `Dukaan.Domain` | *(nothing)* | `Tenants/Tenant.cs`, `Tenants/ITenantEntity.cs` — pure POCO entities, no packages |
| `Dukaan.Application` | `Dukaan.Domain` | `Features/Tenants/` (`RegisterDto`/`RegisterResponseDto`, `ITenantService`, `TenantService`), `Interfaces/` (`IRepository<T>`, `IUserService`), `Dtos/MerchantDto` |
| `Dukaan.Infrastructure` | `Dukaan.Application` | `Data/ApplicationDbContext.cs`, `Data/Models/Merchant.cs` (Identity user), `Data/Services/UserService.cs`, `Repositories/Repository.cs` |
| `Dukaan.Host` | `Dukaan.Application`, `Dukaan.Infrastructure` | `Program.cs` (composition root), `Controllers/TenantsController.cs`, `Dtos/RegisterRequest.cs`, appsettings |

## Concepts covered

| Concept | Meaning | Where |
| --- | --- | --- |
| **Domain purity** | `Tenant`/`ITenantEntity` have zero framework references — the model can be tested without ASP.NET/EF. | `Dukaan.Domain/` |
| **Application services on abstractions** | `TenantService` depends on `IRepository<Tenant>` and `IUserService` (both declared in Application), never on EF Core or Identity types. | `Dukaan.Application/Features/Tenants/Services/TenantService.cs` |
| **Identity inversion** | Class-24's service called `UserManager<Merchant>` directly; here `UserService : UserManager<Merchant>, IUserService` hides Identity behind `CreateMerchantAsync(MerchantDto, password) → bool`. | `Dukaan.Infrastructure/Data/Services/UserService.cs` |
| **Merchant placement** | `Merchant : IdentityUser<Guid>, ITenantEntity` lives in Infrastructure (`Data/Models`) because Identity is an infrastructure concern — unlike `Tenant`, which stays in Domain. | `Dukaan.Infrastructure/Data/Models/Merchant.cs` |
| **Infrastructure implementations** | EF `ApplicationDbContext : IdentityDbContext<Merchant, IdentityRole<Guid>, Guid>` (`Tenants` DbSet, `Merchants` table) and generic `Repository<T>` over `Set<T>()`. | `Dukaan.Infrastructure/Data/`, `Repositories/` |
| **Composition root** | Host registers `ITenantService → TenantService`, open-generic `IRepository<> → Repository<>`, `IUserService → UserService`, the Npgsql DbContext, and Identity — the only place all layers meet. | `Dukaan.Host/Program.cs` |
| **Same flow, layered** | `TenantsController.Register` maps `RegisterRequest` → `RegisterDto` → `TenantService.RegisterMerchantAsync` → repository (tenant) + `IUserService` (merchant) → `RegisterResponseDto`. | `Dukaan.Host/Controllers/`, Application services |

**Known limitations (foundation stage, carried over from Class-24):** tenancy is modelled (`ITenantEntity`/`TenantId`) but not yet enforced by a query filter; tenant + merchant creation is not transactional (a failed merchant creation can leave an orphan tenant); no auth pipeline yet.

**Snapshot notes:** `Dukaan.Host/appsettings*.json` intentionally contain no `ConnectionStrings` — you must supply `DefaultConnection` yourself (below). No EF migration is committed in `Dukaan.Infrastructure` yet — generate the first one before running against a database. Three missing `using` directives in the original Sep 6 snapshot (`Data.Models` in DbContext/Host, `Application.Interfaces` in Repository) were added so the snapshot compiles as committed.

## Suggested learning order

1. **Start with the dependency arrows** — open the four `.csproj` files and confirm nothing references outward (Domain has no references at all).
2. **Trace one request** — `TenantsController` → `TenantService` → `IRepository`/`IUserService` → Infrastructure implementations → back as `RegisterResponseDto`.
3. **Compare with Class-24** — find the same logic in `dukaan.service`; the *only* real changes are where types live and that `UserManager` moved behind `IUserService`.

## How to run

```bash
cd class-25
dotnet build dukaan.slnx

# 1. PostgreSQL: add ConnectionStrings:DefaultConnection to Dukaan.Host/appsettings.json
# 2. Generate the first migration (none committed yet), e.g.:
dotnet ef migrations add InitialCreate --project Dukaan.Infrastructure --startup-project Dukaan.Host
dotnet ef database update --project Dukaan.Infrastructure --startup-project Dukaan.Host
# 3. Run:
dotnet run --project Dukaan.Host     # http://localhost:5295
```

Then send `POST /Tenants/register` from [`Dukaan.Host/Dukaan.Host.http`](./Dukaan.Host/Dukaan.Host.http) (REST Client in VS Code).
