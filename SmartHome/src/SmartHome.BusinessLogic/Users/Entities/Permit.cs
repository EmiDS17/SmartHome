using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHome.BusinessLogic.Users.Entities;

public sealed class Permit(string name)
{
    #region constant permits
    public static readonly Permit CreateAdmin = new("CreateAdmin");
    public static readonly Permit CreateCompanyOwner = new("CreateCompanyOwner");
    public static readonly Permit ViewAllAccounts = new("ViewAllAccounts");
    public static readonly Permit ViewAllCompanies = new("ViewAllCompanies");
    public static readonly Permit CreateCompany = new("CreateCompany");
    public static readonly Permit CreateCamera = new("CreateCamera");
    #endregion

    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }

    public override string ToString()
    {
        return name;
    }
}
