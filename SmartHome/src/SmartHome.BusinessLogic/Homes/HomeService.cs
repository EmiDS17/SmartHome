using SmartHome.BusinessLogic.Homes.Entities;

namespace SmartHome.BusinessLogic.Homes;

public class HomeService()
    : IHomeService
{
    public Home Create(CreateHomeArgs args)
    {
        if (string.IsNullOrEmpty(args.AddressStreet))
        {
            throw new ArgumentNullException(nameof(args.AddressStreet));
        }

        if (args.AddressNumber < 0)
        {
            throw new ArgumentNullException(nameof(args.AddressNumber));
        }

        if (string.IsNullOrEmpty(args.Latitude))
        {
            throw new ArgumentNullException(nameof(args.Latitude));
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
