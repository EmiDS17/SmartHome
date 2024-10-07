using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using SmartHome.BusinessLogic.Companies;
using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Sessions;
using SmartHome.BusinessLogic.Users.Repositories;
using SmartHome.Persistence;
using SmartHome.WebApi.Controllers;

namespace SmartHome.WebApi.Tests.ControllersTests;

[TestClass]
public class CompanyControllerTests
{
    private CompanyService? _companyService;
    private CompanyController? _companyController;
    private DbContextOptions<SmartHomeDbContext>? _dbContextOptions;
    private Mock<ICompanyRepository>? _mockCompanyRepository;
    private Mock<ISessionRepository>? _mockSessionRepository;
    private Mock<IUserRepository>? _mockUserRepository;

    [TestInitialize]
    public void SetUp()
    {
        _dbContextOptions = new DbContextOptionsBuilder<SmartHomeDbContext>()
            .UseSqlite("DataSource=:memory:")
            .Options;

        var context = new SmartHomeDbContext(_dbContextOptions);
        context.Database.OpenConnection();
        context.Database.EnsureCreated();

        _mockCompanyRepository = new Mock<ICompanyRepository>();
        _mockSessionRepository = new Mock<ISessionRepository>();
        _mockUserRepository = new Mock<IUserRepository>();

        _companyService = new CompanyService(_mockCompanyRepository.Object, _mockSessionRepository.Object, _mockUserRepository.Object);
        _companyController = new CompanyController(_companyService);
    }

    [TestCleanup]
    public void TearDown()
    {
        using var context = new SmartHomeDbContext(_dbContextOptions!);
        context.Database.EnsureDeleted();
    }

    [TestMethod]
    public void CreateCompany_ShouldReturnOk_WhenCompanyIsCreatedSuccessfully()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var company = new Company { Name = "Test Company" };
        _mockCompanyRepository.Setup(repo => repo.AddCompany(It.IsAny<Company>())).Returns(company);

        // Act
        var result = _companyController.CreateCompany(ownerId, company) as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);
        Assert.AreEqual("Company created successfully", result.Value);
    }

    [TestMethod]
    public void CreateCompany_ShouldReturnBadRequest_WhenCompanyCreationFails()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var company = new Company { Name = string.Empty };
        _mockCompanyRepository.Setup(repo => repo.AddCompany(It.IsAny<Company>())).Throws(new Exception("Company name is required"));

        // Act
        var result = _companyController.CreateCompany(ownerId, company) as BadRequestObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(400, result.StatusCode);
        Assert.AreEqual("Company name is required", result.Value);
    }

    [TestMethod]
    public void GetCompany_ShouldReturnOk_WhenCompanyExists()
    {
        // Arrange
        var company = new Company { Name = "Test Company" };
        Guid companyId = company.Id;
        _mockCompanyRepository.Setup(repo => repo.GetCompanyById(companyId)).Returns(company);

        // Act
        var result = _companyController.GetCompany(companyId) as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);
        Assert.AreEqual(company, result.Value);
    }

    [TestMethod]
    public void GetCompany_ShouldReturnNotFound_WhenCompanyDoesNotExist()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        _mockCompanyRepository.Setup(repo => repo.GetCompanyById(companyId)).Returns((Company)null);

        // Act
        var result = _companyController.GetCompany(companyId) as NotFoundObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(404, result.StatusCode);
        Assert.AreEqual("Company not found", result.Value);
    }

    [TestMethod]
    public void GetAllCompanies_ShouldReturnOk_WithListOfCompanies()
    {
        // Arrange
        var companies = new List<Company>
            {
                new Company { Name = "Company 1" },
                new Company { Name = "Company 2" }
            };
        _mockCompanyRepository.Setup(repo => repo.GetAllCompanies()).Returns(companies);

        // Act
        var result = _companyController.GetAllCompanies() as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);
        Assert.AreEqual(companies, result.Value);
    }
}
