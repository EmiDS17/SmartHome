namespace SmartHome.BusinessLogic.Users.Entities;

public sealed record Role
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public List<Permit> Permits { get; }

    private readonly string? _name;

    public Role(string name)
    {
        Name = name;
        Permits = [];
    }

    public string? Name
    {
        get => _name;
        init => _name = value ?? throw new ArgumentNullException(nameof(value));
    }

    public bool HasPermission(Guid permitId)
    {
        return Permits.Any(p => p.Id == permitId);
    }

    public void AddPermission(Permit permit)
    {
        Permits.Add(permit);
    }

    public override string ToString()
    {
        return Name!;
    }
}
