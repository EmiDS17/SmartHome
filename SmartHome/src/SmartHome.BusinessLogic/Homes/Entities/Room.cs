namespace SmartHome.BusinessLogic.Homes.Entities;

public class Room
{
    public string Name { get; init; } = null!;

    public Guid HomeId { get; init; }

    public virtual List<AssociatedDevice> Devices { get; set; } = null!;

    public Room()
    {
    }

    public Room(string name, string homeId, AssociatedDevice device)
    {
        Name = name;
        HomeId = Guid.Parse(homeId);
        Devices = [device];
    }
}
