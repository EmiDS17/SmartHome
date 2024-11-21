using System.Security.Authentication;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.BusinessLogic.Homes.Entities;
using SmartHome.BusinessLogic.Sessions.DTOs;
using SmartHome.BusinessLogic.Users.DTOs;
using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.BusinessLogic.Users.Services;
using SmartHome.BusinessLogic.Utility;
using SmartHome.BusinessLogic.Utility.Exceptions;
using SmartHome.WebApi.Controllers;

namespace SmartHome.WebApi.Test.ControllersTests;

[TestClass]
public class UserControllerTests
{
    private Mock<IUserService> _userService = null!;
    private UserController _userController = null!;

    [TestInitialize]
    public void Setup()
    {
        _userService = new Mock<IUserService>(MockBehavior.Strict);
        _userController = new UserController(_userService.Object);
    }

    [TestMethod]
    public void RegisterAsHomeOwner_WhenCalled_ReturnsOk()
    {
        // Arrange
        var userArgs = new CreateUserArgs("Juan", "Perez", "juan@test.com", "1234");
        _userService.Setup(i => i.RegisterAsHomeOwner(userArgs));

        // Act
        var result = _userController.RegisterAsHomeOwner(userArgs);

        // Assert
        Assert.IsInstanceOfType(result, typeof(OkResult));
    }

    [TestMethod]
    public void RegisterAsHomeOwner_WhenCalledAndUserAlreadyExist_ReturnsFail()
    {
        // Arrange
        var userArgs = new CreateUserArgs("Juan", "Perez", "juan@test.com", "1234");
        _userService.Setup(i => i.RegisterAsHomeOwner(userArgs))
            .Throws(new ArgumentException("A user with this email already exists"));

        try
        {
            // Act
            var result = _userController.RegisterAsHomeOwner(userArgs);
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
        var generatedToken = Guid.NewGuid().ToString();
        var user = new User("Juan", "Perez", "juan@test.com", "1234", new Role("HomeOwner"));

        var loginResponse = new LoginResponse(generatedToken, user.Role.Name!);

        _userService.Setup(i => i.LogInAsHomeOwner(user.Email!, user.Password!))
            .Returns(loginResponse);

        var loginRequest = new LoginRequest(user.Email!, user.Password!);

        // Act
        var result = _userController.LogInAsHomeOwner(loginRequest) as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.IsNotNull(result.Value);
        Assert.AreEqual(result.Value, loginResponse);
    }

    [TestMethod]
    public void LoginAsHomeOwner_WhenInvalidUser_ReturnsFail()
    {
        // Arrange
        var nonRegisteredEmail = "test@nonRegisteredEmail.com";
        var invalidPassword = "test-password";
        _userService.Setup(i => i.LogInAsHomeOwner(nonRegisteredEmail, invalidPassword))
            .Throws(new AuthenticationException("Invalid email or password"));

        var loginRequest = new LoginRequest(nonRegisteredEmail, invalidPassword);

        try
        {
            // Act
            _ = _userController.LogInAsHomeOwner(loginRequest) as OkObjectResult;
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

        var userArgs = new CreateAdminOrCompOwnerArgs("Pedro", "Perez", "pedro@test.com", "1234", false);

        _userService.Setup(i => i.CreateAdminAccount(token, userArgs));

        // Act
        var result = _userController.CreateAdminAccount(token, userArgs);

        // Assert
        Assert.IsInstanceOfType(result, typeof(OkResult));
    }

    [TestMethod]
    public void CreateAdminAccount_WhenCalledWithoutPermit_ReturnsFail()
    {
        // Arrange
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        loggedUser.IsIncomplete = false;

        var userArgs = new CreateAdminOrCompOwnerArgs("Pedro", "Perez", "pedro@test.com",
            "1234", false);
        _userService.Setup(i => i.CreateAdminAccount(token, userArgs));

        try
        {
            // Act
            var result = _userController.CreateAdminAccount(token, userArgs);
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

        var userArgs = new CreateAdminOrCompOwnerArgs("Pedro", "Perez",
            "pedro@test.com", "1234", false);

        _userService.Setup(i => i.CreateCompanyOwnerAccount(token, userArgs));

        // Act
        var result = _userController.CreateCompanyOwnerAccount(token, userArgs);

        // Assert
        Assert.IsInstanceOfType(result, typeof(OkResult));
    }

    [TestMethod]
    public void CreateCompanyOwnerAccount_WhenCalledWithoutPermit_ReturnsFail()
    {
        // Arrange
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        loggedUser.IsIncomplete = false;

        var userArgs = new CreateAdminOrCompOwnerArgs("Pedro", "Perez",
            "pedro@test.com", "1234", false);
        _userService.Setup(i => i.CreateCompanyOwnerAccount(token, userArgs));

        try
        {
            // Act
            var result = _userController.CreateCompanyOwnerAccount(token, userArgs);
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

        var userDto1 = new UserListingDto(user1);
        var userDto2 = new UserListingDto(user2);
        List<UserListingDto> records = [userDto1, userDto2];
        var paginatedReturn = new PaginatedResult<UserListingDto>
        {
            PageNumber = paginatedArgs.PageNumber,
            PageSize = paginatedArgs.PageSize,
            Records = records,
            TotalPages = 1,
            TotalRecords = 2
        };

        _userService.Setup(i => i.GetPaginatedAccounts(token, paginatedArgs))
            .Returns(paginatedReturn);

        // Act
        var result = _userController.GetPaginatedAccounts(token, paginatedArgs) as OkObjectResult;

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

        var userDto1 = new UserListingDto(user1);
        var userDto2 = new UserListingDto(user2);
        List<UserListingDto> records = [userDto1, userDto2];
        var paginatedReturn = new PaginatedResult<UserListingDto>
        {
            PageNumber = paginatedArgs.PageNumber,
            PageSize = paginatedArgs.PageSize,
            Records = records,
            TotalPages = 2,
            TotalRecords = 1
        };

        _userService.Setup(i => i.GetPaginatedAccounts(token, paginatedArgs))
            .Returns(paginatedReturn);

        // Act
        var result = _userController.GetPaginatedAccounts(token, paginatedArgs) as OkObjectResult;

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

        var paginatedReturn = new PaginatedResult<UserListingDto>
        {
            PageNumber = paginatedArgs.PageNumber,
            PageSize = paginatedArgs.PageSize,
            Records = [],
            TotalPages = 0,
            TotalRecords = 0
        };

        _userService.Setup(i => i.GetPaginatedAccounts(token, paginatedArgs))
            .Returns(paginatedReturn);

        // Act
        var result = _userController.GetPaginatedAccounts(token, paginatedArgs) as OkObjectResult;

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

        var testEmail = "test@email.com";
        _userService.Setup(i => i.DeleteAdminAccount(token, testEmail));

        // Act
        var result = _userController.DeleteAdminAccount(token, testEmail) as OkResult;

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
        var testEmail = "test@email.com";
        _userService.Setup(i => i.DeleteAdminAccount(token, testEmail));

        try
        {
            // Act
            var result = _userController.DeleteAdminAccount(token, testEmail) as OkResult;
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

        var testEmail = "test@email.com";
        _userService.Setup(i => i.DeleteAdminAccount(token, testEmail));

        // Act
        try
        {
            var result = _userController.DeleteAdminAccount(token, testEmail) as OkResult;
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
        var testEmail = "test@email.com";
        _userService.Setup(i => i.DeleteAdminAccount(token, testEmail));

        // Act
        try
        {
            var result = _userController.DeleteAdminAccount(token, testEmail) as OkResult;
        }
        catch (ArgumentException err)
        {
            // Assert
            Assert.AreEqual("This user is not an admin", err.Message);
        }
    }

    [TestMethod]
    public void GetNotifications_WhenCalled_ReturnsOk()
    {
        // Arrange
        var token = "valid_token";
        var notifications = new List<NotificationDTO>
        {
            new NotificationDTO(new Notification(new Home(), NotificationTypes.Close, new AssociatedDevice())),
            new NotificationDTO(new Notification(new Home(), NotificationTypes.Close, new AssociatedDevice()))
        };
        var filterParams = new NotificationFilterParams();

        _userService.Setup(i => i.GetNotifications(token, filterParams)).Returns(notifications);

        // Act
        var result = _userController.GetNotifications(token, new NotificationFilterParams()) as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.IsNotNull(result.Value);
        var returnedNotifications = result.Value as List<NotificationDTO>;
        Assert.IsNotNull(returnedNotifications);
        Assert.AreEqual(2, returnedNotifications.Count);
    }

    [TestMethod]
    public void MarkNotificationAsRead_WhenCalled_ReturnsOk()
    {
        // Arrange
        var token = "valid_token";
        var notificationId = Guid.NewGuid().ToString();
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        var notification = new Notification(new Home(), NotificationTypes.MovementDetected,
            new AssociatedDevice(Guid.NewGuid(), Guid.NewGuid(), "alias", new Camera()));
        user.Notifications.Add(notification);
        _userService.Setup(i => i.MarkNotificationAsRead(token, notificationId));

        // Act
        var result = _userController.MarkNotificationAsRead(token, notificationId) as OkResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.IsInstanceOfType(result, typeof(OkResult));
    }
}
