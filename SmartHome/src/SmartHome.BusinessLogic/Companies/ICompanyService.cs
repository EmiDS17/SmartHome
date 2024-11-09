using SmartHome.BusinessLogic.Companies.DTOs;
using SmartHome.BusinessLogic.Utility;

namespace SmartHome.BusinessLogic.Companies;

public interface ICompanyService
{
    public void CreateCompany(string token, CreateCompanyArgs args);
    public PaginatedResult<CompanyListingDto> GetPaginatedCompanies(string token, PaginatedCompaniesArgs args);
    public ModelValidatorListDto GetModelValidators();
}
