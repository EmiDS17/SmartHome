using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHome.BusinessLogic.Users.Entities;

public sealed class Role
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int? Id { get; init; } = null!;

    private string? _name;
    private readonly List<Permit> _permits;

    public Role(string name)
    {
        Name = name;
        _permits = [];
    }

    public List<Permit> Permits => _permits;

    public string? Name
    {
        get => _name;
        set => _name = value ?? throw new ArgumentNullException(nameof(value));
    }

    public bool HasPermission(Permit permit)
    {
        return _permits.Contains(permit);
    }

    public void AddPermission(Permit permit)
    {
        _permits.Add(permit);
    }

    public override string ToString()
    {
        return Name!;
    }
}
