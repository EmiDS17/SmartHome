using ModeloValidador.Abstracciones;

namespace SmartHome.BusinessLogic.Devices.Entities;

public class ModeloWrapper()
{
    public ModeloWrapper(Modelo modelo)
        : this()
    {
        Modelo = modelo;
        Value = modelo.Value;
    }

    public Modelo Modelo { get; }

    public string Value { get; private set; } = null!;
}
