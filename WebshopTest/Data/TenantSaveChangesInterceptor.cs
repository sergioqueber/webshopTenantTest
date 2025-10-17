using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using WebshopTest.Models;
using WebshopTest.Multitenancy;

namespace WebshopTest.Data;

/// <summary>
/// EF Core interceptor that automatically sets the TenantId on entities
/// that implement IMustHaveTenant when they are added or modified.
/// </summary>
public class TenantSaveChangesInterceptor : SaveChangesInterceptor
{
    private readonly ICurrentTenant _tenant;

    public TenantSaveChangesInterceptor(ICurrentTenant tenant)
    {
        _tenant = tenant;
    }

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        if (!_tenant.IsSet)
            return base.SavingChanges(eventData, result);

        var ctx = (AppDbContext)eventData.Context!;
        foreach (var entry in ctx.ChangeTracker.Entries<IMustHaveTenant>())
        {
            if (entry.State is EntityState.Added or EntityState.Modified)
            {
                entry.Entity.TenantId = _tenant.Id;
            }
        }

        return base.SavingChanges(eventData, result);
    }
}

