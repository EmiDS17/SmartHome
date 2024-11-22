namespace SmartHome.BusinessLogic.Homes.Entities;

public record DeviceHardwareDto
{
    public string Id { get; init; } = null!;

    public DeviceHardwareDto(string id)
    {
        Id = id;
    }
}
