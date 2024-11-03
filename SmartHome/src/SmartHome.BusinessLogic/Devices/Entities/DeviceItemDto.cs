using ModeloValidador.Abstracciones;

namespace SmartHome.BusinessLogic.Devices.Entities;

public class DeviceItemDto
{
    public readonly string Name;

    public Modelo Model;

    public readonly string Photo;

    public readonly string CompanyName;

    public DeviceItemDto(string name, Modelo model, string photo, string companyName)
    {
        Name = name;
        Model = model;
        Photo = photo;
        CompanyName = companyName;
    }

    public DeviceItemDto(Device device)
    {
        Name = device.Name!;
        Model = device.Model.Modelo;
        Photo = device.Photos!.First();
        CompanyName = device.Company!.Name!;
    }
}
