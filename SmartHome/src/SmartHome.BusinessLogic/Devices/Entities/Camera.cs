using ModeloValidador.Abstracciones;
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

    public Camera(string? name, Modelo model, string? description, DeviceType type, List<string> photos,
        Company? company, bool supportsMotionDetection, bool supportsPersonDetection)
        : base(name, model, description, type, company, photos)
    {
        SupportsMotionDetection = supportsMotionDetection;
        SupportsPersonDetection = supportsPersonDetection;
    }

    public Camera(CreateCameraArgs args, DeviceType type, Company company)
        : base(args.Name, args.Model, args.Description, type, company, args.Photos)
    {
        SupportsMotionDetection = args.SupportsMotionDetection;
        SupportsPersonDetection = args.SupportsPersonDetection;
    }

    public Camera(CreateCameraArgs args, DeviceType type, Company company, string id)
        : base(args.Name, args.Model, args.Description, type, company, id, args.Photos)
    {
        SupportsMotionDetection = args.SupportsMotionDetection;
        SupportsPersonDetection = args.SupportsPersonDetection;
    }

    public void DetectMovement()
    {
        // physical implementation
    }

    public void DetectPerson()
    {
        // physical implementation
    }
}
