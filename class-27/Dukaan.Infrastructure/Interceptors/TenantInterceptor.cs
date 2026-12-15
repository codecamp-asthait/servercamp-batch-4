using Dukaan.Domain.Tenants;
using Dukaan.Infrastructure.Data.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Dukaan.Infrastructure.Interceptors;

public class TenantInterceptor(ITenantProvider tenantProvider) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData, InterceptionResult<int> result)
    {
        UpdateEntities(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
    DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        UpdateEntities(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void UpdateEntities(DbContext? context)
    {
        if (context == null) return;

        var tenantId = tenantProvider.GetTenantId();

        foreach(var entry in context.ChangeTracker.Entries<ITenantEntity>())
        {
            if (entry.State != EntityState.Added) continue;

            if (entry.Entity.TenantId == Guid.Empty)
            {
                entry.Entity.TenantId = tenantId
                    ?? throw new Exception("Tenant context missing while creating a tenant-scoped entity.");
            }
        }
    }
}