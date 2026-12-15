using Dukaan.Domain.Tenants;
using Microsoft.AspNetCore.Identity;

namespace Dukaan.Infrastructure.Data.Models;

public class Merchant : IdentityUser<Guid>, ITenantEntity
{
    public Guid TenantId { get; set; }
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
}
