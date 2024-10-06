namespace SmartHome.BusinessLogic.Devices.Entities;

public class AssociatedDevice
{
    private Guid UserId { get; init; }
    private Guid HomeId { get; init; }
    private Guid HardwareId { get; init; }
    private bool IsConnected { get; set; }

    public AssociatedDevice(Guid userId, Guid homeId)
    {
        UserId = userId;
        HomeId = homeId;
        HardwareId = Guid.NewGuid();
        IsConnected = false;
    }
}
