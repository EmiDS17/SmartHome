namespace SmartHome.BusinessLogic.Users.Entities;

public sealed record Role
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public List<RolePermit> RolePermits { get; init; }

    private readonly string? _name;

    public Role(string name)
    {
        Name = name;
        RolePermits = [];
    }

    public string? Name
    {
        get => _name;
        init => _name = value ?? throw new ArgumentNullException(nameof(value));
    }

    public bool HasPermission(Guid permitId)
    {
        return RolePermits.Any(rp => rp.PermitId == permitId);
    }

    public void AddPermission(Permit permit)
    {
        if (RolePermits.All(rp => rp.PermitId != permit.Id))
        {
            RolePermits.Add(new RolePermit { RoleId = Id, PermitId = permit.Id });
        }
    }

    public override string ToString()
    {
        return Name!;
    }
}
