using Microsoft.EntityFrameworkCore;
using SmartHome.BusinessLogic.Companies.Entities;

namespace SmartHome.BusinessLogic.Companies;

public class CompanyRepository : ICompanyRepository
{
    private readonly DbContext _context;

    public CompanyRepository(DbContext context)
    {
        _context = context;
    }

    public void AddCompany(Company company)
    {
        _context.Add(company);

        _context.SaveChanges();
    }

    public List<Company> GetAllCompanies()
    {
        throw new NotImplementedException();
    }

    public void UpdateCompany(Company company)
    {
        throw new NotImplementedException();
    }
}
