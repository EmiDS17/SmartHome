using SmartHome.BusinessLogic.Devices.Entities;

namespace SmartHome.BusinessLogic.Homes.Entities;

public sealed record class Home
{
    public Guid Id { get; init; }

    public string AddressStreet { get; init; } = null!;

    public int AddressNumber { get; init; }

    public string Latitude { get; init; } = null!;

    public string Longitude { get; init; } = null!;

    public int NumberOfResidents { get; init; }

    public List<AssociatedHome> Members { get; set; } = null!;

    public List<AssociatedDevice> AssociatedDevices { get; set; } = null!;

    public Home()
    {
    }

    public Home(
        Guid id,
        string addressStreet,
        int addressNumber,
        string latitude,
        string longitude,
        int numberOfResidents,
        List<AssociatedHome> members)
    {
        Id = id;
        AddressStreet = addressStreet;
        AddressNumber = addressNumber;
        Latitude = latitude;
        Longitude = longitude;
        NumberOfResidents = numberOfResidents;
        Members = members;
        AssociatedDevices = [];
    }
}
