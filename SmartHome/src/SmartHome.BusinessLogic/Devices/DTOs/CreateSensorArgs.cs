namespace SmartHome.BusinessLogic.Devices.DTOs;

public record CreateSensorArgs
{
    public string Name { get; set; }
    public string Model { get; set; }
    public string Description { get; set; }
    public List<string> Photos { get; set; }

    public CreateSensorArgs(string name, string model, string description, List<string> photos)
    {
        Name = name;
        Model = model;
        Description = description;
        Photos = photos;
    }
}
