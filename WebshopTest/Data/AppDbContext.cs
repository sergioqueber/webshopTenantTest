using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using WebshopTest.Models;
using WebshopTest.Multitenancy;

namespace WebshopTest.Data;

public class AppDbContext : DbContext
{
    private readonly ICurrentTenant _tenant;

    public AppDbContext(DbContextOptions options, ICurrentTenant tenant) : base(options)
    {
        _tenant = tenant;
    }

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Product> Products => Set<Product>();

    public Guid CurrentTenantId => _tenant.IsSet ? _tenant.Id : Guid.Empty;

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        // Tenant configuration
        b.Entity<Tenant>().HasIndex(t => t.Code).IsUnique();
        b.Entity<Tenant>(e =>
        {
            e.Property(t => t.Code).HasMaxLength(64);
            e.Property(t => t.Name).HasMaxLength(256);
        });

        // Product configuration
        b.Entity<Product>(ProductConfig.Configure);

        // Global query filters for all IMustHaveTenant entities
        // This automatically filters queries to only return data for the current tenant
        foreach (var et in b.Model.GetEntityTypes())
        {
            if (typeof(IMustHaveTenant).IsAssignableFrom(et.ClrType))
            {
                var param = Expression.Parameter(et.ClrType, "e");
                var prop = Expression.Property(param, nameof(IMustHaveTenant.TenantId));
                var currentTenantId = Expression.Property(Expression.Constant(this), nameof(CurrentTenantId));
                var body = Expression.Equal(prop, currentTenantId);
                var lambda = Expression.Lambda(body, param);
                et.SetQueryFilter(lambda);
            }
        }
    }
}

