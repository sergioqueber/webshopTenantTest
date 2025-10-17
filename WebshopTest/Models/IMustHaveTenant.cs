/// </summary>
namespace WebshopTest.Models;

public interface IMustHaveTenant
{
    Guid TenantId { get; set; }
}
/// <summary>
/// Marker interface for entities that belong to a specific tenant.
/// Enables automatic tenant filtering via EF Core query filters.

