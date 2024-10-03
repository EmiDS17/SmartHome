using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Companies.Entities;

public sealed class Company
{
    public Guid Id { get; } = Guid.NewGuid();
    private string _name = null!;
    private string _logoPath = null!;
    private readonly List<Device> _devices = [];
    public int Rut { get; set; }

    public IReadOnlyList<Device> Devices => _devices;
  
    public User? Owner { get; set; }
    public Guid OwnerId { get; set; }

    public Company()
    {
    }

    public Company(string? name, User user, string? logoPath, int rut)
    {
        Name = name;
        Owner = user;
        OwnerId = user.Id;
        LogoPath = logoPath;
        Rut = rut;
    }

    public string? Name
    {
        get => _name;
        set => _name = ValidName(value);
    }

    public string? LogoPath
    {
        get => _logoPath;
        set => _logoPath = ValidLogoPath(value);
    }

    public void AddDevice(Device device)
    {
        _devices.Add(device);
    }

    #region auxiliary validation methods

    private static string ValidName(string? name)
    {
        if (string.IsNullOrEmpty(name?.Trim()))
        {
            throw new ArgumentNullException(nameof(name), "Company name cannot be null or empty");
        }

        return name.Trim();
    }

    private static string ValidLogoPath(string? path)
    {
        if (string.IsNullOrEmpty(path?.Trim()))
        {
            throw new ArgumentNullException(nameof(path), "Company's logo path cannot be null or empty");
        }

        return path.Trim();
    }

    #endregion
}
