using System.Security.Authentication;
using SmartHome.BusinessLogic.Devices;
using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.BusinessLogic.Homes.Entities;
using SmartHome.BusinessLogic.Sessions;
using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.BusinessLogic.Users.Repositories;

namespace SmartHome.BusinessLogic.Homes;

public class HomeService :
    IHomeService
{
    private readonly IHomeRepository homeRepository;
    private readonly IUserRepository userRepository;
    private readonly IDeviceRepository deviceRepository;
    private readonly ISessionRepository sessionRepository;

    public HomeService(
        IHomeRepository homeRepository,
        IUserRepository userRepository,
        IDeviceRepository deviceRepository,
        ISessionRepository sessionRepository)
    {
        this.homeRepository = homeRepository;
        this.userRepository = userRepository;
        this.deviceRepository = deviceRepository;
        this.sessionRepository = sessionRepository;
    }

    public Home Create(CreateHomeArgs args, string token)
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

        var session = sessionRepository.GetSessionByToken(token);
        if (session == null)
        {
            throw new AuthenticationException("You are not logged in or your token have expired");
        }

        var newHomeGuid = Guid.NewGuid();

        var associatedHome = new AssociatedHome(
            Guid.Parse(args.UserGuid),
            newHomeGuid,
            [],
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

    public void AddMember(string homeGuid, string token, string userGuid, bool notifications = false,
        bool addDevices = false,
        bool listDevices = false)
    {
        var owner = sessionRepository.GetSessionByToken(token)?.User;

        if (owner == null)
        {
            throw new AuthenticationException("You are not logged in or your token have expired");
        }

        if (homeRepository.Exists(Guid.Parse(homeGuid)) == false)
        {
            throw new ArgumentException(nameof(homeGuid));
        }

        var parsedUserGuid = Guid.Parse(userGuid);
        if (!userRepository.Exists(x => x.Id == parsedUserGuid))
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

        if (!home.Members.Exists(x => x.UserId == owner.Id && x.IsOwner))
        {
            throw new UnauthorizedAccessException("You must be the owner to do this");
        }

        var permits = new List<HomePermit>();

        if (notifications)
        {
            permits.Add(new HomePermit(0, "ReceiveNotifications"));
        }

        if (addDevices)
        {
            permits.Add(new HomePermit(1, "AddDevices"));
        }

        if (listDevices)
        {
            permits.Add(new HomePermit(2, "ListDevices"));
        }

        var associatedHome = new AssociatedHome(
            Guid.Parse(userGuid),
            home.Id,
            permits,
            false);

        home.Members.Add(associatedHome);

        homeRepository.Update(home);
    }

    public void AddDevice(string homeGuid, string deviceGuid, string token)
    {
        var session = sessionRepository.GetSessionByToken(token);

        var device = deviceRepository.GetById(Guid.Parse(deviceGuid));

        var home = homeRepository.GetById(Guid.Parse(homeGuid));
        if (home == null!)
        {
            throw new ArgumentException("This house does not exist");
        }
        else if (session == null!)
        {
            throw new UnauthorizedAccessException("You are not logged in or your token have expired");
        }

        var user = session.User;

        if (!home.Members.Exists(x => x.UserId == user.Id))
        {
            throw new UnauthorizedAccessException("User is not a member of this home");
        }
        else if (!home.Members.Exists(x => x.UserId == user.Id && x.Permits.Exists(y => y.Id == 1)))
        {
            throw new UnauthorizedAccessException("You Does Not Have Permission To Add Devices");
        }
        else if (device == null!)
        {
            throw new ArgumentException("Device does not exist");
        }

        var associatedDevice = new AssociatedDevice(
            device.Id,
            home.Id);

        home.AssociatedDevices.Add(associatedDevice);

        homeRepository.Update(home);
    }

    public List<MemberInfoDto> GetMembers(string homeGuid, string token)
    {
        if (!homeRepository.Exists(Guid.Parse(homeGuid)))
        {
            throw new ArgumentException("Home does not exist");
        }

        var loggedUser = sessionRepository.GetSessionByToken(token)?.User;

        if (loggedUser == null)
        {
            throw new UnauthorizedAccessException("You are not logged in or your token have expired");
        }

        var home = homeRepository.GetById(Guid.Parse(homeGuid));

        if (!home.Members.Exists(x => x.UserId == loggedUser.Id && x.IsOwner))
        {
            throw new UnauthorizedAccessException("You dont have permission to do this");
        }

        var result = new List<MemberInfoDto>();

        foreach (var member in home.Members)
        {
            var user = userRepository.GetById(member.UserId);
            var permits = member.Permits;
            result.Add(new MemberInfoDto(user, permits));
        }

        return result;
    }

    public List<DeviceItemDto> GetDevices(string homeGuid, string token)
    {
        var loggedUser = sessionRepository.GetSessionByToken(token)?.User;

        if (loggedUser == null)
        {
            throw new UnauthorizedAccessException("You are not logged in or your token have expired");
        }

        if (!homeRepository.Exists(Guid.Parse(homeGuid)))
        {
            throw new ArgumentException("Home does not exist");
        }

        var home = homeRepository.GetById(Guid.Parse(homeGuid));

        if (!home.Members.Exists(x => x.UserId == loggedUser.Id))
        {
            throw new UnauthorizedAccessException("You are not a member of this home");
        }

        if (!home.Members.Exists(x => x.UserId == loggedUser.Id && (x.Permits.Exists(y => y.Id == 2) || x.IsOwner)))
        {
            throw new UnauthorizedAccessException("You dont have permission to do this");
        }

        var devices = new List<DeviceItemDto>();

        foreach (var device in home.AssociatedDevices)
        {
            var deviceEntity = deviceRepository.GetById(device.DeviceId);
            devices.Add(new DeviceItemDto(deviceEntity.Name!, deviceEntity.Model!, deviceEntity.Photos![0],
                device.IsConnected));
        }

        return devices;
    }

    public void SendNotifications(string homeGuid, string token, string userGuid)
    {
        if (!homeRepository.Exists(Guid.Parse(homeGuid)))
        {
            throw new ArgumentException("Home does not exist");
        }

        var owner = sessionRepository.GetSessionByToken(token)?.User;

        if (owner == null)
        {
            throw new AuthenticationException("You are not logged in or your token have expired");
        }

        var home = homeRepository.GetById(Guid.Parse(homeGuid));

        if (!home.Members.Exists(x => x.UserId == owner.Id && x.IsOwner))
        {
            throw new UnauthorizedAccessException("You must own this home to do this");
        }

        var user = home.Members.FirstOrDefault(x => x.UserId == Guid.Parse(userGuid));

        if (user == null)
        {
            throw new ArgumentException("The user you are trying to send a notification does not exist");
        }

        user.Permits.Add(new HomePermit(0, "ReceiveNotifications"));
    }
}
