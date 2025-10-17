using WebshopTest.Models;

namespace WebshopTest.Services;

/// <summary>
/// Service interface for product operations within a tenant context.
/// </summary>
public interface IProductService
{
    Task<List<ProductDto>> GetActiveProductsAsync(int take = 50, CancellationToken ct = default);
    Task<ProductDto?> GetProductByIdAsync(Guid id, CancellationToken ct = default);
    Task<ProductDto> CreateProductAsync(CreateProductDto dto, CancellationToken ct = default);
    Task<ProductDto?> UpdateProductAsync(Guid id, UpdateProductDto dto, CancellationToken ct = default);
    Task<bool> DeleteProductAsync(Guid id, CancellationToken ct = default);
}

/// <summary>
/// DTO for returning product data to clients.
/// </summary>
public class ProductDto
{
    public Guid Id { get; set; }
    public string Sku { get; set; } = default!;
    public string Name { get; set; } = default!;
    public decimal Price { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// DTO for creating a new product.
/// </summary>
public class CreateProductDto
{
    public string Sku { get; set; } = default!;
    public string Name { get; set; } = default!;
    public decimal Price { get; set; }
}

/// <summary>
/// DTO for updating an existing product.
/// </summary>
public class UpdateProductDto
{
    public string? Name { get; set; }
    public decimal? Price { get; set; }
    public bool? IsActive { get; set; }
}

