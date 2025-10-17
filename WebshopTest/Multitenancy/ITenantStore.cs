namespace WebshopTest.Multitenancy;

/// <summary>
/// Service for retrieving tenant information by tenant code.
/// </summary>
public interface ITenantStore
{
    Task<(Guid id, string code)?> FindByCodeAsync(string code, CancellationToken ct);
}

