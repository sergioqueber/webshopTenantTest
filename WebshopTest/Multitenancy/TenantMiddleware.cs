namespace WebshopTest.Multitenancy;

/// <summary>
/// Middleware that resolves the tenant from query string (?tenant=xxx) or header (X-Tenant: xxx)
/// and sets it in the current request scope via ICurrentTenant.
/// </summary>
public class TenantMiddleware
{
    private readonly RequestDelegate _next;

    public TenantMiddleware(RequestDelegate next) => _next = next;

    public async Task Invoke(HttpContext ctx, ICurrentTenant current, ITenantStore store)
    {
        var code = ctx.Request.Headers["X-Tenant"].FirstOrDefault()
                   ?? ctx.Request.Query["tenant"].FirstOrDefault();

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

