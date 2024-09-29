namespace SmartHome.BusinessLogic.Homes.Entities;

public class HomePermit
{
    public int Id { get; init; }
    public string Name { get; init; } = null!;

    public HomePermit(int id, string name)
    {
        Id = id;
        Name = name;
    }
}
