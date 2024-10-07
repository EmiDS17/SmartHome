namespace SmartHome.BusinessLogic.Companies.DTOs;

public record CreateCompanyArgs
{
    public string CompanyName { get; }
    public string LogoPath { get; }
    public int Rut { get; }

    public CreateCompanyArgs(string companyName, string logoPath, int rut)
    {
        CompanyName = companyName;
        LogoPath = logoPath;
        Rut = rut;
    }
}
