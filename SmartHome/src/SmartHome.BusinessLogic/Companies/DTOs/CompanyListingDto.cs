using SmartHome.BusinessLogic.Companies.Entities;

namespace SmartHome.BusinessLogic.Companies.DTOs;

public class CompanyListingDto
{
    public string? CompanyName { get; set; }
    public string OwnerFullName { get; set; }
    public string? OwnerEmail { get; set; }
    public int Rut { get; set; }

    public CompanyListingDto(Company company)
    {
        CompanyName = company.Name;
        OwnerFullName = company.Owner.FullName;
        OwnerEmail = company.Owner.Email;
        Rut = company.Rut;
    }
}
