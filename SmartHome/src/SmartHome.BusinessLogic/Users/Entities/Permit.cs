using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHome.BusinessLogic.Users.Entities;

public sealed class Permit()
{
    #region constant permits

    public static readonly Permit CreateAdmin = new("CreateAdmin");
    public static readonly Permit CreateCompanyOwner = new("CreateCompanyOwner");
    public static readonly Permit ViewAllAccounts = new("ViewAllAccounts");
    public static readonly Permit ViewAllCompanies = new("ViewAllCompanies");
    public static readonly Permit CreateCompany = new("CreateCompany");
    public static readonly Permit CreateCamera = new("CreateCamera");
    public static readonly Permit CreateSensor = new("CreateSensor");

    #endregion

    private readonly string _name = null!;

    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }

    public Permit(string name)
        : this()
    {
        _name = name;
    }

    public override string ToString()
    {
        return _name;
    }
}
