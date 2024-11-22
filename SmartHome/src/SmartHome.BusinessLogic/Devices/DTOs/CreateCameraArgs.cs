using DeviceImporter.Abstractions;
using ModeloValidador.Abstracciones;

namespace SmartHome.BusinessLogic.Devices.DTOs;

public record CreateCameraArgs()
{
    public string Name { get; init; } = null!;
    public Modelo Model { get; init; }
    public string Description { get; init; } = null!;
    public List<string> Photos { get; init; } = null!;
    public bool SupportsMotionDetection { get; init; }
    public bool SupportsPersonDetection { get; init; }

    public CreateCameraArgs(string name, Modelo model, string description, List<string> photos,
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

    public CreateCameraArgs(ImportedDevice device)
        : this()
    {
        Name = device.Name;
        Model = new Modelo(device.Model);
        Description = device.Description;

        var primaryPhoto = device.Photos.FirstOrDefault(p => p.IsPrimary)?.Path ?? "No primary photo";

        var otherPhotos = device.Photos
            .Where(p => !p.IsPrimary)
            .Select(p => p.Path)
            .ToList();

        Photos = [primaryPhoto, .. otherPhotos];

        SupportsMotionDetection = false;
        SupportsPersonDetection = false;
    }
}
