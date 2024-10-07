using SmartHome.BusinessLogic.Devices.Entities;

namespace SmartHome.BusinessLogic.Devices.DTOs;

public record CreateCameraArgs()
{
    public string Name { get; init; } = null!;
    public string Model { get; init; } = null!;
    public string Description { get; init; } = null!;
    public List<string> Photos { get; init; } = null!;
    public bool SupportsMotionDetection { get; init; }
    public bool SupportsPersonDetection { get; init; }

    public CreateCameraArgs(string name, string model, string description, List<string> photos,
        bool supportsMotionDetection, bool supportsPersonDetection)
        : this()
    {
        Name = name;
        Model = model;
        Description = description;
        Photos = photos;
        SupportsMotionDetection = supportsMotionDetection;
        SupportsPersonDetection = supportsPersonDetection;
    }
}
