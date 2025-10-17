using Microsoft.EntityFrameworkCore;
using WebshopTest.Data;

namespace WebshopTest.Services;

/// <summary>
/// Service for managing tenant operations.
/// Note: Tenant queries bypass the tenant filter since Tenant entity doesn't implement IMustHaveTenant.
/// </summary>
public class TenantService : ITenantService
{
    private readonly AppDbContext _db;

    public TenantService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<TenantDto>> GetAllTenantsAsync(CancellationToken ct = default)
    {
        var tenants = await _db.Tenants
            .OrderBy(t => t.Code)
            .Select(t => new TenantDto
            {
                Id = t.Id,
                Code = t.Code,
                Name = t.Name
            })
            .ToListAsync(ct);

        return tenants;
    }

    public async Task<TenantDto?> GetTenantByCodeAsync(string code, CancellationToken ct = default)
    {
        var tenant = await _db.Tenants
            .Where(t => t.Code == code)
            .Select(t => new TenantDto
            {
                Id = t.Id,
                Code = t.Code,
                Name = t.Name
            })
            .FirstOrDefaultAsync(ct);

        return tenant;
    }
}

