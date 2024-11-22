using SmartHome.BusinessLogic.Homes.Entities;

namespace SmartHome.BusinessLogic.Homes.DTOs;

public class HomeDataDto
{
    public string Id { get; init; } = null!;
    public string Name { get; init; } = null!;
    public string AddressStreet { get; init; } = null!;

    public int AddressNumber { get; init; }

    public string Latitude { get; init; } = null!;

    public string Longitude { get; init; } = null!;

    public int NumberOfResidents { get; init; }

    public List<string> Members { get; set; } = null!;

    public List<string> Rooms { get; set; } = null!;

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
        Members = home.Members.Select(x => x.UserId.ToString()).ToList();
        Rooms = home.Rooms.Select(x => x.Name).ToList();
    }
}
