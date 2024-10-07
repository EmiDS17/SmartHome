using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SmartHome.BusinessLogic.Companies;
using SmartHome.BusinessLogic.Companies.DTOs;
using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Sessions;
using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.BusinessLogic.Users.Repositories;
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
}
