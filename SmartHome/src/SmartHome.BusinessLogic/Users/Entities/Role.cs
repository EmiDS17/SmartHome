using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;

namespace SmartHome.BusinessLogic.Users.Entities;

public sealed class Role : IEquatable<Role>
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

    public bool Equals(Role? other)
    {
        return other is not null && string.Equals(other.Name, Name);
    }

    public override string ToString()
    {
        return Name!;
    }
}
