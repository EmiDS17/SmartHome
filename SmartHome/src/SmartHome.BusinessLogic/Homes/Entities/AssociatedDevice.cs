namespace SmartHome.BusinessLogic.Devices.Entities;

public class AssociatedDevice
{
    private Guid HomeId { get; init; }
    private Guid DeviceId { get; init; }
    private Guid HardwareId { get; init; }
    private bool IsConnected { get; set; }

    public AssociatedDevice(Guid deviceId, Guid homeId)
    {
        HomeId = homeId;
        DeviceId = deviceId;
        HardwareId = Guid.NewGuid();
        IsConnected = false;
    }
}
