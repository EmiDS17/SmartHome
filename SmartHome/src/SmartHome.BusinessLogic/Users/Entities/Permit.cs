using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHome.BusinessLogic.Users.Entities;

public sealed class Permit(string name)
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }
    private string _name = name;

    public string Name
    {
        get => _name;
        set => _name = value ?? throw new ArgumentNullException(nameof(value));
    }
}
