using ModeloValidador.Abstracciones;
using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Devices.DTOs;

namespace SmartHome.BusinessLogic.Devices.Entities;

public record Sensor : Device
{
    public Sensor()
    {
    }

    public Sensor(string? name, Modelo model, string? description, DeviceType type, Company company, List<string> photos)
        : base(name, model, description, type, company, photos)
    {
    }

    public Sensor(CreateSensorArgs args, DeviceType type, Company company)
        : base(args.Name, args.Model, args.Description, type, company, args.Photos)
    {
    }

    public void Detect()
    {
        // ToDo Implementation
    }
}
