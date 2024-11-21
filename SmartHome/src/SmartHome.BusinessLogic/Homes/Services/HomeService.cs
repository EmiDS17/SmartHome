using System.Security.Authentication;
using Microsoft.IdentityModel.Tokens;
using SmartHome.BusinessLogic.Devices;
using SmartHome.BusinessLogic.Homes.DTOs;
using SmartHome.BusinessLogic.Homes.Entities;
using SmartHome.BusinessLogic.Homes.Repositories;
using SmartHome.BusinessLogic.Sessions.Repositories;
using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.BusinessLogic.Users.Repositories;
using SmartHome.BusinessLogic.Utility.Exceptions;

namespace SmartHome.BusinessLogic.Homes.Services;

public class HomeService :
    IHomeService
{
    private readonly IHomeRepository _homeRepository;
    private readonly IUserRepository _userRepository;
    private readonly IDeviceRepository _deviceRepository;
    private readonly ISessionRepository _sessionRepository;

    public HomeService(
        IHomeRepository homeRepository,
        IUserRepository userRepository,
        IDeviceRepository deviceRepository,
        ISessionRepository sessionRepository)
    {
        _homeRepository = homeRepository;
        _userRepository = userRepository;
        _deviceRepository = deviceRepository;
        _sessionRepository = sessionRepository;
    }

    public HomeDataDto Create(CreateHomeArgs args, string token)
    {
        IsValidName(args.Name);
        IsValidAddressStreet(args.AddressStreet);
        IsValidAddressNumber(args.AddressNumber.ToString());
        IsValidLatitude(args.Latitude);
        IsValidLongitude(args.Longitude);
        IsValidNumberOfResidents(args.NumberOfResidents);

        var user = GetUserByToken(token);
        if (!LoggedUserHasPermission(user, Permit.CreateHome))
        {
            throw new PermissionDeniedException("You do not have permission to create a home");
        }

        var newHomeGuid = Guid.NewGuid();

        var associatedHome = new AssociatedHome(
            user.Id,
            newHomeGuid,
            true);

        var home = new Home(
            newHomeGuid,
            args.Name,
            args.AddressStreet,
            args.AddressNumber,
            args.Latitude,
            args.Longitude,
            args.NumberOfResidents,
            [associatedHome]);

        user.AssociatedHomes.Add(associatedHome);

        _homeRepository.Add(home);

        return new HomeDataDto(home);
    }

    public HomeDataDto? GetById(string homeGuid)
    {
        if (_homeRepository.Exists(Guid.Parse(homeGuid)) == false)
        {
            throw new ArgumentException(nameof(homeGuid));
        }

        return new HomeDataDto(_homeRepository.GetById(Guid.Parse(homeGuid))!);
    }

    public void DeleteById(string homeGuid)
    {
        if (_homeRepository.Exists(Guid.Parse(homeGuid)) == false)
        {
            throw new ArgumentException(nameof(homeGuid));
        }

        _homeRepository.Delete(Guid.Parse(homeGuid));
    }

    public void AddMember(string homeGuid, string userGuid, string token, bool notifications = false,
        bool addDevices = false,
        bool listDevices = false)
    {
        var owner = GetUserByToken(token);
        if (!LoggedUserHasPermission(owner, Permit.ManageMembers))
        {
            throw new PermissionDeniedException("You do not have permission to add members to homes");
        }

        var home = IsHomeValid(homeGuid);

        var user = IsUserValid(userGuid);

        IsFull(home);

        if (ItsAMember(home, user))
        {
            throw new Exception("User its already a member of this home");
        }

        ItsTheOwner(home, owner);

        var permits = CreatePermits(notifications, addDevices, listDevices);

        var associatedHome = new AssociatedHome(
            Guid.Parse(userGuid),
            home.Id,
            false);

        associatedHome.AddPermit(permits);

        user.AssociatedHomes.Add(associatedHome);

        home.Members.Add(associatedHome);

        _homeRepository.Update(home);
    }

    public void AddDevice(string homeGuid, string deviceGuid, string token, string alias = "")
    {
        var user = GetUserByToken(token);
        if (!LoggedUserHasPermission(user, Permit.ManageDevices))
        {
            throw new PermissionDeniedException("You do not have permission to add devices to homes");
        }

        var device = _deviceRepository.GetById(Guid.Parse(deviceGuid));
        var home = IsHomeValid(homeGuid);

        if (!ItsAMember(home, user))
        {
            throw new PermissionDeniedException("You are not a member of this home");
        }

        if (!home.Members.Exists(x =>
                x.UserId == user.Id && (x.IsOwner ||
                                        x.Permits.Any(y =>
                                            y.HomePermitId.ToString() == "3410b141-f8f2-494f-b596-ba4dc8e3de10"))))
        {
            throw new PermissionDeniedException("You does not have permission to add devices");
        }

        if (device == null!)
        {
            throw new ArgumentException("Device does not exist");
        }

        if (alias.IsNullOrEmpty())
        {
            alias = device.Name;
        }

        var associatedDevice = new AssociatedDevice(
            device.Id,
            home.Id,
            alias!,
            device.Type.Type);

        home.AssociatedDevices.Add(associatedDevice);

        _homeRepository.AddAssociatedDevice(associatedDevice);
        _homeRepository.Update(home);
    }

    public void ChangeAlias(string hardwareId, string token, string alias = "")
    {
        var user = GetUserByToken(token);
        if (!LoggedUserHasPermission(user, Permit.ManageDevices))
        {
            throw new PermissionDeniedException("You do not have permission to change device alias");
        }

        var home = _homeRepository.GetHomeByHardware(Guid.Parse(hardwareId));

        if (home == null)
        {
            throw new ArgumentException("The device is not part of any home");
        }

        if (!ItsAMember(home, user))
        {
            throw new PermissionDeniedException("You are not a member of this home");
        }

        if (!home.Members.Exists(x =>
                x.UserId == user.Id && (x.IsOwner ||
                                        x.Permits.Exists(y =>
                                            y.HomePermitId.ToString() == "3410b141-f8f2-494f-b596-ba4dc8e3de10"))))
        {
            throw new PermissionDeniedException("You does not have permission to add devices");
        }

        if (alias.IsNullOrEmpty())
        {
            var deviceId = home.AssociatedDevices.FirstOrDefault(x => x.HardwareId.ToString() == hardwareId)!.DeviceId;
            var device = _deviceRepository.GetById(deviceId);
            alias = device.Name;
        }

        home.AssociatedDevices.FirstOrDefault(x => x.HardwareId == Guid.Parse(hardwareId))!.Alias = alias;

        _homeRepository.Update(home);
    }

    public List<MemberInfoDto> GetMembers(string homeGuid, string token)
    {
        var loggedUser = GetUserByToken(token);
        if (!LoggedUserHasPermission(loggedUser, Permit.ManageMembers))
        {
            throw new PermissionDeniedException("You do not have permission to view members of homes");
        }

        var home = IsHomeValid(homeGuid);

        ItsTheOwner(home, loggedUser);

        return (from member in home.Members
                let user = _userRepository.GetById(member.UserId)
                let permits = member.Permits
                select new MemberInfoDto(user, permits)).ToList();
    }

    public List<DeviceHomeItemDto> GetDevices(string homeGuid, string token, string roomName = "")
    {
        var loggedUser = GetUserByToken(token);
        if (!loggedUser.Role.HasPermission(Permit.ManageDevices))
        {
            throw new PermissionDeniedException("You do not have permission to view devices of homes");
        }

        var home = IsHomeValid(homeGuid);

        if (!ItsAMember(home, loggedUser))
        {
            throw new PermissionDeniedException("You are not a member of this home");
        }

        if (!home.Members.Exists(x =>
                x.UserId == loggedUser.Id && (x.Permits.Exists(y => y.Permit.Name == "ListDevices") || x.IsOwner)))
        {
            throw new PermissionDeniedException("You dont have permission to do this");
        }

        var devices = new List<DeviceHomeItemDto>();

        if (!string.IsNullOrEmpty(roomName))
        {
            var room = home.Rooms.FirstOrDefault(x => x.Name == roomName);
            if (room == null)
            {
                throw new ArgumentException("The room does not exist");
            }

            foreach (var device in room.Devices)
            {
                var deviceEntity = _deviceRepository.GetById(device.DeviceId);
                devices.Add(new DeviceHomeItemDto(deviceEntity.Name!, device.HardwareId.ToString(),
                    deviceEntity.Model.Value, device.Alias,
                    deviceEntity.Photos!.Count > 0 ? deviceEntity.Photos[0] : "null",
                    device.IsConnected, device.State.ToString(), room.Name));
            }

            return devices;
        }

        // No usamos nameof porque puede cambiar en tiempo de ejecucion

        foreach (var device in home.AssociatedDevices)
        {
            var deviceEntity = _deviceRepository.GetById(device.DeviceId);
            devices.Add(new DeviceHomeItemDto(deviceEntity.Name!, device.HardwareId.ToString(),
                deviceEntity.Model.Value, device.Alias,
                deviceEntity.Photos![0],
                device.IsConnected, device.State.ToString(), device.RoomName));
        }

        return devices;
    }

    public void ReceivesNotifications(string homeGuid, string token, string userGuid)
    {
        var owner = GetUserByToken(token);
        if (!LoggedUserHasPermission(owner, Permit.ConfigureNotifications))
        {
            throw new PermissionDeniedException("You do not have permission to configure notifications for homes");
        }

        var home = IsHomeValid(homeGuid);

        ItsTheOwner(home, owner);

        var user = home.Members.FirstOrDefault(x => x.UserId == Guid.Parse(userGuid));

        if (!ItsAMember(home, IsUserValid(userGuid)))
        {
            throw new InvalidOperationException("You are not a member of this home");
        }

        user?.AddPermit([new HomePermit(HomePermit.ReceiveNotifications, "ReceiveNotifications")]);

        _homeRepository.Update(home);
    }

    public void AddDeviceToRoom(string homeGuid, string roomName, string hardwareId, string token)
    {
        var user = GetUserByToken(token);
        var home = IsHomeValid(homeGuid);

        if (!ItsAMember(home, user))
        {
            throw new PermissionDeniedException("You are not a member of this home");
        }

        if (!home.Members.Exists(x =>
                x.UserId == user.Id && (x.Permits.Exists(y => y!.Permit.Name == "CreateRoom") || x.IsOwner)))
        {
            throw new PermissionDeniedException("You dont have permission to do this");
        }

        var device = home.AssociatedDevices.FirstOrDefault(x => x.HardwareId.ToString() == hardwareId);
        if (device == null)
        {
            throw new ArgumentException("The device is not part of this home");
        }

        if (home.Rooms.Exists(x => x.Name == roomName))
        {
            if (home.Rooms.Exists(x => x.Devices.Exists(y => y.HardwareId == Guid.Parse(hardwareId))))
            {
                throw new ArgumentException("The device is already in a room");
            }

            home.Rooms.FirstOrDefault(x => x.Name == roomName)!.Devices.Add(device);
        }
        else
        {
            var room = new Room(roomName, homeGuid, device);
            home.Rooms.Add(room);
        }

        device.RoomName = roomName;

        _homeRepository.Update(home);
    }

    public List<HomeDataDto> GetUserHomes(string token)
    {
        var user = GetUserByToken(token);
        GetUserByToken(token);

        var homes = user.AssociatedHomes.Select(x => _homeRepository.GetById(x.HomeId)!).ToList();

        return homes.Select(home => new HomeDataDto(home)).ToList();
    }

    private User GetUserByToken(string token)
    {
        var user = _sessionRepository.GetSessionByToken(token);

        if (user == null)
        {
            throw new AuthenticationException("You are not logged in or your token have expired");
        }

        return user.User;
    }

    private static bool LoggedUserHasPermission(User user, Guid permitId)
    {
        return user.Role.HasPermission(permitId);
    }

    private User IsUserValid(string userGuid)
    {
        var user = _userRepository.GetById(Guid.Parse(userGuid));

        if (user == null)
        {
            throw new ArgumentException("The user is not registered");
        }

        return user;
    }

    private Home IsHomeValid(string homeGuid)
    {
        var home = _homeRepository.GetById(Guid.Parse(homeGuid));

        if (home == null)
        {
            throw new ArgumentException("The home does not exist");
        }

        return home;
    }

    private bool IsFull(Home home)
    {
        if (home.Members.Count >= home.NumberOfResidents)
        {
            throw new InvalidOperationException("Home is full");
        }

        return false;
    }

    private bool ItsAMember(Home home, User user)
    {
        if (!home.Members.Exists(x => x.UserId == user.Id))
        {
            return false;
        }

        return true;
    }

    private bool ItsTheOwner(Home home, User user)
    {
        if (!home.Members.Exists(x => x.UserId == user.Id && x.IsOwner))
        {
            throw new PermissionDeniedException("You must be the owner to do this");
        }

        return true;
    }

    private List<HomePermit> CreatePermits(bool notifications, bool addDevices, bool listDevices)
    {
        var permits = new List<HomePermit>();

        if (notifications)
        {
            var receiveNotificationsPermit = _homeRepository.GetHomePermitById(HomePermit.ReceiveNotifications);
            permits.Add(receiveNotificationsPermit!);
        }

        if (addDevices)
        {
            var addDevicesPermit = _homeRepository.GetHomePermitById(HomePermit.AddDevices);
            permits.Add(addDevicesPermit!);
        }

        if (listDevices)
        {
            var listDevicesPermit = _homeRepository.GetHomePermitById(HomePermit.ListDevices);
            permits.Add(listDevicesPermit!);
        }

        return permits;
    }

    private void IsValidAddressStreet(string addressStreet)
    {
        if (string.IsNullOrWhiteSpace(addressStreet))
        {
            throw new ArgumentNullException(addressStreet, "The address street is null or empty");
        }

        if (addressStreet.Length > 30)
        {
            throw new ArgumentException("The address street is too long", addressStreet);
        }
    }

    private void IsValidAddressNumber(string addressNumber)
    {
        if (string.IsNullOrWhiteSpace(addressNumber))
        {
            throw new ArgumentNullException(addressNumber, "The adress number is null or empty");
        }

        if (addressNumber.Length > 6)
        {
            throw new ArgumentException("The adress number is too long", addressNumber);
        }
    }

    private void IsValidLatitude(string latitude)
    {
        if (string.IsNullOrWhiteSpace(latitude))
        {
            throw new ArgumentNullException(latitude, "The latitude is null or empty");
        }

        if (latitude.Length > 20)
        {
            throw new ArgumentException("The latitude is too long", latitude);
        }
    }

    private void IsValidLongitude(string longitude)
    {
        if (string.IsNullOrWhiteSpace(longitude))
        {
            throw new ArgumentNullException(longitude, "The longitude is null or empty");
        }

        if (longitude.Length > 20)
        {
            throw new ArgumentException("The longitude is too long", longitude);
        }
    }

    private void IsValidNumberOfResidents(int numberOfResidents)
    {
        if (numberOfResidents <= 0)
        {
            throw new ArgumentException("The number of residents must be greater than 0");
        }
    }

    private void IsValidName(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
    }
}
