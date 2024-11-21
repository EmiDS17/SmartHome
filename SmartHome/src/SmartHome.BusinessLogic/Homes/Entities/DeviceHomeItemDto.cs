using SmartHome.BusinessLogic.Devices.Entities;

namespace SmartHome.BusinessLogic.Homes.Entities;

public class DeviceHomeItemDto
{
    public string Name { get; set; } = null!;

    public string HardwareId { get; set; } = null!;
    public string Model { get; set; } = null!;
    public string Photo { get; set; } = null!;

    public string Alias { get; init; } = null!;
    public bool IsConnected { get; set; }

    public string RoomName { get; set; } = string.Empty;

    public DeviceState State { get; set; }

    public DeviceHomeItemDto(string name, string hardwareId, string model, string alias, string photo, bool isConnected,
        DeviceState state, string roomName)
    {
        Name = name;
        HardwareId = hardwareId;
        Model = model;
        Photo = photo;
        IsConnected = isConnected;
        Alias = alias;
        State = state;
        RoomName = roomName;
    }
}
