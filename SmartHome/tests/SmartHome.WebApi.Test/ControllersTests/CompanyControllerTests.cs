using Microsoft.AspNetCore.Mvc;
using ModeloValidador.Abstracciones;
using Moq;
using SmartHome.BusinessLogic.Companies;
using SmartHome.BusinessLogic.Companies.DTOs;
using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.BusinessLogic.Utility;
using SmartHome.BusinessLogic.Utility.Exceptions;
using SmartHome.WebApi.Controllers;

namespace SmartHome.WebApi.Test.ControllersTests;

[TestClass]
public class CompanyControllerTests
{
    private Mock<ICompanyService> _companyService = null!;
    private CompanyController _controller = null!;
    private Mock<IModeloValidador> _modelValidator = null!;

    [TestInitialize]
    public void Setup()
    {
        _companyService = new Mock<ICompanyService>(MockBehavior.Strict);
        _controller = new CompanyController(_companyService.Object);

        _modelValidator = new Mock<IModeloValidador>(MockBehavior.Strict);
    }

    [TestMethod]
    public void CreateCompany_Ok_WhenValidTokenAndDataAreProvided()
    {
        // Arrange
        var newCompany = new CreateCompanyArgs("Test Company", "logo_path",
            123456789, "ModelValidatorImplementationName");
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCompany, Name = "CreateCompany" });
        loggedUser.IsIncomplete = true;

        _companyService.Setup(i => i.CreateCompany(token, newCompany));

        // Act
        var result = _controller.CreateCompany(token, newCompany);

        // Assert
        Assert.IsInstanceOfType(result, typeof(OkResult));
        _companyService.VerifyAll();
    }

    [TestMethod]
    public void CreateCompany_Fail_CompanyNameRequired_WhenValidTokenIsProvidedAndNotCompanyData()
    {
        // Arrange
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCompany, Name = "CreateCompany" });
        loggedUser.IsIncomplete = true;

        // Act
        var result = _controller.CreateCompany(token, null!) as BadRequestObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual("Company data is required.", result.Value);
    }

    [TestMethod]
    public void CreateCompany_ShouldReturnUnauthorized_WhenInvalidTokenIsProvided()
    {
        // Arrange
        var newCompany = new CreateCompanyArgs("Test Company", "logo_path",
            123456789, "ModelValidatorImplementationName");
        var invalidToken = string.Empty;

        // Act
        var result = _controller.CreateCompany(invalidToken, newCompany) as BadRequestObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual("Token is required.", result.Value);
    }

    [TestMethod]
    public void CreateCompany_ShouldReturnBadRequest_WhenUserAlreadyOwnsCompany()
    {
        // Arrange
        var newCompany = new CreateCompanyArgs("Test Company", "logo_path", 123456789,
            "ModelValidatorImplementationName");
        var token = "valid_token";
        var loggedUser =
            new User("Juan", "Perez", "email@email.com", "password", new Role("CompanyOwner")) { IsIncomplete = false };
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCompany, Name = "CreateCompany" });

        _companyService.Setup(i => i.CreateCompany(token, newCompany));

        try
        {
            // Act
            var result = _controller.CreateCompany(token, newCompany);
        }
        catch (InvalidOperationException err)
        {
            // Assert
            Assert.AreEqual("You already own a company", err.Message);
        }

        _companyService.VerifyAll();
    }

    [TestMethod]
    public void CreateCompany_ShouldReturnForbidden_WhenUserLacksPermission()
    {
        // Arrange
        var newCompany = new CreateCompanyArgs("Test Company", "logo_path", 123456789,
            "ModelValidatorImplementationName");
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez", "email@email.com", "password", new Role("CompanyOwner"));

        _companyService.Setup(i => i.CreateCompany(token, newCompany));

        try
        {
            // Act
            var result = _controller.CreateCompany(token, newCompany);
        }
        catch (PermissionDeniedException err)
        {
            // Assert
            Assert.AreEqual("You do not have permission to create a company", err.Message);
        }

        _companyService.VerifyAll();
    }

    [TestMethod]
    public void GetPaginatedCompanies_ShouldReturnPaginatedListOfCompanies_WhenValidTokenAndCompaniesExist()
    {
        // Arrange
        var paginatedArgs = new PaginatedCompaniesArgs(1, 10);

        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez", "email@email.com", "password", new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.ViewAllCompanies, Name = "ViewAllCompanies" });
        var company1 = new Company("Company 1", loggedUser,
            "logo_path", 1234, _modelValidator.Object);
        var company2 = new Company("Company 2", loggedUser,
            "logo_path", 4321, _modelValidator.Object);

        var companyDto1 = new CompanyListingDto(company1);
        var companyDto2 = new CompanyListingDto(company2);
        var expectedReturn = new PaginatedResult<CompanyListingDto>
        {
            TotalRecords = 2,
            PageNumber = 1,
            PageSize = 10,
            Records = [companyDto1, companyDto2],
            TotalPages = 1
        };

        _companyService.Setup(i => i.GetPaginatedCompanies(token, paginatedArgs))
            .Returns(expectedReturn);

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
        var company1 = new Company("Company 1", loggedUser,
            "logo_path", 1234, _modelValidator.Object);
        var company2 = new Company("Company 2", loggedUser,
            "logo_path", 4321, _modelValidator.Object);

        var companyDto1 = new CompanyListingDto(company1);
        var companyDto2 = new CompanyListingDto(company2);
        var expectedReturn = new PaginatedResult<CompanyListingDto>
        {
            TotalRecords = 1,
            PageNumber = 1,
            PageSize = 1,
            Records = [companyDto1],
            TotalPages = 2
        };

        _companyService.Setup(i => i.GetPaginatedCompanies(token, paginatedArgs))
            .Returns(expectedReturn);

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
    public void GetPaginatedCompanies_ShouldReturnErrorUnauthorized_WhenInvalidToke()
    {
        // Arrange
        var paginatedArgs = new PaginatedCompaniesArgs(1, 1);

        var token = string.Empty;
        var loggedUser = new User("Juan", "Perez", "email@email.com", "password", new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.ViewAllCompanies, Name = "ViewAllCompanies" });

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

        _companyService.Setup(i => i.GetPaginatedCompanies(token, paginatedArgs))
            .Returns(new PaginatedResult<CompanyListingDto> { TotalRecords = 0 });

        // Act
        var result = _controller.GetPaginatedCompanies(token, paginatedArgs) as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        var returnedCompanies = result.Value as PaginatedResult<CompanyListingDto>;
        Assert.AreEqual(0, returnedCompanies!.TotalRecords);
    }

    [TestMethod]
    public void GetModelValidators_ShouldReturnListOfModelValidators_WhenModelValidatorsExist()
    {
        // Arrange
        var modelValidators = new List<string> { "ModelValidator1", "ModelValidator2" };
        var expectedReturn = new ModelValidatorListDto(modelValidators);

        _companyService.Setup(i => i.GetModelValidators()).Returns(expectedReturn);

        // Act
        var result = _controller.GetModelValidators() as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        var returnedModelValidators = result.Value as ModelValidatorListDto;
        var returnedModelValidatorsList = returnedModelValidators!.ModelValidators;
        Assert.IsNotNull(returnedModelValidators);
        Assert.AreEqual(2, returnedModelValidatorsList.Count);
        Assert.AreEqual("ModelValidator1", returnedModelValidatorsList.First());
        Assert.AreEqual("ModelValidator2", returnedModelValidatorsList.Last());
    }
}
