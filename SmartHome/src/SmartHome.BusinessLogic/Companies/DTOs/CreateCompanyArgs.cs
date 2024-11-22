namespace SmartHome.BusinessLogic.Companies.DTOs;

public record CreateCompanyArgs
{
    public string CompanyName { get; }
    public string LogoPath { get; }
    public int Rut { get; }

    public string ModelValidatorImplementationName { get; }

    public CreateCompanyArgs(string companyName, string logoPath, int rut, string modelValidatorImplementationName)
    {
        CompanyName = companyName;
        LogoPath = logoPath;
        Rut = rut;
        ModelValidatorImplementationName = modelValidatorImplementationName;
    }
}
