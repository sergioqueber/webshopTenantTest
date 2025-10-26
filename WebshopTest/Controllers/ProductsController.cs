using Microsoft.AspNetCore.Mvc;
using WebshopTest.Services;
using WebshopTest.Multitenancy;

namespace WebshopTest.Controllers;

/// <summary>
/// API controller for managing products within a tenant context.
/// Requires tenant to be specified via ?tenant=xxx query parameter or X-Tenant header.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly ICurrentTenant _tenant;

    public ProductsController(IProductService productService, ICurrentTenant tenant)
    {
        _productService = productService;
        _tenant = tenant;
    }

    /// <summary>
    /// Get all active products for the current tenant.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetProducts([FromQuery] int take = 50)
    {
        if (!_tenant.IsSet)
        {
            return BadRequest(new { error = "Tenant not set. Access via subdomain (e.g., demo1.localhost:5000)." });
        }

        try
        {
            var products = await _productService.GetActiveProductsAsync(take);
            return Ok(products);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Get a specific product by ID.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetProduct(Guid id)
    {
        if (!_tenant.IsSet)
        {
            return BadRequest(new { error = "Tenant not set. Access via subdomain (e.g., demo1.localhost:5000)." });
        }

        try
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
                return NotFound(new { error = "Product not found" });

            return Ok(product);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Create a new product for the current tenant.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductDto dto)
    {
        if (!_tenant.IsSet)
        {
            return BadRequest(new { error = "Tenant not set. Access via subdomain (e.g., demo1.localhost:5000)." });
        }

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var product = await _productService.CreateProductAsync(dto);
            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Update an existing product.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct(Guid id, [FromBody] UpdateProductDto dto)
    {
        if (!_tenant.IsSet)
        {
            return BadRequest(new { error = "Tenant not set. Access via subdomain (e.g., demo1.localhost:5000)." });
        }

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var product = await _productService.UpdateProductAsync(id, dto);
            if (product == null)
                return NotFound(new { error = "Product not found" });

            return Ok(product);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Delete a product.
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(Guid id)
    {
        if (!_tenant.IsSet)
        {
            return BadRequest(new { error = "Tenant not set. Access via subdomain (e.g., demo1.localhost:5000)." });
        }

        try
        {
            var deleted = await _productService.DeleteProductAsync(id);
            if (!deleted)
                return NotFound(new { error = "Product not found" });

            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }
}
