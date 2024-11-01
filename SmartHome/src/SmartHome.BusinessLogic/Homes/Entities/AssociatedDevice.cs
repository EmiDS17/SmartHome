namespace SmartHome.BusinessLogic.Homes.Entities;

public class AssociatedDevice
{
    public Guid HomeId { get; init; }
    public Guid DeviceId { get; init; }
    public Guid HardwareId { get; init; }

    public string Alias { get; init; } = null!;
    public bool IsConnected { get; set; }

    public AssociatedDevice()
    {
    }

    public AssociatedDevice(Guid deviceId, Guid homeId, string alias)
    {
        HomeId = homeId;
        DeviceId = deviceId;
        HardwareId = Guid.NewGuid();
        Alias = alias;
        IsConnected = false;
    }
}
