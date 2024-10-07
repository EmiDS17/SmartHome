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

    public Company AddCompany(Company company)
    {
        _context.Add(company);

        _context.SaveChanges();

        return company;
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

    public Company GetCompanyById(Guid id)
    {
        return _context.Set<Company>()
            .Include(c => c.Owner)
            .FirstOrDefault(c => c.Id == id);
    }
}
