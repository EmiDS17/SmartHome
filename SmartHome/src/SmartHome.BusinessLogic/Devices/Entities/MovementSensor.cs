using ModeloValidador.Abstracciones;
using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Devices.DTOs;

namespace SmartHome.BusinessLogic.Devices.Entities;

public record MovementSensor : Device
{
    public MovementSensor()
    {
    }

    public MovementSensor(string? name, Modelo model, string? description, DeviceType type, Company company,
        List<string> photos)
        : base(name, model, description, type, company, photos)
    {
    }

    public MovementSensor(CreateMovementSensorArgs args, DeviceType type, Company company)
        : base(args.Name, args.Model, args.Description, type, company, args.Photos)
    {
    }

    public MovementSensor(CreateMovementSensorArgs args, DeviceType type, Company company, string id)
        : base(args.Name, args.Model, args.Description, type, company, id, args.Photos)
    {
    }
}
