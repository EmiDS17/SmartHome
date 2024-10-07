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

    [TestMethod]
    public void AddCompany_WhenInfoIsProvided_ShouldReturnCompany()
    {
        // Arrange
        var owner = new User("Dummy", "Dummy",
            "email@dummy.com", "password",
            new Role("CompanyOwner") { Id = Role.CompanyOwner });

        var company = new Company("TestCompany",
            owner, "TestPath", 1234);

        // Act
        _companyRepository.AddCompany(company);

        // Assert
        using var otherContext = DbContextBuilder.BuildTestDbContext();

        var companies = otherContext.Companies.Include(c => c.Owner).ToList();

        companies.Should().HaveCount(1);
        companies[0].Id.Should().Be(company.Id);
        companies[0].Name.Should().Be(company.Name);
        companies[0].Owner.Id.Should().Be(owner.Id);
        companies[0].Rut.Should().Be(company.Rut);
        companies[0].LogoPath.Should().Be(company.LogoPath);
    }
}
