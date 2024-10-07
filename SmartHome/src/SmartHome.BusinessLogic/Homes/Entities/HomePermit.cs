namespace SmartHome.BusinessLogic.Homes.Entities;

public class HomePermit
{
    public Guid Id { get; init; }
    public string Name { get; init; } = null!;

    public HomePermit()
    {
    }

    public HomePermit(Guid id, string name)
    {
        Id = id;
        Name = name;
    }
}
