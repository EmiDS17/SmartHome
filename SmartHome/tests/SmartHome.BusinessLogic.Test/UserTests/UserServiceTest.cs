using System.Linq.Expressions;
using System.Security.Authentication;
using FluentAssertions;
using Moq;
using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.BusinessLogic.Homes.Entities;
using SmartHome.BusinessLogic.Sessions.DTOs;
using SmartHome.BusinessLogic.Sessions.Entities;
using SmartHome.BusinessLogic.Sessions.Repositories;
using SmartHome.BusinessLogic.Users.DTOs;
using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.BusinessLogic.Users.Repositories;
using SmartHome.BusinessLogic.Users.Services;
using SmartHome.BusinessLogic.Utility.Exceptions;

namespace SmartHome.BusinessLogic.Test.UserTests;

[TestClass]
public class UserServiceTest
{
    private Mock<IUserRepository> _userRepositoryMock = null!;
    private Mock<ISessionRepository> _sessionRepositoryMock = null!;
    private Mock<IRoleRepository> _roleRepositoryMock = null!;
    private UserService _userService = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _userRepositoryMock = new Mock<IUserRepository>(MockBehavior.Strict);
        _sessionRepositoryMock = new Mock<ISessionRepository>(MockBehavior.Strict);
        _roleRepositoryMock = new Mock<IRoleRepository>(MockBehavior.Strict);
        _userService = new UserService(_userRepositoryMock.Object, _sessionRepositoryMock.Object,
            _roleRepositoryMock.Object);
    }

    #region error cases

    [TestMethod]
    public void RegisterAsHomeOwner_WithDuplicatedUser_ShouldThrowException()
    {
        // Arrange
        var userArgs = new CreateUserArgs("John", "Doe",
            "email@email.com", "password");

        _userRepositoryMock
            .Setup(i => i.Exists(u => u.Email == userArgs.Email))
            .Returns(true);

        // Act
        var act = () => _userService.RegisterAsHomeOwner(userArgs);

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("A user with this email already exists");
        _userRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void RegisterAdminUser_WithoutPermission_ShouldThrowException()
    {
        // Arrange
        var loggedUser = new User("John", "Doe",
            "emai@email.com",
            "password",
            new Role("NonAdmin"));

        var userToRegister = new CreateAdminOrCompOwnerArgs("Jane", "Doe",
            "email2@email.com", "password", false);

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session("token", loggedUser));

        // Act
        var act = () => _userService.CreateAdminAccount("token", userToRegister);

        // Assert
        act.Should().Throw<PermissionDeniedException>()
            .WithMessage("You do not have permission to register an admin user");
        _userRepositoryMock.VerifyAll();
        _sessionRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void RegisterCompanyOwner_WithoutPermission_ShouldThrowException()
    {
        // Arrange
        var loggedUser = new User("John", "Doe",
            "email@email.com",
            "password",
            new Role("NonAdmin"));

        var userToRegister = new CreateAdminOrCompOwnerArgs("Jane", "Doe",
            "email@email.com", "password", false);

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session("token", loggedUser));

        // Act
        var act = () => _userService.CreateCompanyOwnerAccount("token", userToRegister);

        // Assert
        act.Should().Throw<PermissionDeniedException>()
            .WithMessage("You do not have permission to register a company owner");
        _userRepositoryMock.VerifyAll();
        _sessionRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void GetAllAccounts_WithoutPermission_ShouldThrowException()
    {
        // Arrange
        var loggedUser = new User("John", "Doe",
            "email@email.com",
            "password",
            new Role("NonAdmin"));

        var paginatedArgs = new PaginatedAccountsArgs(1, 10);

        _sessionRepositoryMock.Setup(i => i.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session("token", loggedUser));

        // Act
        var act = () => _userService.GetPaginatedAccounts("token", paginatedArgs);

        // Assert
        act.Should().Throw<PermissionDeniedException>()
            .WithMessage("You do not have permission to view all accounts");
    }

    [TestMethod]
    public void RegisterAdmin_WithSessionNotFound_ShouldThrowException()
    {
        // Arrange
        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(It.IsAny<string>()))
            .Returns((Session?)null);

        // Act
        var act = () =>
            _userService.CreateAdminAccount("token", new CreateAdminOrCompOwnerArgs(" ", " ", " ", " ", false));

        // Assert
        act.Should().Throw<AuthenticationException>()
            .WithMessage("Invalid session or token.");
        _sessionRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void RegisterCompanyOwner_WithSessionNotFound_ShouldThrowException()
    {
        // Arrange
        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(It.IsAny<string>()))
            .Returns((Session?)null);

        // Act
        var act = () => _userService.CreateCompanyOwnerAccount("token", new CreateAdminOrCompOwnerArgs(" ", " ", " ",
            " ", false));

        // Assert
        act.Should().Throw<AuthenticationException>()
            .WithMessage("Invalid session or token.");
        _sessionRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void GetPaginatedAccounts_WithSessionNotFound_ShouldThrowException()
    {
        // Arrange
        var paginatedArgs = new PaginatedAccountsArgs(1, 10);

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(It.IsAny<string>()))
            .Returns((Session?)null);

        // Act
        var act = () => _userService.GetPaginatedAccounts("token", paginatedArgs);

        // Assert
        act.Should().Throw<AuthenticationException>()
            .WithMessage("Invalid session or token.");
        _sessionRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void LogInAsHomeOwner_WithInvalidCredentials_ShouldThrowException()
    {
        // Arrange
        _userRepositoryMock
            .Setup(i => i.GetUserBy(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns((User?)null);

        // Act
        var act = () => _userService.LogInAsHomeOwner("email", "password");

        // Assert
        act.Should().Throw<AuthenticationException>()
            .WithMessage("Invalid email or password");
        _userRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void DeleteAdminAccount_WithSessionNotFound_ShouldThrowException()
    {
        // Arrange
        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(It.IsAny<string>()))
            .Returns((Session?)null);

        // Act
        var act = () => _userService.DeleteAdminAccount("token", "email");

        // Assert
        act.Should().Throw<AuthenticationException>()
            .WithMessage("Invalid session or token.");
        _sessionRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void DeleteAdminAccount_WithoutPermission_ShouldThrowException()
    {
        // Arrange
        var loggedUser = new User("John", "Doe",
            "email@email.com", "password",
            new Role("NonAdmin"));

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session("token", loggedUser));

        // Act
        var act = () => _userService.DeleteAdminAccount("token", "admin@email.com");

        // Assert
        act.Should().Throw<PermissionDeniedException>()
            .WithMessage("You do not have permission to delete an admin account");
        _sessionRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void DeleteAdminAccount_WithUserNotFound_ShouldThrowException()
    {
        // Arrange
        var loggedUser = new User("John", "Doe",
            "email@email.com", "password",
            new Role("Admin"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.DeleteAdmin, Name = "DeleteAdmin" });

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session("token", loggedUser));

        _userRepositoryMock
            .Setup(i => i.GetUserBy(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns((User?)null);

        // Act
        var act = () => _userService.DeleteAdminAccount("token", "admin@email.com");

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("User not found");
        _sessionRepositoryMock.VerifyAll();
        _userRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void DeleteAdminAccount_WithNonAdminUserFound_ShouldThrowException()
    {
        // Arrange
        var loggedUser = new User("John", "Doe",
            "email@email.com", "password",
            new Role("Admin"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.DeleteAdmin, Name = "DeleteAdmin" });

        var userToDelete = new User("Jane", "Doe",
            "NonAdmin@email.com", "password",
            new Role("NonAdmin"));

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session("token", loggedUser));

        _userRepositoryMock
            .Setup(i => i.GetUserBy(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns(userToDelete);

        // Act
        var act = () => _userService.DeleteAdminAccount("token", userToDelete.Email!);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("This user is not an admin");
    }

    [TestMethod]
    public void GetNotifications_WithInvalidSession_ShouldThrowException()
    {
        // Arrange
        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(It.IsAny<string>()))
            .Returns((Session?)null);

        // Act
        var act = () => _userService.GetNotifications("token", new NotificationFilterParams());

        // Assert
        act.Should().Throw<AuthenticationException>()
            .WithMessage("Invalid session or token.");
        _sessionRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void DeleteAdminAccount_WithAdminAndHomeOwnerRole_ShouldThrowException()
    {
        // Arrange
        var loggedUser = new User("John", "Doe",
            "email@email.com", "password",
            new Role("Admin"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.DeleteAdmin, Name = "DeleteAdmin" });

        var userToDelete = new User("Jane", "Doe",
            "NonAdmin@email.com", "password",
            new Role("AdminAndHomeOwner") { Id = Role.AdminAndHomeOwner });

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session("token", loggedUser));

        _userRepositoryMock
            .Setup(i => i.GetUserBy(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns(userToDelete);

        // Act
        var act = () => _userService.DeleteAdminAccount("token", userToDelete.Email!);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Admins with HomeOwner features cannot be deleted");
    }

    [TestMethod]
    public void DeleteAdminAccount_WhenUserIsSelf_ShouldThrowException()
    {
        // Arrange
        var loggedUser = new User("John", "Doe",
            "email@email.com", "password",
            new Role("Admin") { Id = Role.Admin });
        loggedUser.Role.AddPermission(new Permit { Id = Permit.DeleteAdmin, Name = "DeleteAdmin" });

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session("token", loggedUser));

        _userRepositoryMock
            .Setup(i => i.GetUserBy(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns(loggedUser);

        // Act
        var act = () => _userService.DeleteAdminAccount("token", loggedUser.Email!);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("You cannot delete your own account");
    }

    [TestMethod]
    public void MarkNotificationAsRead_WithInvalidSession_ShouldThrowException()
    {
        // Arrange
        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(It.IsAny<string>()))
            .Returns((Session?)null);

        // Act
        var act = () => _userService.MarkNotificationAsRead("token", "notificationId");

        // Assert
        act.Should().Throw<AuthenticationException>()
            .WithMessage("Invalid session or token.");
        _sessionRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void MarkNotificationAsRead_WithInvalidNotificationId_ShouldThrowException()
    {
        // Arrange
        var loggedUser = new User("John", "Doe", "email@email.com", "password", new Role("HomeOwner"));
        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session("token", loggedUser));

        // Act
        var act = () => _userService.MarkNotificationAsRead("token", "invalidNotificationId");

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("Notification not found");
        _sessionRepositoryMock.VerifyAll();
    }

    #endregion

    #region success cases

    [TestMethod]
    public void RegisterAdminUser_WithPermission_ShouldRegisterUser()
    {
        // Arrange
        var loggedUser = new User("John", "Doe",
            "emai@email.com",
            "password",
            new Role("NonAdmin"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateAdmin, Name = "CreateAdmin" });

        var userToRegister = new CreateAdminOrCompOwnerArgs("Jane", "Doe",
            "email2@email.com", "password", false);

        _userRepositoryMock
            .Setup(i => i.Exists(u => u.Email == userToRegister.Email))
            .Returns(false);

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session("token", loggedUser));

        _roleRepositoryMock
            .Setup(i => i.GetRoleById(Role.Admin))
            .Returns(new Role("Admin") { Id = Role.Admin });

        _userRepositoryMock
            .Setup(i => i.AddUser(It.IsAny<User>()))
            .Verifiable();

        // Act
        var act = () => _userService.CreateAdminAccount("token", userToRegister);

        // Assert
        act.Should().NotThrow();
        _userRepositoryMock.VerifyAll();
        _sessionRepositoryMock.VerifyAll();
        _roleRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void RegisterAdminUser_WithPermissionAndActAsHomeOwner_ShouldRegisterUserWithExpectedRole()
    {
        // Arrange
        var loggedUser = new User("John", "Doe",
            "emai@email.com",
            "password",
            new Role("Admin"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateAdmin, Name = "CreateAdmin" });

        var userToRegister = new CreateAdminOrCompOwnerArgs("Jane", "Doe",
            "email2@email.com", "password", true);

        _userRepositoryMock
            .Setup(i => i.Exists(u => u.Email == userToRegister.Email))
            .Returns(false);

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session("token", loggedUser));

        _roleRepositoryMock
            .Setup(i => i.GetRoleById(Role.AdminAndHomeOwner))
            .Returns(new Role("AdminAndHomeOwner") { Id = Role.AdminAndHomeOwner });

        _userRepositoryMock
            .Setup(i => i.AddUser(It.IsAny<User>()))
            .Verifiable();

        // Act
        var act = () => _userService.CreateAdminAccount("token", userToRegister);

        // Assert
        act.Should().NotThrow();
        _userRepositoryMock.VerifyAll();
        _sessionRepositoryMock.VerifyAll();
        _roleRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void RegisterCompanyOwner_WithPermission_ShouldRegisterUser()
    {
        // Arrange
        var loggedUser = new User("John", "Doe",
            "email@email.com",
            "password",
            new Role("Admin"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCompanyOwner, Name = "CreateCompanyOwner" });

        var userToRegister = new CreateAdminOrCompOwnerArgs("Jane", "Doe",
            "email2@email.com", "password", false);

        _userRepositoryMock
            .Setup(i => i.Exists(u => u.Email == userToRegister.Email))
            .Returns(false);

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session("token", loggedUser));

        _roleRepositoryMock
            .Setup(i => i.GetRoleById(Role.CompanyOwner))
            .Returns(new Role("CompanyOwner") { Id = Role.CompanyOwner });

        _userRepositoryMock
            .Setup(i => i.AddUser(It.IsAny<User>())).Verifiable();

        // Act
        var act = () => _userService.CreateCompanyOwnerAccount("token", userToRegister);

        // Assert
        act.Should().NotThrow();
        _userRepositoryMock.VerifyAll();
        _sessionRepositoryMock.VerifyAll();
        _roleRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void GetPaginatedAccounts_WithPermission_ShouldReturnPaginatedAccounts()
    {
        // Arrange
        var loggedUser = new User("John", "Doe",
            "email@email.com",
            "password",
            new Role("Admin"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.ViewAllAccounts, Name = "ViewAllAccounts" });

        var paginatedArgs = new PaginatedAccountsArgs(1, 10, "Admin", "John Doe");

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session("token", loggedUser));

        _userRepositoryMock
            .Setup(i => i.GetFilteredUsersCount(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns(1);

        _userRepositoryMock
            .Setup(i => i.GetFilteredPaginatedUsers(1, 10, It.IsAny<Expression<Func<User, bool>>>()))
            .Returns([loggedUser]);

        // Act
        var result = _userService.GetPaginatedAccounts("token", paginatedArgs);

        // Assert
        result.Records.Should().HaveCount(1);
        result.Records[0].FullName.Should().Be("John Doe");
        result.Records[0].Role.Should().Be("Admin");
        result.Records[0].CreatedOn.Should().Be(loggedUser.CreatedOn.ToString("dd-MM-yyyy"));
        result.TotalRecords.Should().Be(1);
        result.PageNumber.Should().Be(1);
        result.PageSize.Should().Be(10);
        result.TotalPages.Should().Be(1);
        _userRepositoryMock.VerifyAll();
        _sessionRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void DeleteAdminAccount_WithValidData_ShouldDeleteUser()
    {
        // Arrange
        var loggedUser = new User("John", "Doe",
            "email@email.com", "password",
            new Role("Admin"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.DeleteAdmin, Name = "DeleteAdmin" });

        var userToDelete = new User("Jane", "Doe",
            "admin@email.com", "password",
            new Role("Admin") { Id = Role.Admin });

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session("token", loggedUser));

        _userRepositoryMock
            .Setup(i => i.GetUserBy(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns(userToDelete);

        _userRepositoryMock
            .Setup(i => i.DeleteUser(It.IsAny<User>())).Verifiable();

        // Act
        var act = () => _userService.DeleteAdminAccount("token", userToDelete.Email!);

        // Assert
        act.Should().NotThrow();
        _userRepositoryMock.VerifyAll();
        _sessionRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void LogInAsHomeOwner_WithValidCredentials_ShouldCreateSessionAndReturnSessionResponse()
    {
        // Arrange
        var user = new User("John", "Doe",
            "email@email.com",
            "password",
            new Role("HomeOwner"));

        var sessionResponse = new LoginResponse("token", user.Role.Name!);

        _userRepositoryMock
            .Setup(i => i.GetUserBy(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns(user);

        _sessionRepositoryMock
            .Setup(i => i.AddSession(It.IsAny<Session>())).Verifiable();

        // Act
        var result = _userService.LogInAsHomeOwner("email", "password");

        // Assert
        Guid.TryParse(result.Token, out _).Should().BeTrue();
        Guid.Parse(result.Token).Should().NotBeEmpty();
        result.Role.Should().Be("HomeOwner");
        _userRepositoryMock.VerifyAll();
        _sessionRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void GetNotifications_WithValidSession_ShouldReturnNotifications()
    {
        // Arrange
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        user.Notifications.Add(new Notification(new Home(), NotificationTypes.MovementDetected,
            new AssociatedDevice(Guid.NewGuid(), Guid.NewGuid(), "alias", "Camera")));
        var notificationFilterParams = new NotificationFilterParams();
        _userRepositoryMock.Setup(x => x.GetNotificationsForUser(It.IsAny<Expression<Func<Notification, bool>>>()))
            .Returns([user.Notifications[0]]);
        _sessionRepositoryMock.Setup(x => x.GetSessionByToken("token")).Returns(new Session("token", user));
        var result = _userService.GetNotifications("token", new NotificationFilterParams());

        result.Should().NotBeNull();
        result.Should().HaveCount(1);
    }

    [TestMethod]
    public void MarkNotificationAsRead_WithValidSession_ShouldMarkNotificationAsRead()
    {
        // Arrange
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        var notification = new Notification(new Home(), NotificationTypes.MovementDetected,
            new AssociatedDevice(Guid.NewGuid(), Guid.NewGuid(), "alias", "Camera"));
        user.Notifications.Add(notification);
        _sessionRepositoryMock.Setup(x => x.GetSessionByToken("token")).Returns(new Session("token", user));
        _userRepositoryMock.Setup(x => x.UpdateUser(user)).Verifiable();

        // Act
        _userService.MarkNotificationAsRead("token", notification.Id.ToString());

        // Assert
        notification.IsRead.Should().BeTrue();
        _sessionRepositoryMock.VerifyAll();
    }

    #endregion
}
