using SmartHome.BusinessLogic.Companies.Entities;

namespace SmartHome.BusinessLogic.Devices.Entities;

public class Sensor(string name, string model, string description, Company company)
    : Device(name, model, description, DeviceType.Sensor, company)
{
    public void Detect()
    {
        // ToDo Implementation
    }
}
