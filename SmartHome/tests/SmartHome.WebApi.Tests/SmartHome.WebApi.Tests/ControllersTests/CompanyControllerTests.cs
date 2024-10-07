using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SmartHome.BusinessLogic.Companies;
using SmartHome.BusinessLogic.Companies.DTOs;
using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Sessions;
using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.BusinessLogic.Users.Repositories;
using SmartHome.BusinessLogic.Utility;
using SmartHome.WebApi.Controllers;

namespace SmartHome.WebApi.Tests.ControllersTests;

[TestClass]
public class CompanyControllerTests
{
    private CompanyService? _companyService;
    private CompanyController? _controller;
    private Mock<ICompanyRepository> _companyRepositoryMock = null!;
    private Mock<ISessionRepository> _sessionRepositoryMock = null!;
    private Mock<IUserRepository> _userRepositoryMock = null!;

    [TestInitialize]
    public void Setup()
    {
        _companyRepositoryMock = new Mock<ICompanyRepository>();
        _sessionRepositoryMock = new Mock<ISessionRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _companyService = new CompanyService(_companyRepositoryMock.Object, _sessionRepositoryMock.Object, _userRepositoryMock.Object);

        _controller = new CompanyController(_companyService);
    }

    [TestMethod]
    public void CreateCompany_OK_WhenValidTokenIsProvided()
    {
        // Arrange
        var newCompany = new CreateCompanyArgs("Test Company", "logo_path", 123456789);
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCompany, Name = "CreateCompany" });
        loggedUser.IsIncomplete = true;

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _companyRepositoryMock.Setup(i => i.AddCompany(It.IsAny<Company>()));

        _userRepositoryMock.Setup(i => i.UpdateUser(It.IsAny<User>()));

        // Act
        var result = _controller.CreateCompany(token, newCompany);

        // Assert
        Assert.IsInstanceOfType(result, typeof(OkResult));
    }

    [TestMethod]
    public void CreateCompany_Fail_CompanyNameRequired_WhenValidTokenIsProvidedAndNotCompanyName()
    {
        // Arrange
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCompany, Name = "CreateCompany" });
        loggedUser.IsIncomplete = true;

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _companyRepositoryMock.Setup(i => i.AddCompany(It.IsAny<Company>()));

        _userRepositoryMock.Setup(i => i.UpdateUser(It.IsAny<User>()));

        // Act
        var result = _controller.CreateCompany(token, null) as BadRequestObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual("Company data is required.", result.Value);
    }

    [TestMethod]
    public void CreateCompany_ShouldReturnUnauthorized_WhenInvalidTokenIsProvided()
    {
        // Arrange
        var newCompany = new CreateCompanyArgs("Test Company", "logo_path", 123456789);
        var invalidToken = string.Empty;

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(invalidToken))
            .Returns((Session?)null);

        // Act
        var result = _controller.CreateCompany(invalidToken, newCompany) as BadRequestObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual("Token is required.", result.Value);
    }

    [TestMethod]
    public void CreateCompany_ShouldReturnBadRequest_WhenUserIsIncomplete()
    {
        // Arrange
        var newCompany = new CreateCompanyArgs("Test Company", "logo_path", 123456789);
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez", "email@email.com", "password", new Role("CompanyOwner"))
        {
            IsIncomplete = true
        };

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        try
        {
            // Act
            var result = _controller.CreateCompany(token, newCompany);
        }
        catch(UnauthorizedAccessException err)
        {
            // Assert
            Assert.AreEqual("You do not have permission to create a company", err.Message);
        }
    }

    [TestMethod]
    public void CreateCompany_ShouldReturnForbidden_WhenUserLacksPermission()
    {
        // Arrange
        var newCompany = new CreateCompanyArgs("Test Company", "logo_path", 123456789);
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez", "email@email.com", "password", new Role("CompanyOwner"));

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        try
        {
            // Act
            var result = _controller.CreateCompany(token, newCompany);
        }
        catch (UnauthorizedAccessException err)
        {
            // Assert
            Assert.AreEqual("You do not have permission to create a company", err.Message);
        }
    }

    [TestMethod]
    public void GetPaginatedCompanies_ShouldReturnPaginatedListOfCompanies_WhenValidTokenAndCompaniesExist()
    {
        // Arrange
        var paginatedArgs = new PaginatedCompaniesArgs(1, 10);

        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez", "email@email.com", "password", new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.ViewAllCompanies, Name = "ViewAllCompanies" });
        var company1 = new Company("Company 1", loggedUser, "logo_path", 1234);
        var company2 = new Company("Company 2", loggedUser, "logo_path", 4321);
        var companies = new List<Company>
        {
            company1, company2
        };

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _companyRepositoryMock
            .Setup(repo => repo.GetAllCompanies())
            .Returns(companies);

        // Act
        var result = _controller.GetPaginatedCompanies(token, paginatedArgs) as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        var returnedCompanies = result.Value as PaginatedResult<CompanyListingDto>;
        Assert.IsNotNull(returnedCompanies);
        Assert.AreEqual(2, returnedCompanies.TotalRecords);
        Assert.AreEqual(1, returnedCompanies.TotalPages);
        Assert.AreEqual("Company 1", returnedCompanies.Records.First().CompanyName);
        Assert.AreEqual("Company 2", returnedCompanies.Records.Last().CompanyName);
    }

    [TestMethod]
    public void GetPaginatedCompanies_ShouldReturnPaginatedListOfCompaniesInTwoPages_WhenValidTokenAndCompaniesExist()
    {
        // Arrange
        var paginatedArgs = new PaginatedCompaniesArgs(1, 1);

        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez", "email@email.com", "password", new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.ViewAllCompanies, Name = "ViewAllCompanies" });
        var company1 = new Company("Company 1", loggedUser, "logo_path", 1234);
        var company2 = new Company("Company 2", loggedUser, "logo_path", 4321);
        var companies = new List<Company>
        {
            company1, company2
        };

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _companyRepositoryMock
            .Setup(repo => repo.GetAllCompanies())
            .Returns(companies);

        // Act
        var result = _controller.GetPaginatedCompanies(token, paginatedArgs) as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        var returnedCompanies = result.Value as PaginatedResult<CompanyListingDto>;
        Assert.IsNotNull(returnedCompanies);
        Assert.AreEqual(1, returnedCompanies.TotalRecords);
        Assert.AreEqual(2, returnedCompanies.TotalPages);
        Assert.AreEqual("Company 1", returnedCompanies.Records.First().CompanyName);
    }

    [TestMethod]
    public void GetPaginatedCompanies_ShouldReturnErrorUnathorized_WhenInvalidToke()
    {
        // Arrange
        var paginatedArgs = new PaginatedCompaniesArgs(1, 1);

        var token = string.Empty;
        var loggedUser = new User("Juan", "Perez", "email@email.com", "password", new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.ViewAllCompanies, Name = "ViewAllCompanies" });
        var company1 = new Company("Company 1", loggedUser, "logo_path", 1234);
        var company2 = new Company("Company 2", loggedUser, "logo_path", 4321);
        var companies = new List<Company>
        {
            company1, company2
        };

        _companyRepositoryMock
            .Setup(repo => repo.GetAllCompanies())
            .Returns(companies);

        // Act
        var result = _controller.GetPaginatedCompanies(token, paginatedArgs) as UnauthorizedResult;

        // Assert
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public void GetPaginatedCompanies_ShouldReturnEmptyList_WhenNoCompaniesExist()
    {
        // Arrange
        var paginatedArgs = new PaginatedCompaniesArgs(1, 2);

        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez", "email@email.com", "password", new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.ViewAllCompanies, Name = "ViewAllCompanies" });

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _companyRepositoryMock
            .Setup(repo => repo.GetAllCompanies())
            .Returns([]);

        // Act
        var result = _controller.GetPaginatedCompanies(token, paginatedArgs) as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        var returnedCompanies = result.Value as PaginatedResult<CompanyListingDto>;
        Assert.AreEqual(0, returnedCompanies.TotalRecords); // Verificamos que no se devuelvan compañías
    }

}
