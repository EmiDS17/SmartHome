using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHome.BusinessLogic.Users.Entities;

public sealed class Permit
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }
    private string _name;

    public Permit(string name)
    {
        _name = name;
    }
}
