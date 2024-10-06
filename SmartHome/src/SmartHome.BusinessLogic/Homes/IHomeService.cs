using SmartHome.BusinessLogic.Homes.Entities;
using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Homes;

public interface IHomeService
{
    public Home Create(CreateHomeArgs args, string token);
    public Home GetById(string homeGuid);
    public void DeleteById(string homeGuid);
    public void AddDevice(string homeGuid, string deviceGuid, string token);

    public void AddMember(string homeGuid, string userGuid, string token, bool notifications, bool addDevices,
        bool listDevices);

    List<MemberInfoDto> GetMembers(string homeGuid, string token);
    List<DeviceItemDto> GetDevices(string homeGuid, string token);
    public void SendNotifications(string homeGuid, string token, string userGuid);
}
