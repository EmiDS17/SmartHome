namespace SmartHome.BusinessLogic.Devices.Entities;

public class AssociatedDevice
{
    public Guid HomeId { get; init; }
    public Guid DeviceId { get; init; }
    public Guid HardwareId { get; init; }
    public bool IsConnected { get; set; }

    public AssociatedDevice()
    {
    }

    public AssociatedDevice(Guid deviceId, Guid homeId)
    {
        HomeId = homeId;
        DeviceId = deviceId;
        HardwareId = Guid.NewGuid();
        IsConnected = false;
    }
}
