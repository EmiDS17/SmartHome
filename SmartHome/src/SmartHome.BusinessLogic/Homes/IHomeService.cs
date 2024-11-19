using SmartHome.BusinessLogic.Homes.Entities;
using SmartHome.BusinessLogic.Users.DTOs;

namespace SmartHome.BusinessLogic.Homes;

public interface IHomeService
{
    public HomeDataDto Create(CreateHomeArgs args, string token);
    public HomeDataDto? GetById(string homeGuid);
    public void DeleteById(string homeGuid);
    public void AddDevice(string homeGuid, string deviceGuid, string token, string alias);

    public void ChangeAlias(string hardwareId, string token, string alias);

    public void AddMember(string homeGuid, string userGuid, string token, bool notifications, bool addDevices,
        bool listDevices);

    List<MemberInfoDto> GetMembers(string homeGuid, string token);
    List<DeviceHomeItemDto> GetDevices(string homeGuid, string token, string roomName);
    public void ReceivesNotifications(string homeGuid, string token, string userGuid);

    public void AddDeviceToRoom(string homeGuid, string roomName, string hardwareId, string token);

    public List<HomeDataDto> GetUserHomes(string token);
}
