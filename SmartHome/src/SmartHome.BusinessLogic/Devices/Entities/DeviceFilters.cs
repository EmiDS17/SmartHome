namespace SmartHome.BusinessLogic.Devices.Entities;

public record DeviceFilters
{
    public string Name { get; }
    public string Model { get; }
    public string CompanyName { get; }
    public string DeviceType { get; }

    public DeviceFilters(string name = "", string model = "", string companyName = "", string deviceType = "")
    {
        Name = name;
        Model = model;
        CompanyName = companyName;
        DeviceType = deviceType;
    }
}
