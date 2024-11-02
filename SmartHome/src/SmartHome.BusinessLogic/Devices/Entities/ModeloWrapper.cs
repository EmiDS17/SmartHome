using System.ComponentModel.DataAnnotations.Schema;
using ModeloValidador.Abstracciones;

namespace SmartHome.BusinessLogic.Devices.Entities;

public class ModeloWrapper()
{
    public string ModeloValue { get; set; } = null!;

    public ModeloWrapper(Modelo modelo)
        : this()
    {
        ModeloValue = modelo.Value;
    }

    public Modelo Modelo => new(ModeloValue);
}
