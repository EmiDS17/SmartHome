using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHome.BusinessLogic.Users.Entities;

public sealed class Role
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int? Id { get; init; } = null!;
    private string? _name;
    private List<Permit>? _permits;

    public Role(string name, List<Permit> permits)
    {
        Name = name;
        Permits = permits;
    }

    public string? Name
    {
        get => _name;
        set => _name = value ?? throw new ArgumentNullException(nameof(value));
    }

    public List<Permit>? Permits
    {
        get => _permits;
        private init => _permits = value ?? throw new ArgumentNullException(nameof(value));
    }
}
