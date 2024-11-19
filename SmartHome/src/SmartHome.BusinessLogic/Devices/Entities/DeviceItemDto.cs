using ModeloValidador.Abstracciones;

namespace SmartHome.BusinessLogic.Devices.Entities;

public sealed record DeviceItemDto
{
    public string Name { get; set; }

    public string Model { get; set; }
    public string Photo { get; set; }
    public string CompanyName { get; set; }

    public DeviceItemDto(string name, string model, string photo, string companyName)
    {
        Name = name;
        Model = model;
        Photo = photo;
        CompanyName = companyName;
    }

    public DeviceItemDto(Device device)
    {
        Name = device.Name!;
        Model = device.Model.Value;
        Photo = device.Photos!.First();
        CompanyName = device.Company!.Name!;
    }
}
