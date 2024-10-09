namespace SmartHome.BusinessLogic.Homes.Entities;

public class DeviceHomeItemDto
{
    public string Name { get; set; } = null!;
    public string Model { get; set; } = null!;
    public string Photo { get; set; } = null!;
    public bool IsConnected { get; set; }

    public DeviceHomeItemDto(string name, string model, string photo, bool isConnected)
    {
        Name = name;
        Model = model;
        Photo = photo;
        IsConnected = isConnected;
    }
}
