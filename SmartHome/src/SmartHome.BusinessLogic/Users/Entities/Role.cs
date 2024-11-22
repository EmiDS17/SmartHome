namespace SmartHome.BusinessLogic.Users.Entities;

public record Role
{
    #region seeded roles

    public static readonly Guid Admin = Guid.Parse("9fff7cf5-ae76-4e2a-ade2-6c864937decf");
    public static readonly Guid CompanyOwner = Guid.Parse("05f7d0ea-6983-43e5-868f-2d210cc6830b");
    public static readonly Guid HomeOwner = Guid.Parse("c0fb97d8-e445-42df-8add-16fd240e8b53");
    public static readonly Guid AdminAndHomeOwner = Guid.Parse("9b3301e3-3d1e-4f92-9eda-df750d93d677");
    public static readonly Guid CompanyAndHomeOwner = Guid.Parse("f2ccdda8-929b-4ba6-abcc-53d061b5246c");

    #endregion

    public Guid Id { get; init; } = Guid.NewGuid();
    public virtual List<RolePermit> RolePermits { get; init; }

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
