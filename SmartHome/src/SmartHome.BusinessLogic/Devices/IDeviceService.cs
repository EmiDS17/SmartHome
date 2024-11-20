using SmartHome.BusinessLogic.Devices.DTOs;
using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.BusinessLogic.Utility;

namespace SmartHome.BusinessLogic.Devices;

public interface IDeviceService
{
    public void RegisterCamera(string token, CreateCameraArgs args);
    public void RegisterWindowSensor(string token, CreateWindowSensorArgs args);
    public void RegisterLamp(string token, CreateLampArgs args);
    public void RegisterMovementSensor(string token, CreateMovementSensorArgs args);

    public PaginatedResult<DeviceItemDto> GetPaginatedDevices(string token, DeviceFilters filters, int page = 1,
        int pageSize = 10);

    public List<string> GetDeviceTypes();
    public void SendNotification(string hardwareId, NotificationTypes notificationType);

    public void ChangeState(string hardwareId, DeviceState state);

    public void ConnectDevice(string hardwareId);

    public void DisconnectDevice(string hardwareId);
}
