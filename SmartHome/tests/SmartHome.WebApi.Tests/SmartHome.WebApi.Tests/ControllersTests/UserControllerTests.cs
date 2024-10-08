using System.Linq.Expressions;
using System.Security.Authentication;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SmartHome.BusinessLogic.Sessions;
using SmartHome.BusinessLogic.Users.DTOs;
using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.BusinessLogic.Users.Repositories;
using SmartHome.BusinessLogic.Users.Services;
using SmartHome.BusinessLogic.Utility;
using SmartHome.BusinessLogic.Utility.Exceptions;
using SmartHome.WebApi.Controllers;

namespace SmartHome.WebApi.Tests.ControllersTests;

[TestClass]
public class UserControllerTests
{
    private UserService _userService = null!;
    private UserController _controller = null!;
    private Mock<IRoleRepository> _roleRepositoryMock = null!;
    private Mock<ISessionRepository> _sessionRepositoryMock = null!;
    private Mock<IUserRepository> _userRepositoryMock = null!;

    [TestInitialize]
    public void Setup()
    {
        _roleRepositoryMock = new Mock<IRoleRepository>();
        _sessionRepositoryMock = new Mock<ISessionRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _userService = new UserService(_userRepositoryMock.Object, _sessionRepositoryMock.Object, _roleRepositoryMock.Object);

        _controller = new UserController(_userService);
    }

    [TestMethod]
    public void RegisterAsHomeOwner_WhenCalled_ReturnsOk()
    {
        // Arrange
        var userArgs = new CreateUserArgs("Juan", "Perez", "juan@test.com", "1234");
        _roleRepositoryMock.Setup(r => r.GetRoleById(Role.HomeOwner)).Returns(new Role("HomeOwner"));

        // Act
        var result = _controller.RegisterAsHomeOwner(userArgs);

        // Assert
        Assert.IsInstanceOfType(result, typeof(OkResult));
    }

    [TestMethod]
    public void RegisterAsHomeOwner_WhenCalledAndUserAlreadyExist_ReturnsFail()
    {
        // Arrange
        var userArgs = new CreateUserArgs("Juan", "Perez", "juan@test.com", "1234");
        _userRepositoryMock.Setup(u => u.Exists(i => i.Email == userArgs.Email)).Returns(true);
        _roleRepositoryMock.Setup(r => r.GetRoleById(Role.HomeOwner)).Returns(new Role("HomeOwner"));

        try
        {
            // Act
            var result = _controller.RegisterAsHomeOwner(userArgs);
        }
        catch (ArgumentException err)
        {
            // Assert
            Assert.AreEqual("A user with this email already exists", err.Message);
        }
    }

    [TestMethod]
    public void LoginAsHomeOwner_WhenCalled_ReturnsOk()
    {
        // Arrange
        var user = new User("Juan", "Perez", "juan@test.com", "1234", new Role("HomeOwner"));
        _userRepositoryMock.Setup(u => u.GetUserBy(It.IsAny<Expression<Func<User, bool>>>())).Returns(user);

        // Act
        var result = _controller.LogInAsHomeOwner("juan@test.com", "1234") as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.IsNotNull(result.Value);
    }

    [TestMethod]
    public void LoginAsHomeOwner_WhenInvalidUser_ReturnsFail()
    {
        // Arrange
        _userRepositoryMock.Setup(u => u.GetUserBy(It.IsAny<Expression<Func<User, bool>>>())).Returns((User?)null);

        try
        {
            // Act
            var result = _controller.LogInAsHomeOwner("juan@test.", "1234") as OkObjectResult;
        }
        catch (AuthenticationException err)
        {
            // Assert
            Assert.AreEqual("Invalid email or password", err.Message);
        }
    }

    [TestMethod]
    public void CreateAdminAccount_WhenCalled_ReturnsOk()
    {
        // Arrange
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateAdmin, Name = "CreateAdmin" });
        loggedUser.IsIncomplete = false;

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _roleRepositoryMock.Setup(r => r.GetRoleById(Role.Admin)).Returns(new Role("Admin"));

        var userArgs = new CreateUserArgs("Pedro", "Perez", "pedro@test.com", "1234");

        // Act
        var result = _controller.CreateAdminAccount(token, userArgs);

        // Assert
        Assert.IsInstanceOfType(result, typeof(OkResult));
    }

    [TestMethod]
    public void CreateAdminAccount_WhenCalledwithoutPermit_ReturnsFail()
    {
        // Arrange
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        loggedUser.IsIncomplete = false;

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _roleRepositoryMock.Setup(r => r.GetRoleById(Role.Admin)).Returns(new Role("Admin"));

        var userArgs = new CreateUserArgs("Pedro", "Perez", "pedro@test.com", "1234");

        try
        {
            // Act
            var result = _controller.CreateAdminAccount(token, userArgs);
        }
        catch (PermissionDeniedException ex)
        {
            // Assert
            Assert.AreEqual("You do not have permission to register an admin user", ex.Message);
        }
    }

    [TestMethod]
    public void CreateCompanyOwnerAccount_WhenCalled_ReturnsOk()
    {
        // Arrange
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCompanyOwner, Name = "CreateCompanyOwner" });
        loggedUser.IsIncomplete = false;

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _roleRepositoryMock.Setup(r => r.GetRoleById(Role.CompanyOwner)).Returns(new Role("CompanyOwner"));

        var userArgs = new CreateUserArgs("Pedro", "Perez", "pedro@test.com", "1234");

        // Act
        var result = _controller.CreateCompanyOwnerAccount(token, userArgs);

        // Assert
        Assert.IsInstanceOfType(result, typeof(OkResult));
    }

    [TestMethod]
    public void CreateCompanyOwnerAccount_WhenCalledwithoutPermit_ReturnsFail()
    {
        // Arrange
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        loggedUser.IsIncomplete = false;

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _roleRepositoryMock.Setup(r => r.GetRoleById(Role.CompanyOwner)).Returns(new Role("CompanyOwner"));

        var userArgs = new CreateUserArgs("Pedro", "Perez", "pedro@test.com", "1234");

        try
        {
            // Act
            var result = _controller.CreateCompanyOwnerAccount(token, userArgs);
        }
        catch (PermissionDeniedException ex)
        {
            // Assert
            Assert.AreEqual("You do not have permission to register a company owner", ex.Message);
        }
    }

    [TestMethod]
    public void GetPaginatedAccounts_ShouldReturnPaginatedListOfAccounts_WhenValidTokenAndAccountsExist()
    {
        // Arrange
        var paginatedArgs = new PaginatedAccountsArgs(1, 20);

        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez", "email@email.com", "password", new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.ViewAllAccounts, Name = "ViewAllAccounts" });
        var user1 = new User("Pedro", "Perez", "d@email.com", "password", new Role("CompanyOwner"));
        var user2 = new User("Ramon", "Perez", "ra@email.com", "password", new Role("CompanyOwner"));
        var users = new List<User>
        {
            user1, user2
        };

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _userRepositoryMock
            .Setup(repo => repo.GetAllUsers())
            .Returns(users);

        // Act
        var result = _controller.GetPaginatedAccounts(token, paginatedArgs) as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        var returnedAccounts = result.Value as PaginatedResult<UserListingDto>;
        Assert.IsNotNull(returnedAccounts);
        Assert.AreEqual(2, returnedAccounts.TotalRecords);
        Assert.AreEqual(1, returnedAccounts.TotalPages);
        Assert.AreEqual("Pedro", returnedAccounts.Records.First().FirstName);
        Assert.AreEqual("Ramon", returnedAccounts.Records.Last().FirstName);
    }

    [TestMethod]
    public void GetPaginatedAccounts_ShouldReturnPaginatedListOfAccountsInTwoPages_WhenValidTokenAndAccountsExist()
    {
        // Arrange
        var paginatedArgs = new PaginatedAccountsArgs(1, 1);

        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez", "email@email.com", "password", new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.ViewAllAccounts, Name = "ViewAllAccounts" });
        var user1 = new User("Pedro", "Perez", "d@email.com", "password", new Role("CompanyOwner"));
        var user2 = new User("Ramon", "Perez", "ra@email.com", "password", new Role("CompanyOwner"));
        var users = new List<User>
        {
            user1, user2
        };

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _userRepositoryMock
            .Setup(repo => repo.GetAllUsers())
            .Returns(users);

        // Act
        var result = _controller.GetPaginatedAccounts(token, paginatedArgs) as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        var returnedAccounts = result.Value as PaginatedResult<UserListingDto>;
        Assert.IsNotNull(returnedAccounts);
        Assert.AreEqual(1, returnedAccounts.TotalRecords);
        Assert.AreEqual(2, returnedAccounts.TotalPages);
        Assert.AreEqual("Pedro", returnedAccounts.Records.First().FirstName);
    }

    [TestMethod]
    public void GetPaginatedAccounts_ShouldReturnEmptyList_WhenNoAccountsExist()
    {
        // Arrange
        var paginatedArgs = new PaginatedAccountsArgs(1, 2);

        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez", "email@email.com", "password", new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.ViewAllAccounts, Name = "ViewAllAccounts" });

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _userRepositoryMock
            .Setup(repo => repo.GetAllUsers())
            .Returns([]);

        // Act
        var result = _controller.GetPaginatedAccounts(token, paginatedArgs) as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        var returnedCompanies = result.Value as PaginatedResult<UserListingDto>;
        Assert.AreEqual(0, returnedCompanies.TotalRecords);
    }

    [TestMethod]
    public void DeleteAdminAccount_WhenCalled_ReturnsOk()
    {
        // Arrange
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez",
            "juan@test.com", "1234", new Role("Admin"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.DeleteAdmin, Name = "DeleteAdmin" });
        loggedUser.IsIncomplete = false;

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        var user = new User("Pedro", "Ramirez", "pedro@test.com", "4321", new Role("Admin") { Id = Role.Admin });

        _userRepositoryMock.Setup(r => r.GetUserBy(It.IsAny<Expression<Func<User, bool>>>())).Returns(user);

        _userRepositoryMock
            .Setup(i => i.Exists(u => u.Email == user.Email))
            .Returns(true);

        // Act
        var result = _controller.DeleteAdminAccount(token, "pedro@test.com") as OkResult;

        // Assert
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public void DeleteAdminAccount_WhenCalledWithoutPermission_ReturnsFail()
    {
        // Arrange
        var token = "valid_token";
        var loggedUser = new User(
            "Juan", "Perez",
            "juan@test.com", "1234", new Role("Admin"));
        loggedUser.IsIncomplete = false;

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        var user = new User("Pedro", "Ramirez", "pedro@test.com", "4321", new Role("Admin") { Id = Role.Admin });

        _userRepositoryMock.Setup(r => r.GetUserBy(It.IsAny<Expression<Func<User, bool>>>())).Returns(user);

        _userRepositoryMock
            .Setup(i => i.Exists(u => u.Email == user.Email))
            .Returns(true);

        try
        {
            // Act
            var result = _controller.DeleteAdminAccount(token, "pedro@test.com") as OkResult;
        }
        catch (PermissionDeniedException err)
        {
            // Assert
            Assert.AreEqual("You do not have permission to delete an admin account", err.Message);
        }
    }

    [TestMethod]
    public void DeleteAdminAccount_WhenCalledWithInvalidEmail_ReturnsFail()
    {
        // Arrange
        var token = "valid_token";
        var loggedUser = new User(
            "Juan", "Perez",
            "juan@test.com", "1234", new Role("Admin"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.DeleteAdmin, Name = "DeleteAdmin" });
        loggedUser.IsIncomplete = false;

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        var user = new User("Pedro", "Ramirez", "pedro@test.com", "4321", new Role("Admin") { Id = Role.Admin });

        _userRepositoryMock.Setup(r => r.GetUserBy(It.IsAny<Expression<Func<User, bool>>>())).Returns(user);

        _userRepositoryMock
            .Setup(i => i.Exists(u => u.Email == user.Email))
            .Returns(false);

        // Act
        try
        {
            var result = _controller.DeleteAdminAccount(token, "jua@jua.com") as OkResult;
        }
        catch (ArgumentException err)
        {
            // Assert
            Assert.AreEqual("User not found", err.Message);
        }
    }

    [TestMethod]
    public void DeleteAdminAccount_WhenCalledWithInvalidRole_ReturnsFail()
    {
        // Arrange
        var token = "valid_token";
        var loggedUser = new User(
            "Juan", "Perez",
            "juan@test.com", "1234", new Role("Admin"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.DeleteAdmin, Name = "DeleteAdmin" });
        loggedUser.IsIncomplete = false;

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        var user = new User("Pedro", "Ramirez", "pedro@test.com", "4321", new Role("CompanyOwner"));

        _userRepositoryMock.Setup(r => r.GetUserBy(It.IsAny<Expression<Func<User, bool>>>())).Returns(user);

        _userRepositoryMock
            .Setup(i => i.Exists(u => u.Email == user.Email))
            .Returns(true);

        // Act
        try
        {
            var result = _controller.DeleteAdminAccount(token, "pedro@test.com") as OkResult;
        }
        catch (ArgumentException err)
        {
            // Assert
            Assert.AreEqual("This user is not an admin", err.Message);
        }
    }
}
