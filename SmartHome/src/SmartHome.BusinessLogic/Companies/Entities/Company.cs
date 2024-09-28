namespace SmartHome.BusinessLogic.Companies.Entities;

public sealed class Company
{
    public Guid Id { get; } = Guid.NewGuid();
    private string _name = null!;
    private string _logoAddress = null!;
    public int Rut { get; set; }

    public Company(string? name, string? logoAddress, int rut)
    {
        Name = name;
        LogoAddress = logoAddress;
        Rut = rut;
    }

    public string? Name
    {
        get => _name;
        set => _name = ValidName(value);
    }

    public string LogoAddress
    {
        get => _logoAddress;
        set => _logoAddress = value;
    }

    #region auxiliary validationmethods

    private static string ValidName(string? name)
    {
        if (string.IsNullOrEmpty(name?.Trim()))
        {
            throw new ArgumentNullException(nameof(name), "Company name cannot be null or empty");
        }

        return name.Trim();
    }
    #endregion
}
