using Microsoft.AspNetCore.Http;

namespace Dukaan.Infrastructure.Data.Services;

public interface ITenantProvider
{
    Guid? GetTenantId();
}

public class TenantProvider(IHttpContextAccessor httpConextAccessor) : ITenantProvider
{
    public Guid? GetTenantId()
    {
        var tenantIdClaim = httpConextAccessor.HttpContext?.User.FindFirst("tenant_id")?.Value;
        return Guid.TryParse(tenantIdClaim, out var tenantId) ? tenantId : null;
    }
}