using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ModeloValidador.Abstracciones;
using Moq;
using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.Persistence.Repositories;
using SmartHome.Persistence.Test.Utility;

namespace SmartHome.Persistence.Test;

[TestClass]
public class CompanyRepositoryTest
{
    private readonly DbContext _context = DbContextBuilder.BuildTestDbContext();
    private CompanyRepository _companyRepository = null!;
    private Mock<IModeloValidador> _modelValidator = null!;

    [TestInitialize]
    public void Initialize()
    {
        _modelValidator = new Mock<IModeloValidador>(MockBehavior.Strict);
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
            owner, "TestPath", 1234, _modelValidator.Object);

        // Act
        _companyRepository.AddCompany(company);

        // Assert
        using var otherContext = DbContextBuilder.BuildTestDbContext();

        var companies = otherContext.Companies
            .Include(c => c.Owner)
            .ToList();

        companies.Should().HaveCount(1);

        var companySaved = companies[0];
        companySaved.Id.Should().Be(company.Id);
        companySaved.Name.Should().Be(company.Name);
        companySaved.Owner.Id.Should().Be(owner.Id);
        companySaved.Rut.Should().Be(company.Rut);
        companySaved.LogoPath.Should().Be(company.LogoPath);
    }

    [TestMethod]
    public void GetAllCompanies_WhenCalled_ShouldReturnAllCompanies()
    {
        // Arrange
        var role = new Role("CompanyOwner") { Id = Role.CompanyOwner };
        var owner1 = new User("Dummy", "Dummy",
            "email@email.com", "password", role);

        var owner2 = new User("Dummy2", "Dummy2",
            "email@dummy.com", "password", role);

        var company1 = new Company("TestCompany",
            owner1, "TestPath", 1234, _modelValidator.Object);

        var company2 = new Company("TestCompany2",
            owner2, "TestPath2", 12345, _modelValidator.Object);

        var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.Companies.Add(company1);
        otherContext.Companies.Add(company2);
        otherContext.SaveChanges();

        // Act
        var companies = _companyRepository.GetAllCompanies();

        // Assert
        companies.Should().HaveCount(2);

        var companySaved1 = companies.FirstOrDefault(c => c.Id == company1.Id);
        companySaved1!.Name.Should().Be(company1.Name);
        companySaved1.Owner.Id.Should().Be(owner1.Id);
        companySaved1.Rut.Should().Be(company1.Rut);
        companySaved1.LogoPath.Should().Be(company1.LogoPath);

        var companySaved2 = companies.FirstOrDefault(c => c.Id == company2.Id);
        companySaved2!.Name.Should().Be(company2.Name);
        companySaved2.Owner.Id.Should().Be(owner2.Id);
        companySaved2.Rut.Should().Be(company2.Rut);
        companySaved2.LogoPath.Should().Be(company2.LogoPath);
    }

    [TestMethod]
    public void UpdateCompany_WhenCalled_ShouldUpdateCompany()
    {
        // Arrange
        var role = new Role("CompanyOwner") { Id = Role.CompanyOwner };
        var owner = new User("Dummy", "Dummy",
            "email@email.com", "password", role);

        var company = new Company("TestCompany",
            owner, "TestPath", 1234, _modelValidator.Object);

        var deviceType = new DeviceType("Sensor") { Id = DeviceType.WindowSensor };
        var model = new Modelo("TestModel");
        var deviceToAdd = new WindowSensor("TestSensor", model,
            "TestDescription", deviceType, company, []);

        var numberOfOwnedDevices = company.Devices.Count;

        _modelValidator
            .Setup(m => m.EsValido(It.IsAny<Modelo>()))
            .Returns(true);

        var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.Companies.Add(company);
        otherContext.Devices.Add(deviceToAdd);
        otherContext.SaveChanges();

        // Act
        company.AddDevice(deviceToAdd);
        _companyRepository.UpdateCompany(company);

        // Assert
        using var anotherContext = DbContextBuilder.BuildTestDbContext();

        var companySaved = anotherContext.Companies
            .Include(c => c.Devices)
            .FirstOrDefault(c => c.Id == company.Id);

        companySaved!.Devices.Should().HaveCount(1);
        companySaved.Devices.Count.Should().Be(numberOfOwnedDevices + 1);
        companySaved.Devices[0].Name.Should().Be(deviceToAdd.Name);
        companySaved.Devices[0].Model.Value.Should().BeEquivalentTo(deviceToAdd.Model.Value);
        companySaved.Devices[0].Description.Should().Be(deviceToAdd.Description);
    }
}
