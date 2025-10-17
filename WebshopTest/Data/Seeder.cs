using Microsoft.EntityFrameworkCore;
using WebshopTest.Models;

namespace WebshopTest.Data;

/// <summary>
/// Seeds the database with initial demo tenants and products.
/// </summary>
public static class Seeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Tenants.AnyAsync())
            return;

        // Create demo tenants
        var demo1 = new Tenant { Id = Guid.NewGuid(), Code = "demo1", Name = "Demo Shop 1" };
        var demo2 = new Tenant { Id = Guid.NewGuid(), Code = "demo2", Name = "Demo Shop 2" };
        db.AddRange(demo1, demo2);
        await db.SaveChangesAsync();

        // Seed products for each tenant
        await SeedCatalogForAsync(db, demo1.Id, "T1");
        await SeedCatalogForAsync(db, demo2.Id, "T2");
    }

    private static async Task SeedCatalogForAsync(AppDbContext db, Guid tenantId, string skuPrefix)
    {
        db.Products.AddRange(
            new Product { TenantId = tenantId, Sku = $"{skuPrefix}-001", Name = "T-Shirt", Price = 19.99m },
            new Product { TenantId = tenantId, Sku = $"{skuPrefix}-002", Name = "Hoodie", Price = 39.99m },
            new Product { TenantId = tenantId, Sku = $"{skuPrefix}-003", Name = "Mug", Price = 9.99m }
        );
        await db.SaveChangesAsync();
    }
}

