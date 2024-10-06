using SmartHome.BusinessLogic.Companies.Entities;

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

    public void Detect()
    {
        // ToDo Implementation
    }
}
