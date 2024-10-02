using SmartHome.BusinessLogic.Companies.Entities;

namespace SmartHome.BusinessLogic.Companies;

public interface ICompanyRepository
{
    public void AddCompany(Company company);
    public List<Company> GetAllCompanies();
    void UpdateCompany(Company? loggedUserOwnedCompany);
}
