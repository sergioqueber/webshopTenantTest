using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebshopTest.Models;

namespace WebshopTest.Data;

/// <summary>
/// Entity Framework configuration for the Product entity.
/// </summary>
public static class ProductConfig
{
    public static void Configure(EntityTypeBuilder<Product> e)
    {
        e.HasIndex(p => new { p.TenantId, p.Sku }).IsUnique();
        e.Property(p => p.Sku).HasMaxLength(64);
        e.Property(p => p.Name).HasMaxLength(256);
        e.Property(p => p.Price).HasColumnType("decimal(18,2)");
    }
}

