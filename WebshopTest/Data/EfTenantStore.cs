using Microsoft.EntityFrameworkCore;
using WebshopTest.Multitenancy;

namespace WebshopTest.Data;

/// <summary>
/// Implementation of ITenantStore that retrieves tenant information from the database.
/// </summary>
public class EfTenantStore : ITenantStore
{
    private readonly AppDbContext _db;

    public EfTenantStore(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(Guid id, string code)?> FindByCodeAsync(string code, CancellationToken ct)
    {
        var t = await _db.Tenants
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Code == code, ct);
        
        return t is null ? null : (t.Id, t.Code);
    }
}

