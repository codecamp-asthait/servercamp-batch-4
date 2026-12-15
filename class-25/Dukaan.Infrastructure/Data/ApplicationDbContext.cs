using Dukaan.Domain.Tenants;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Dukaan.Infrastructure.Data.Models;

namespace Dukaan.Infrastructure.Data;

public class ApplicationDbContext(DbContextOptions options)
    : IdentityDbContext<Merchant, IdentityRole<Guid>, Guid>(options)
{

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Merchant>().ToTable("Merchants");
    }

    public DbSet<Tenant> Tenants { get; set; }
}