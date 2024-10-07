using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using SmartHome.BusinessLogic.Companies;
using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Test.Utility;
using SmartHome.BusinessLogic.Users.Entities;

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
        _context.Database.EnsureCreated();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
    }
}
