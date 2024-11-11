namespace SmartHome.BusinessLogic.Homes.Entities;

public record Home
{
    public Guid Id { get; init; }

    public string Name { get; init; } = null!;
    public string AddressStreet { get; init; } = null!;

    public int AddressNumber { get; init; }

    public string Latitude { get; init; } = null!;

    public string Longitude { get; init; } = null!;

    public int NumberOfResidents { get; init; }

    public virtual List<AssociatedHome> Members { get; set; } = null!;

    public virtual List<AssociatedDevice> AssociatedDevices { get; set; } = null!;

    public virtual List<Room> Rooms { get; set; } = null!;

    public Home()
    {
    }

    public Home(
        Guid id,
        string name,
        string addressStreet,
        int addressNumber,
        string latitude,
        string longitude,
        int numberOfResidents,
        List<AssociatedHome> members)
    {
        Id = id;
        Name = name;
        AddressStreet = addressStreet;
        AddressNumber = addressNumber;
        Latitude = latitude;
        Longitude = longitude;
        NumberOfResidents = numberOfResidents;
        Members = members;
        AssociatedDevices = [];
        Rooms = [];
    }
}
