namespace SmartHome.BusinessLogic.Devices.Entities;

public class DeviceItemDto
{
    public string Name;

    public string Model;

    public string Photo;

    public string CompanyName;

    public DeviceItemDto(string name, string model, string photo, string companyName)
    {
        Name = name;
        Model = model;
        Photo = photo;
        CompanyName = companyName;
    }

    public DeviceItemDto(Device device)
    {
        Name = device.Name!;
        Model = device.Model!;
        Photo = device.Photos!.First();
        CompanyName = device.Company!.Name!;
    }
}
