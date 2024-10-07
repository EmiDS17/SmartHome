using Microsoft.EntityFrameworkCore;
using SmartHome.BusinessLogic.Companies;
using SmartHome.BusinessLogic.Test.Utility;

namespace SmartHome.BusinessLogic.Test.CompanyTests;

[TestClass]
public class CompanyRepositoryTest
{
    private readonly DbContext _context = DbContextBuilder.BuildTestDbContext();
    private CompanyRepository _companyRepository = null!;

    [TestInitialize]
    public void Initialize()
    {
        _companyRepository = new CompanyRepository(_context);
    }
}
