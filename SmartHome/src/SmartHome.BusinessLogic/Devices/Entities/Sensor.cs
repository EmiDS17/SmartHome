using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Devices.DTOs;

namespace SmartHome.BusinessLogic.Devices.Entities;

public record Sensor : Device
{
    public Sensor()
    {
    }

    public Sensor(string? name, string? model, string? description, Company company, List<string> photos)
        : base(name, model, description, DeviceType.Sensor, company, photos)
    {
    }

    public Sensor(CreateSensorArgs args, Company company)
        : base(args.Name, args.Model, args.Description, DeviceType.Sensor, company, args.Photos)
    {
    }

    public void Detect()
    {
        // ToDo Implementation
    }
}
