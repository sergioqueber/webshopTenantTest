namespace WebshopTest.Services;

/// <summary>
/// Service interface for tenant operations.
/// </summary>
public interface ITenantService
{
    Task<List<TenantDto>> GetAllTenantsAsync(CancellationToken ct = default);
    Task<TenantDto?> GetTenantByCodeAsync(string code, CancellationToken ct = default);
}

/// <summary>
/// DTO for returning tenant data to clients.
/// </summary>
public class TenantDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
}

