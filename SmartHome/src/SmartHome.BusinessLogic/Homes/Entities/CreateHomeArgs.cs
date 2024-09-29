using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Homes.Entities;

public class CreateHomeArgs
{
    public string AddressStreet { get; init; } = null!;

    public int AddressNumber { get; init; }

    public string Latitude { get; init; } = null!;

    public string Longitude { get; init; } = null!;

    public int NumberOfResidents { get; init; }

    public List<AssociatedHome> Members { get; set; } = null!;

    public CreateHomeArgs(
        string addressStreet,
        int addressNumber,
        string latitude,
        string longitude,
        int numberOfResidents,
        List<AssociatedHome> members)
    {
        AddressStreet = addressStreet;
        AddressNumber = addressNumber;
        Latitude = latitude;
        Longitude = longitude;
        NumberOfResidents = numberOfResidents;
        Members = members;
    }
}
