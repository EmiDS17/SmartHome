using SmartHome.BusinessLogic.Devices.DTOs;
using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.BusinessLogic.Utility;

namespace SmartHome.BusinessLogic.Devices;

public interface IDeviceService
{
    public void RegisterCamera(string token, CreateCameraArgs args, string id = "");
    public void RegisterWindowSensor(string token, CreateWindowSensorArgs args, string id = "");
    public void RegisterLamp(string token, CreateLampArgs args, string id = "");
    public void RegisterMovementSensor(string token, CreateMovementSensorArgs args, string id = "");

    public List<string> GetDeviceImporters();

    public Dictionary<string, string> GetDeviceImporterParameters(string className);
    public void ImportDevices(string token, Dictionary<string, object> parameters, string className);

    public PaginatedResult<DeviceItemDto> GetPaginatedDevices(string token, DeviceFilters filters, int page = 1,
        int pageSize = 10);

    public List<string> GetDeviceTypes();
    public void SendNotification(string hardwareId, NotificationTypes notificationType);

    public void ChangeState(string hardwareId, DeviceState state);

    public void ConnectDevice(string hardwareId);

    public void DisconnectDevice(string hardwareId);
}
