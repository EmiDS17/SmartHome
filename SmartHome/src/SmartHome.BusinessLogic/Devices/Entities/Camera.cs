using SmartHome.BusinessLogic.Companies.Entities;

namespace SmartHome.BusinessLogic.Devices.Entities;

public record Camera : Device
{
    public bool SupportsMotionDetection { get; init; }
    public bool SupportsPersonDetection { get; init; }

    public Camera()
    {
    }

    public Camera(string? name, string? model, string? description, List<string> photos,
        Company? company, bool supportsMotionDetection, bool supportsPersonDetection)
        : base(name, model, description, DeviceType.Camera, company, photos)
    {
        SupportsMotionDetection = supportsMotionDetection;
        SupportsPersonDetection = supportsPersonDetection;
    }

    public void DetectMovement()
    {
        // ToDo Implementation
    }

    public void DetectPerson()
    {
        // ToDo Implementation
    }
}
