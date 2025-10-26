namespace WebshopTest.Multitenancy;

/// <summary>
/// Middleware that resolves the tenant from:
/// 1. Subdomain (e.g., demo1.localhost:5000)
/// 2. X-Tenant header (fallback for API calls)
/// 3. Query string ?tenant=xxx (fallback for testing)
/// and sets it in the current request scope via ICurrentTenant.
/// </summary>
public class TenantMiddleware
{
    private readonly RequestDelegate _next;

    public TenantMiddleware(RequestDelegate next) => _next = next;

    public async Task Invoke(HttpContext ctx, ICurrentTenant current, ITenantStore store)
    {
        string? code = null;

        // 1. Try to get tenant from subdomain (e.g., demo1.localhost)
        var host = ctx.Request.Host.Host;
        if (!string.IsNullOrEmpty(host))
        {
            // Check if it's a subdomain pattern (e.g., demo1.localhost)
            var parts = host.Split('.');
            if (parts.Length >= 2 && parts[0] != "www" && parts[0] != "localhost")
            {
                code = parts[0];
            }
        }

        // 2. Fallback to X-Tenant header
        if (string.IsNullOrEmpty(code))
        {
            code = ctx.Request.Headers["X-Tenant"].FirstOrDefault();
        }

        // 3. Fallback to query string (for testing/development)
        if (string.IsNullOrEmpty(code))
        {
            code = ctx.Request.Query["tenant"].FirstOrDefault();
        }

        if (!string.IsNullOrWhiteSpace(code))
        {
            var hit = await store.FindByCodeAsync(code, ctx.RequestAborted);
            if (hit is { } t)
            {
                current.Set(t.id, t.code);
            }
        }

        await _next(ctx);
    }
}
