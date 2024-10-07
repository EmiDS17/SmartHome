using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Utility.Exceptions;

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
        try
        {
            _context.Add(company);

            _context.SaveChanges();

            return company;
        }
        catch (SqlException)
        {
            throw new DataAccessException("An error has occurred, please try again later.");
        }
        catch (DbUpdateException)
        {
            throw new DataAccessException("An error has occurred, please try again later.");
        }
    }

    public List<Company> GetAllCompanies()
    {
        try
        {
            return _context.Set<Company>()
                .Include(c => c.Owner)
                .ToList();
        }
        catch (SqlException)
        {
            throw new DataAccessException("An error has occurred, please try again later.");
        }
        catch (DbUpdateException)
        {
            throw new DataAccessException("An error has occurred, please try again later.");
        }
    }

    public void UpdateCompany(Company company)
    {
        try
        {
            _context.Update(company);

            _context.SaveChanges();
        }
        catch (SqlException)
        {
            throw new DataAccessException("An error has ocurred, please try again later.");
        }
        catch (DbUpdateException)
        {
            throw new DataAccessException("An error has ocurred, please try again later.");
        }
    }

    public Company GetCompanyById(Guid id)
    {
        return _context.Set<Company>()
            .Include(c => c.Owner)
            .FirstOrDefault(c => c.Id == id);
    }
}
