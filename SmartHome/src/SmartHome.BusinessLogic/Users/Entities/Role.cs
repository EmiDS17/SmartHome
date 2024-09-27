using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHome.BusinessLogic.Users.Entities;

public sealed class Role
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; }
    private string _name;
    private List<Permit> _permits;

    public Role(string name, List<Permit> permits)
    {
        _name = name;
        _permits = permits;
    }
}
