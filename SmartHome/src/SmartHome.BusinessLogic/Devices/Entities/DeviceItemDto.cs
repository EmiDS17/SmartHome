namespace SmartHome.BusinessLogic.Devices.Entities;

public sealed record DeviceItemDto
{
    public string Id { get; init; } = null!;
    public string Name { get; set; }

    public string Model { get; set; }
    public string Photo { get; set; }
    public string CompanyName { get; set; }

    public DeviceItemDto(string id, string name, string model, string photo, string companyName)
    {
        Id = id;
        Name = name;
        Model = model;
        Photo = photo;
        CompanyName = companyName;
    }

    public DeviceItemDto(Device device)
    {
        Id = device.Id.ToString();
        Name = device.Name!;
        Model = device.Model.Value;
        Photo = device.Photos!.First();
        CompanyName = device.Company?.Name!;
    }
}
