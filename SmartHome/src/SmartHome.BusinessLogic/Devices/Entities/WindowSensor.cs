using ModeloValidador.Abstracciones;
using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Devices.DTOs;

namespace SmartHome.BusinessLogic.Devices.Entities;

public record WindowSensor : Device
{
    public WindowSensor()
    {
    }

    public WindowSensor(string? name, Modelo model, string? description, DeviceType type, Company company,
        List<string> photos)
        : base(name, model, description, type, company, photos)
    {
    }

    public WindowSensor(CreateWindowSensorArgs args, DeviceType type, Company company)
        : base(args.Name, args.Model, args.Description, type, company, args.Photos)
    {
    }

    public WindowSensor(CreateWindowSensorArgs args, DeviceType type, Company company, string id)
        : base(args.Name, args.Model, args.Description, type, company, id, args.Photos)
    {
    }

    public void Detect()
    {
        // ToDo Implementation
    }
}
