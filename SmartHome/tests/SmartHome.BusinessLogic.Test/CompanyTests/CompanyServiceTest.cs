using System.Security.Authentication;
using FluentAssertions;
using ModeloValidador.Abstracciones;
using Moq;
using SmartHome.BusinessLogic.Companies;
using SmartHome.BusinessLogic.Companies.DTOs;
using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Sessions;
using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.BusinessLogic.Users.Repositories;
using SmartHome.BusinessLogic.Utility.AssemblyLoaders;
using SmartHome.BusinessLogic.Utility.Exceptions;

namespace SmartHome.BusinessLogic.Test.CompanyTests;

[TestClass]
public class CompanyServiceTest
{
    private Mock<ICompanyRepository> _companyRepositoryMock = null!;
    private Mock<ISessionRepository> _sessionRepositoryMock = null!;
    private Mock<IUserRepository> _userRepositoryMock = null!;
    private Mock<IAssemblyLoader<IModeloValidador>> _assemblyLoaderMock = null!;
    private CompanyService _companyService = null!;

    private Mock<IModeloValidador> _modelValidatorMock = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _companyRepositoryMock = new Mock<ICompanyRepository>(MockBehavior.Strict);
        _sessionRepositoryMock = new Mock<ISessionRepository>(MockBehavior.Strict);
        _userRepositoryMock = new Mock<IUserRepository>(MockBehavior.Strict);
        _assemblyLoaderMock = new Mock<IAssemblyLoader<IModeloValidador>>(MockBehavior.Strict);
        _companyService = new CompanyService(_companyRepositoryMock.Object, _sessionRepositoryMock.Object,
            _userRepositoryMock.Object, _assemblyLoaderMock.Object);

        _modelValidatorMock = new Mock<IModeloValidador>(MockBehavior.Strict);
    }

    #region error cases

    [TestMethod]
    public void CreateCompany_WithoutPermission_ShouldThrowException()
    {
        // Arrange
        var token = "token";
        var companyArgs = new CreateCompanyArgs("Company1", "path", 1000, "ModelValidator1");
        var loggedUser = new User("John", "Doe",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session("token", loggedUser));

        // Act
        var act = () => _companyService.CreateCompany(token, companyArgs);

        // Assert
        act.Should().Throw<PermissionDeniedException>()
            .WithMessage("You do not have permission to create a company");
        _sessionRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void CreateCompany_WithNonIncompleteAccount_ShouldThrowException()
    {
        // Arrange
        var token = "token";
        var companyArgs = new CreateCompanyArgs("Company1", "path", 1000, "ModelValidator1");
        var loggedUser = new User("John", "Doe",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCompany, Name = "CreateCompany" });
        loggedUser.IsIncomplete = false;

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session("token", loggedUser));

        // Act
        var act = () => _companyService.CreateCompany(token, companyArgs);

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("You already own a company");
        _sessionRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void GetPaginatedCompanies_WithoutPermission_ShouldThrowException()
    {
        // Arrange
        var token = "token";
        var paginatedArgs = new PaginatedCompaniesArgs(1, 10);
        var loggedUser = new User("John", "Doe",
            "email@email.com",
            "password",
            new Role("NonAdmin"));

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        // Act
        var act = () => _companyService.GetPaginatedCompanies(token, paginatedArgs);

        // Assert
        act.Should().Throw<PermissionDeniedException>()
            .WithMessage("You do not have permission to view all companies");
        _sessionRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void CreateCompany_WithSessionNotFound_ShouldThrowException()
    {
        // Arrange
        var token = "token";
        var companyArgs = new CreateCompanyArgs("Company1", "path", 1000, "ModelValidator1");

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns((Session?)null);

        // Act
        var act = () => _companyService.CreateCompany(token, companyArgs);

        // Assert
        act.Should().Throw<AuthenticationException>()
            .WithMessage("Invalid session or token.");
        _sessionRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void GetPaginatedCompanies_WithSessionNotFound_ShouldThrowException()
    {
        // Arrange
        var token = "token";
        var paginatedArgs = new PaginatedCompaniesArgs(1, 10);

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns((Session?)null);

        // Act
        var act = () => _companyService.GetPaginatedCompanies(token, paginatedArgs);

        // Assert
        act.Should().Throw<AuthenticationException>()
            .WithMessage("Invalid session or token.");
        _sessionRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void GetModelValidators_WhenThereAreNoImplementations_ShouldThrowException()
    {
        // Arrange
        _assemblyLoaderMock.Setup(i => i.GetImplementations())
            .Returns([]);

        // Act
        var act = () => _companyService.GetModelValidators();

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("There are no model validators available");
        _assemblyLoaderMock.VerifyAll();
    }

    [TestMethod]
    public void CreateCompany_WhenModelValidatorImplementationIsNotFound_ShouldThrowException()
    {
        // Arrange
        var token = "token";
        var modelValidatorName = "NonExistentModelValidator";
        var companyArgs = new CreateCompanyArgs("Company1", "path", 1000, modelValidatorName);
        var loggedUser = new User("John", "Doe",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCompany, Name = "CreateCompany" });
        loggedUser.IsIncomplete = true;

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _assemblyLoaderMock.Setup(i => i.GetImplementation(modelValidatorName))
            .Returns((IModeloValidador?)null);

        // Act
        var act = () => _companyService.CreateCompany(token, companyArgs);

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Model validator not found");
        _sessionRepositoryMock.VerifyAll();
        _assemblyLoaderMock.VerifyAll();
    }

    #endregion

    #region success cases

    [TestMethod]
    public void CreateCompany_WithPermission_And_IncompleteAccount_ShouldCreateCompany()
    {
        // Arrange
        var token = "token";
        var companyArgs = new CreateCompanyArgs("Company1", "path", 1000, "ModelValidator1");
        var loggedUser = new User("John", "Doe",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCompany, Name = "CreateCompany" });
        loggedUser.IsIncomplete = true;

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _assemblyLoaderMock.Setup(i => i.GetImplementation("ModelValidator1"))
            .Returns(_modelValidatorMock.Object);

        _companyRepositoryMock.Setup(i => i.AddCompany(It.IsAny<Company>()));

        _userRepositoryMock.Setup(i => i.UpdateUser(It.IsAny<User>()));

        // Act
        var act = () => _companyService.CreateCompany(token, companyArgs);

        // Assert
        act.Should().NotThrow();
        loggedUser.OwnedCompany.Should().NotBeNull();
        loggedUser.IsIncomplete.Should().BeFalse();
        loggedUser.OwnedCompany!.Name.Should().Be(companyArgs.CompanyName);
        loggedUser.OwnedCompany!.LogoPath.Should().Be(companyArgs.LogoPath);
        loggedUser.OwnedCompany!.Rut.Should().Be(companyArgs.Rut);
        loggedUser.OwnedCompany!.Owner.Should().Be(loggedUser);
        _sessionRepositoryMock.VerifyAll();
        _companyRepositoryMock.VerifyAll();
        _userRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void GetPaginatedCompanies_WithPermission_ShouldReturnPaginatedCompanies()
    {
        // Arrange
        var token = "token";
        var loggedUser = new User("John", "Doe",
            "email@email.com",
            "password",
            new Role("Admin"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.ViewAllCompanies, Name = "ViewAllCompanies" });

        var companyOwner = new User("Jane", "Doe",
            "email2@email.com",
            "password",
            new Role("CompanyOwner"));

        var company = new Company("Company1", companyOwner, "path",
            1000, _modelValidatorMock.Object);

        var paginatedArgs = new PaginatedCompaniesArgs(1, 10, company.Name, company.Owner.FullName);

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _companyRepositoryMock.Setup(i => i.GetAllCompanies())
            .Returns([company]);

        // Act
        var result =
            _companyService.GetPaginatedCompanies(token, paginatedArgs);

        // Assert
        result.Records.Should().HaveCount(1);
        result.TotalRecords.Should().Be(1);
        result.PageNumber.Should().Be(paginatedArgs.PageNumber);
        result.PageSize.Should().Be(paginatedArgs.PageSize);
        result.TotalPages.Should().Be(1);
        result.Records[0].CompanyName.Should().Be(company.Name);
        result.Records[0].OwnerFullName.Should().Be(company.Owner.FullName);
        result.Records[0].OwnerEmail.Should().Be(company.Owner.Email);
        result.Records[0].Rut.Should().Be(company.Rut);
        _sessionRepositoryMock.VerifyAll();
        _companyRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void GetModelValidators_WhenThereAreImplementations_ShouldReturnModelValidators()
    {
        // Arrange
        _assemblyLoaderMock.Setup(i => i.GetImplementations())
            .Returns(["ModelValidator1", "ModelValidator2"]);

        // Act
        var result = _companyService.GetModelValidators();

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain("ModelValidator1");
        result.Should().Contain("ModelValidator2");
        _assemblyLoaderMock.VerifyAll();
    }

    #endregion
}
