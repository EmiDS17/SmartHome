namespace SmartHome.BusinessLogic.Homes.Entities;

public class HomeDataDto
{
    public string Id { get; init; } = null!;
    public string Name { get; init; } = null!;
    public string AddressStreet { get; init; } = null!;

    public int AddressNumber { get; init; }

    public string Latitude { get; init; } = null!;

    public string Longitude { get; init; } = null!;

    public int NumberOfResidents { get; init; }

    public string UserGuid { get; init; } = null!;

    public HomeDataDto()
    {
    }

    public HomeDataDto(
        Home home)
    {
        Id = home.Id.ToString();
        Name = home.Name;
        AddressStreet = home.AddressStreet;
        AddressNumber = home.AddressNumber;
        Latitude = home.Latitude;
        Longitude = home.Longitude;
        NumberOfResidents = home.NumberOfResidents;
    }
}
