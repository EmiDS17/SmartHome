using SmartHome.BusinessLogic.Devices.DTOs;
using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.BusinessLogic.Utility;

namespace SmartHome.BusinessLogic.Devices;

public interface IDeviceService
{
    public void RegisterCamera(string token, CreateCameraArgs args);
    public void RegisterSensor(string token, CreateSensorArgs args);

    public PaginatedResult<DeviceItemDto> GetPaginatedFilteredDevices(string token, DeviceFilters filters, int page = 1,
        int pageSize = 10);

    public List<string> GetDeviceTypes();
    void SendNotification(string hardwareId, NotificationTypes notificationType);
}
