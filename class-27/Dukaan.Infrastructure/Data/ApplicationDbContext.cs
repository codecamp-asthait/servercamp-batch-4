using Dukaan.Domain.Products;
using Dukaan.Domain.Tenants;
using Dukaan.Infrastructure.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Dukaan.Infrastructure.Data;

public class ApplicationDbContext(DbContextOptions options)
    : IdentityDbContext<Merchant, IdentityRole<Guid>, Guid>(options)
{

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Merchant>().ToTable("Merchants");

        builder.Entity<CategorizedProduct>().HasKey(cp => new { cp.CategoryId, cp.ProductId });
        builder.Entity<Category>()
            .HasOne(c => c.ParentCategory)
            .WithMany(c => c.SubCategories)
            .HasForeignKey(c => c.ParentCategoryId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<CategorizedProduct> CategorizedProducts { get; set; }
}