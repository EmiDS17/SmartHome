namespace SmartHome.BusinessLogic.Devices.DTOs;

public record CreateCameraArgs
{
    public string Name { get; init; }
    public string Model { get; init; }
    public string Description { get; init; }
    public List<string> Photos { get; init; }
    public bool SupportsMotionDetection { get; init; }
    public bool SupportsPersonDetection { get; init; }

    public CreateCameraArgs(string name, string model, string description, List<string> photos,
        bool supportsMotionDetection, bool supportsPersonDetection)
    {
        Name = name;
        Model = model;
        Description = description;
        Photos = photos;
        SupportsMotionDetection = supportsMotionDetection;
        SupportsPersonDetection = supportsPersonDetection;
    }
}
