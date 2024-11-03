using System.ComponentModel.DataAnnotations;
using ModeloValidador.Abstracciones;
using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Companies.Entities;

public record Company()
{
    public Guid Id { get; } = Guid.NewGuid();
    private readonly string _name = null!;
    private readonly string _logoPath = null!;
    private readonly List<Device> _devices = [];
    public int Rut { get; init; }

    public virtual IReadOnlyList<Device> Devices => _devices;

    public virtual User Owner { get; init; } = null!;
    public Guid OwnerId { get; init; }

    private readonly IModeloValidador? _modelValidator = null!;

    public Company(string? name, User user, string? logoPath, int rut, IModeloValidador? modelValidator = null)
        : this()
    {
        Name = name;
        Owner = user;
        OwnerId = user.Id;
        LogoPath = logoPath;
        Rut = rut;
        _modelValidator = modelValidator;
    }

    [MaxLength(50)]
    public string? Name
    {
        get => _name;
        init => _name = ValidName(value);
    }

    [MaxLength(75)]
    public string? LogoPath
    {
        get => _logoPath;
        init => _logoPath = ValidLogoPath(value);
    }

    public void AddDevice(Device device)
    {
        if (device.Type.Id == DeviceType.Camera)
        {
            if (_modelValidator?.EsValido(device.Model.Modelo) is false)
            {
                throw new ArgumentException("Device model does not meet the required validation.");
            }
        }

        _devices.Add(device);
    }

    #region auxiliary validationmethods

    private static string ValidName(string? name)
    {
        if (string.IsNullOrEmpty(name?.Trim()))
        {
            throw new ArgumentNullException(nameof(name), "Company name cannot be null or empty");
        }

        if (name.Trim().Length > 50)
        {
            throw new ArgumentException("Company name cannot be longer than 50 characters", nameof(name));
        }

        return name.Trim();
    }

    private static string ValidLogoPath(string? path)
    {
        if (string.IsNullOrEmpty(path?.Trim()))
        {
            throw new ArgumentNullException(nameof(path), "Company's logo path cannot be null or empty");
        }

        if (path.Trim().Length > 75)
        {
            throw new ArgumentException("Company's logo path cannot be longer than 75 characters", nameof(path));
        }

        return path.Trim();
    }

    #endregion
}
