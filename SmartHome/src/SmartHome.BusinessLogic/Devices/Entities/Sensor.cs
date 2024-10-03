using SmartHome.BusinessLogic.Companies.Entities;

namespace SmartHome.BusinessLogic.Devices.Entities;

public class Sensor(string name, string model, string description, Company company, List<string> photos)
    : Device(name, model, description, DeviceType.Sensor, company, photos)
{
    public void Detect()
    {
        // ToDo Implementation
    }
}
