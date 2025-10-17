using System.ComponentModel.DataAnnotations;

namespace WebshopTest.Models;

public class Product : IMustHaveTenant
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    
    [MaxLength(64)]
    public string Sku { get; set; } = default!;
    
    [MaxLength(256)]
    public string Name { get; set; } = default!;
    
    public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;
}

