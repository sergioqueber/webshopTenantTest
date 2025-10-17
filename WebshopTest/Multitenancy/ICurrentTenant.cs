namespace WebshopTest.Multitenancy;

/// <summary>
/// Scoped service that holds the current tenant context for the request.
/// </summary>
public interface ICurrentTenant
{
    Guid Id { get; }
    string Code { get; }
    bool IsSet { get; }
    void Set(Guid id, string code);
}

