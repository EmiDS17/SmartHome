using SmartHome.BusinessLogic.Companies.Entities;

namespace SmartHome.BusinessLogic.Companies;

public interface ICompanyRepository
{
    public List<Company> GetAllCompanies();
}
