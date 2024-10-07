using SmartHome.BusinessLogic.Companies.Entities;

namespace SmartHome.BusinessLogic.Companies;

public interface ICompanyRepository
{
    public Company AddCompany(Company company);
    public List<Company> GetAllCompanies();
    public Company GetCompanyById(Guid id);
    void UpdateCompany(Company company);
}
