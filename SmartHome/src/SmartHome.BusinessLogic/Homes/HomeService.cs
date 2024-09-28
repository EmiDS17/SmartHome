using SmartHome.BusinessLogic.Homes.Entities;

namespace SmartHome.BusinessLogic.Homes;

public class HomeService()
    : IHomeService
{
    public Home Create(CreateHomeArgs args)
    {
        if (args.AddressStreet == null)
        {
            throw new ArgumentNullException(nameof(args.AddressStreet));
        }

        if (args.AddressNumber < 0)
        {
            throw new ArgumentNullException(nameof(args.AddressNumber));
        }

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
