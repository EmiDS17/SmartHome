using System.ComponentModel.DataAnnotations;
using ModeloValidador.Abstracciones;
using SmartHome.BusinessLogic.Companies.Entities;

namespace SmartHome.BusinessLogic.Devices.Entities;

public abstract record Device()
{
    public Guid Id { get; } = Guid.NewGuid();
    private readonly string _name = null!;
    private readonly Modelo _model;
    private readonly string _description = null!;
    private readonly List<string> _photos = [];
    public virtual DeviceType Type { get; init; } = null!;
    public Guid TypeId { get; init; }

    private readonly Company _company = null!;
    public Guid CompanyId { get; init; }

    protected Device(string? name, Modelo model, string? description, DeviceType type,
        Company? company, List<string>? photos = null)
        : this()
    {
        Name = name;
        Model = model;
        Description = description;
        Type = type;
        TypeId = type.Id;
        Company = company;
        CompanyId = company!.Id;
        Photos = photos;
    }

    [MaxLength(50)]
    public string? Name
    {
        get => _name;
        init => _name = ValidName(value);
    }

    [MaxLength(50)]
    public Modelo? Model
    {
        get => _model;
        init => _model = ValidModel(value);
    }

    [MaxLength(500)]
    public string? Description
    {
        get => _description;
        init => _description = ValidDescription(value);
    }

    public List<string>? Photos
    {
        get => _photos;
        init => _photos = value ?? [];
    }

    public virtual Company? Company
    {
        get => _company;
        init => _company = ValidCompany(value);
    }

    #region auxiliary validation methods

    private static string ValidName(string? name)
    {
        if (string.IsNullOrEmpty(name?.Trim()))
        {
            throw new ArgumentNullException(nameof(name), "Device name cannot be null or empty");
        }

        if (name.Trim().Length > 50)
        {
            throw new ArgumentException("Device name cannot be longer than 50 characters", nameof(name));
        }

        return name.Trim();
    }

    private static Modelo ValidModel(Modelo? model)
    {
        if(model is null)
        {
            throw new ArgumentNullException(nameof(model), "Device model cannot be null");
        }

        return (Modelo)model;
    }

    private static string ValidDescription(string? description)
    {
        if (string.IsNullOrEmpty(description?.Trim()))
        {
            throw new ArgumentNullException(nameof(description), "Device description cannot be null or empty");
        }

        if (description.Trim().Length > 500)
        {
            throw new ArgumentException("Device description cannot be longer than 500 characters", nameof(description));
        }

        return description.Trim();
    }

    private static Company ValidCompany(Company? company)
    {
        if (company is null)
        {
            throw new ArgumentNullException(nameof(company), "Device company cannot be null");
        }

        return company;
    }

    #endregion
}
