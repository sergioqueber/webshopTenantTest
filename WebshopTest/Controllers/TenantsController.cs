using Microsoft.AspNetCore.Mvc;
using WebshopTest.Services;

namespace WebshopTest.Controllers;

/// <summary>
/// API controller for tenant information.
/// This endpoint is not tenant-scoped and returns information about all available tenants.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TenantsController : ControllerBase
{
    private readonly ITenantService _tenantService;

    public TenantsController(ITenantService tenantService)
    {
        _tenantService = tenantService;
    }

    /// <summary>
    /// Get all available tenants.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetTenants()
    {
        try
        {
            var tenants = await _tenantService.GetAllTenantsAsync();
            return Ok(tenants);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Get a specific tenant by code.
    /// </summary>
    [HttpGet("{code}")]
    public async Task<IActionResult> GetTenant(string code)
    {
        try
        {
            var tenant = await _tenantService.GetTenantByCodeAsync(code);
            if (tenant == null)
                return NotFound(new { error = "Tenant not found" });

            return Ok(tenant);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }
}

