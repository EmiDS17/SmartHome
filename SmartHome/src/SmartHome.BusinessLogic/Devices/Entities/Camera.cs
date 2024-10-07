using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Devices.DTOs;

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

    public Camera(CreateCameraArgs args, Company company)
        : base(args.Name, args.Model, args.Description, DeviceType.Camera, company, args.Photos)
    {
        SupportsMotionDetection = args.SupportsMotionDetection;
        SupportsPersonDetection = args.SupportsPersonDetection;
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
