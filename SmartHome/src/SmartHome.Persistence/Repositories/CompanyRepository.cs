using Microsoft.EntityFrameworkCore;
using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Companies.Repositories;

namespace SmartHome.Persistence.Repositories;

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
        return _context.Set<Company>()
            .Include(c => c.Owner)
            .ToList();
    }

    public void UpdateCompany(Company company)
    {
        _context.Update(company);

        _context.SaveChanges();
    }
}
