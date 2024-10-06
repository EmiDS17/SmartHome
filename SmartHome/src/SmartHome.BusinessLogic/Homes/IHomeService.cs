using SmartHome.BusinessLogic.Homes.Entities;
using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Homes;

public interface IHomeService
{
    Home Create(CreateHomeArgs args, string token);
    Home GetById(string homeGuid);
    void DeleteById(string homeGuid);
    public void AddDevice(string homeGuid, string deviceGuid, string token);
    void AddMember(string homeGuid, string userGuid);
    List<User> GetMembers(string homeGuid, string token);
    List<DeviceItemDto> GetDevices(string homeGuid, string token);
    public void SendNotifications(string homeGuid, string token, string userGuid);
}
