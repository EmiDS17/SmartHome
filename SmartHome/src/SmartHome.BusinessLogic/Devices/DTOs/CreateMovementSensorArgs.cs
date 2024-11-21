using DeviceImporter.Abstractions;
using ModeloValidador.Abstracciones;

namespace SmartHome.BusinessLogic.Devices.DTOs;

public class CreateMovementSensorArgs()
{
    public string Name { get; set; } = null!;
    public Modelo Model { get; set; }
    public string Description { get; set; } = null!;
    public List<string> Photos { get; set; } = null!;

    public CreateMovementSensorArgs(string name, Modelo model, string description, List<string> photos)
        : this()
    {
        Name = name;
        Model = model;
        Description = description;
        Photos = photos;
    }

    public CreateMovementSensorArgs(ImportedDevice device)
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
    }
}
