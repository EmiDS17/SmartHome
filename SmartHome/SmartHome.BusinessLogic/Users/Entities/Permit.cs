using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHome.BusinessLogic;

public sealed class Permit
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; }
    private string _name;

    public Permit(string name)
    {
        _name = name;
    }
}
