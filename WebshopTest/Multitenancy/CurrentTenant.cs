namespace WebshopTest.Multitenancy;

public sealed class CurrentTenant : ICurrentTenant
{
    public Guid Id { get; private set; }
    public string Code { get; private set; } = "";
    public bool IsSet => Id != Guid.Empty;
    
    public void Set(Guid id, string code)
    {
        Id = id;
        Code = code;
    }
}

