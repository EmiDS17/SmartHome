namespace SmartHome.BusinessLogic.Devices.Entities;

public record DeviceFilters()
{
    public string? Name { get; set; }
    public string? Model { get; set; }
    public string? CompanyName { get; set; }
    public string? DeviceType { get; set; }

    public DeviceFilters(string? name = null, string? model = null, string? companyName = null, string? deviceType = null)
        : this()
    {
        Name = name;
        Model = model;
        CompanyName = companyName;
        DeviceType = deviceType;
    }
}
