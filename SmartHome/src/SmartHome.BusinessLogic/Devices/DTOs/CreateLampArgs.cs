using ModeloValidador.Abstracciones;

namespace SmartHome.BusinessLogic.Devices.DTOs;

public record CreateLampArgs()
{
    public string Name { get; set; } = null!;
    public Modelo Model { get; set; }
    public string Description { get; set; } = null!;
    public List<string> Photos { get; set; } = null!;

    public CreateLampArgs(string name, Modelo model, string description, List<string> photos)
        : this()
    {
        Name = name;
        Model = model;
        Description = description;
        Photos = photos;
    }
}
