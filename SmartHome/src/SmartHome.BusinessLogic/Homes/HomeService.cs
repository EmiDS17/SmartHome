using SmartHome.BusinessLogic.Homes.Entities;

namespace SmartHome.BusinessLogic.Homes;

public class HomeService()
    : IHomeService
{
    public Home Create(CreateHomeArgs args)
    {
        var home = new Home(
            args.AddressStreet,
            args.AddressNumber,
            args.Latitude,
            args.Longitude,
            args.NumberOfResidents,
            args.Members);

        return home;
    }
}
