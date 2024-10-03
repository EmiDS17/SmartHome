using SmartHome.BusinessLogic.Homes.Entities;
using SmartHome.BusinessLogic.Users;
using SmartHome.BusinessLogic.Users.Repositories;

namespace SmartHome.BusinessLogic.Homes;

public class HomeService(IHomeRepository homeRepository, IUserRepository userRepository)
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

        if (string.IsNullOrEmpty(args.Longitude))
        {
            throw new ArgumentNullException(nameof(args.Longitude));
        }

        if (args.NumberOfResidents <= 0)
        {
            throw new ArgumentException(nameof(args.NumberOfResidents));
        }

        var newHomeGuid = Guid.NewGuid();

        var associatedHome = new AssociatedHome(
            Guid.Parse(args.UserGuid),
            newHomeGuid,
            new List<HomePermit>(),
            true);

        var home = new Home(
            newHomeGuid,
            args.AddressStreet,
            args.AddressNumber,
            args.Latitude,
            args.Longitude,
            args.NumberOfResidents,
            [associatedHome]);

        homeRepository.Add(home);

        return home;
    }

    public Home GetById(string homeGuid)
    {
        if (homeRepository.Exists(Guid.Parse(homeGuid)) == false)
        {
            throw new ArgumentException(nameof(homeGuid));
        }

        return homeRepository.GetById(Guid.Parse(homeGuid));
    }

    public void DeleteById(string homeGuid)
    {
        if (homeRepository.Exists(Guid.Parse(homeGuid)) == false)
        {
            throw new ArgumentException(nameof(homeGuid));
        }

        homeRepository.Delete(Guid.Parse(homeGuid));
    }

    public void AddMember(string homeGuid, string userGuid)
    {
        if (homeRepository.Exists(Guid.Parse(homeGuid)) == false)
        {
            throw new ArgumentException(nameof(homeGuid));
        }

        if (userRepository.Exists(x => x.Id == Guid.Parse(userGuid)) == false)
        {
            throw new ArgumentException(nameof(userGuid));
        }

        var home = homeRepository.GetById(Guid.Parse(homeGuid));

        if (home.Members.Count >= home.NumberOfResidents)
        {
            throw new Exception("Home is full");
        }

        if (home.Members.Exists(x => x.UserId == Guid.Parse(userGuid)))
        {
            throw new Exception("User already associated with this home");
        }

        var associatedHome = new AssociatedHome(
            Guid.Parse(userGuid),
            home.Id,
            new List<HomePermit>(),
            false);

        home.Members.Add(associatedHome);

        homeRepository.Update(home);
    }
}
