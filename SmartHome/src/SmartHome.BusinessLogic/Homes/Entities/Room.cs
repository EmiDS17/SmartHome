namespace SmartHome.BusinessLogic.Homes.Entities;

public class Room
{
    public string Name { get; set; } = null!;

    public List<AssociatedDevice> Devices { get; set; } = null!;

    public Room()
    {
    }

    public Room(string name, AssociatedDevice device)
    {
        Name = name;
        Devices = [device];
    }
}
