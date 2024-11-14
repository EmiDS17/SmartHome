using ModeloValidador.Abstracciones;

namespace SmartHome.BusinessLogic.Devices.DTOs;

public class CreateMovementSensorArgs
{
    public string Name { get; }
    public Modelo Model { get; }
    public string Description { get; }
    public List<string> Photos { get; }

    public CreateMovementSensorArgs(string name, Modelo model, string description, List<string> photos)
    {
        Name = name;
        Model = model;
        Description = description;
        Photos = photos;
    }
}
