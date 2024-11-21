using SmartHome.BusinessLogic.Devices.Entities;

namespace SmartHome.BusinessLogic.Homes.Entities;

public class AssociatedDevice
{
    public Guid HomeId { get; init; }
    public Guid DeviceId { get; init; }
    public Guid HardwareId { get; init; } = Guid.NewGuid();

    public string DeviceType { get; set; } = null!;
    public string Alias { get; set; } = null!;
    public bool IsConnected { get; set; }

    public DeviceState State { get; set; } = DeviceState.NoState;

    public string RoomName { get; set; } = string.Empty;

    public AssociatedDevice()
    {
    }

    public AssociatedDevice(Guid deviceId, Guid homeId, string alias, string deviceType,
        DeviceState state = DeviceState.NoState)
    {
        HomeId = homeId;
        DeviceId = deviceId;
        Alias = alias;
        IsConnected = false;
        State = state;
        DeviceType = deviceType;
    }
}
