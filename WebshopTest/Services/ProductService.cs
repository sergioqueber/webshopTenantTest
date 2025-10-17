using Microsoft.EntityFrameworkCore;
using WebshopTest.Data;
using WebshopTest.Models;
using WebshopTest.Multitenancy;

namespace WebshopTest.Services;

/// <summary>
/// Service for managing products within a tenant context.
/// All operations are automatically scoped to the current tenant via EF query filters.
/// </summary>
public class ProductService : IProductService
{
    private readonly AppDbContext _db;
    private readonly ICurrentTenant _tenant;

    public ProductService(AppDbContext db, ICurrentTenant tenant)
    {
        _db = db;
        _tenant = tenant;
    }

    public async Task<List<ProductDto>> GetActiveProductsAsync(int take = 50, CancellationToken ct = default)
    {
        ValidateTenantSet();

        var products = await _db.Products
            .Where(p => p.IsActive)
            .OrderBy(p => p.Sku)
            .Take(Math.Clamp(take, 1, 200))
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Sku = p.Sku,
                Name = p.Name,
                Price = p.Price,
                IsActive = p.IsActive
            })
            .ToListAsync(ct);

        return products;
    }

    public async Task<ProductDto?> GetProductByIdAsync(Guid id, CancellationToken ct = default)
    {
        ValidateTenantSet();

        var product = await _db.Products
            .Where(p => p.Id == id)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Sku = p.Sku,
                Name = p.Name,
                Price = p.Price,
                IsActive = p.IsActive
            })
            .FirstOrDefaultAsync(ct);

        return product;
    }

    public async Task<ProductDto> CreateProductAsync(CreateProductDto dto, CancellationToken ct = default)
    {
        ValidateTenantSet();

        var product = new Product
        {
            Id = Guid.NewGuid(),
            TenantId = _tenant.Id, // Will be set automatically by interceptor, but being explicit
            Sku = dto.Sku,
            Name = dto.Name,
            Price = dto.Price,
            IsActive = true
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync(ct);

        return new ProductDto
        {
            Id = product.Id,
            Sku = product.Sku,
            Name = product.Name,
            Price = product.Price,
            IsActive = product.IsActive
        };
    }

    public async Task<ProductDto?> UpdateProductAsync(Guid id, UpdateProductDto dto, CancellationToken ct = default)
    {
        ValidateTenantSet();

        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (product == null)
            return null;

        // Update only provided fields
        if (dto.Name != null)
            product.Name = dto.Name;
        
        if (dto.Price.HasValue)
            product.Price = dto.Price.Value;
        
        if (dto.IsActive.HasValue)
            product.IsActive = dto.IsActive.Value;

        await _db.SaveChangesAsync(ct);

        return new ProductDto
        {
            Id = product.Id,
            Sku = product.Sku,
            Name = product.Name,
            Price = product.Price,
            IsActive = product.IsActive
        };
    }

    public async Task<bool> DeleteProductAsync(Guid id, CancellationToken ct = default)
    {
        ValidateTenantSet();

        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (product == null)
            return false;

        _db.Products.Remove(product);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    private void ValidateTenantSet()
    {
        if (!_tenant.IsSet)
            throw new InvalidOperationException("Tenant context is not set. Cannot perform operation.");
    }
}

