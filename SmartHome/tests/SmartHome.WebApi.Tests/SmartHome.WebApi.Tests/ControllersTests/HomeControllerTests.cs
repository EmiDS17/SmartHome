using System.Security.Authentication;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Devices;
using SmartHome.BusinessLogic.Devices.DTOs;
using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.BusinessLogic.Homes;
using SmartHome.BusinessLogic.Homes.Entities;
using SmartHome.BusinessLogic.Sessions;
using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.BusinessLogic.Users.Repositories;
using SmartHome.BusinessLogic.Utility.Exceptions;
using SmartHome.WebApi.Controllers;

namespace SmartHome.WebApi.Tests.ControllersTests;

[TestClass]
public class HomeControllerTests
{
    private Mock<IHomeRepository> _homeRepository = null;
    private Mock<IUserRepository> _userRepository = null;
    private Mock<IDeviceRepository> _deviceRepository = null;
    private Mock<ISessionRepository> _sessionRepository = null;
    private HomeController? _homeController;
    private HomeService? _homeService;

    [TestInitialize]
    public void TestInitialize()
    {
        _homeRepository = new Mock<IHomeRepository>();
        _userRepository = new Mock<IUserRepository>();
        _deviceRepository = new Mock<IDeviceRepository>();
        _sessionRepository = new Mock<ISessionRepository>();
        _homeService = new HomeService(_homeRepository.Object, _userRepository.Object, _deviceRepository.Object,
            _sessionRepository.Object);
        _homeController = new HomeController(_homeService);
    }

    [TestMethod]
    public void CreateHome_WithValidArgs_ShouldReturnOk()
    {
        // Arrange
        var token = "token";
        var homeArgs = new CreateHomeArgs("calle", 121, "0.2321", "21.32131", 2, Guid.NewGuid().ToString());
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner"));
        loggedUser.Role.AddPermission(new Permit("CreateHome") { Id = Permit.CreateHome });

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        // Act
        var result = _homeController.Create(token, homeArgs) as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.IsInstanceOfType(result.Value, typeof(Home));
    }

    [TestMethod]
    public void CreateHome_WithNotValidArgs_ShouldReturnFail()
    {
        // Arrange
        var token = "token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner"));
        loggedUser.IsIncomplete = false;
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser, "logoPath", 123456789);

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        // Act
        var result = _homeController.Create(token, null) as BadRequestObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual("Home data is required.", result.Value);
    }

    [TestMethod]
    public void CreateHome_WithInvalidToken_ShouldReturnFail()
    {
        // Arrange
        var token = string.Empty;
        var homeArgs = new CreateHomeArgs("calle", 121, "0.2321", "21.32131", 2, Guid.NewGuid().ToString());
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner"));
        loggedUser.IsIncomplete = false;
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser, "logoPath", 123456789);

        _sessionRepository
            .Setup(i => i.GetSessionByToken("pru"))
            .Returns(new Session(token, loggedUser));

        // Act
        var result = _homeController.Create(token, homeArgs) as BadRequestObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual("Token is required.", result.Value);
    }

    [TestMethod]
    public void CreateHome_WithLargeAddress_ShouldReturnFail()
    {
        // Arrange
        var token = "token";
        var street = "calleaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
        var homeArgs = new CreateHomeArgs(street, 121, "0.2321", "21.32131", 2, Guid.NewGuid().ToString());
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner"));
        loggedUser.IsIncomplete = false;
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser, "logoPath", 123456789);

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        try
        {
            // Act
            var result = _homeController.Create(token, homeArgs) as OkObjectResult;
        }
        catch (ArgumentException ex)
        {
            // Assert
            Assert.AreEqual("The adress street is too long (Parameter '" + street + "')", ex.Message);
        }
    }

    [TestMethod]
    public void CreateHome_WithEmptyStreet_ShouldReturnFail()
    {
        // Arrange
        var token = "token";
        var street = string.Empty;
        var homeArgs = new CreateHomeArgs(street, 121, "0.2321", "21.32131", 2, Guid.NewGuid().ToString());
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner"));
        loggedUser.IsIncomplete = false;
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser, "logoPath", 123456789);

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        try
        {
            // Act
            var result = _homeController.Create(token, homeArgs) as OkObjectResult;
        }
        catch (ArgumentNullException ex)
        {
            // Assert
            Assert.AreEqual("The adress street is null or empty", ex.Message);
        }
    }

    [TestMethod]
    public void CreateHome_WithLargeNumber_ShouldReturnFail()
    {
        // Arrange
        var token = "token";
        var homeArgs = new CreateHomeArgs("calle", 1212222, "0.2321", "21.32131", 2, Guid.NewGuid().ToString());
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner"));
        loggedUser.IsIncomplete = false;
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser, "logoPath", 123456789);

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        try
        {
            // Act
            var result = _homeController.Create(token, homeArgs) as OkObjectResult;
        }
        catch (ArgumentException ex)
        {
            // Assert
            Assert.AreEqual("The adress number is too long (Parameter '" + 1212222 + "')", ex.Message);
        }
    }

    [TestMethod]
    public void CreateHome_WithLargeLatitude_ShouldReturnFail()
    {
        // Arrange
        var token = "token";
        var latitude = "calleaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
        var homeArgs = new CreateHomeArgs("calle", 121, latitude, "21.32131", 2, Guid.NewGuid().ToString());
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner"));
        loggedUser.IsIncomplete = false;
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser, "logoPath", 123456789);

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        try
        {
            // Act
            var result = _homeController.Create(token, homeArgs) as OkObjectResult;
        }
        catch (ArgumentException ex)
        {
            // Assert
            Assert.AreEqual("The latitude is too long (Parameter '" + latitude + "')", ex.Message);
        }
    }

    [TestMethod]
    public void CreateHome_WithLargeLongitude_ShouldReturnFail()
    {
        // Arrange
        var token = "token";
        var longitude = "calleaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
        var homeArgs = new CreateHomeArgs("calle", 121, "34.3232", longitude, 2, Guid.NewGuid().ToString());
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner"));
        loggedUser.IsIncomplete = false;
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser, "logoPath", 123456789);

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        try
        {
            // Act
            var result = _homeController.Create(token, homeArgs) as OkObjectResult;
        }
        catch (ArgumentException ex)
        {
            // Assert
            Assert.AreEqual("The longitude is too long (Parameter '" + longitude + "')", ex.Message);
        }
    }

    [TestMethod]
    public void CreateHome_WithInvalidNumberOfHabitants_ShouldReturnFail()
    {
        // Arrange
        var token = "token";
        var homeArgs = new CreateHomeArgs("calle", 121, "34.3232", "22.54", 0, Guid.NewGuid().ToString());
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner"));
        loggedUser.IsIncomplete = false;
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser, "logoPath", 123456789);

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        try
        {
            // Act
            var result = _homeController.Create(token, homeArgs) as OkObjectResult;
        }
        catch (ArgumentException ex)
        {
            // Assert
            Assert.AreEqual("The number of residents must be greater than 0", ex.Message);
        }
    }

    [TestMethod]
    public void GetById_WithValidArgument_ShouldReturnHome()
    {
        // Arrange
        var homeGuid = Guid.NewGuid();
        var home = new Home(homeGuid, "calle", 1234, "32.9821", "87.98", 5, []);
        _homeRepository.Setup(h => h.GetById(homeGuid)).Returns(home);
        _homeRepository.Setup(h => h.Exists(homeGuid)).Returns(true);

        // Act
        var result = _homeController.GetById(homeGuid.ToString()) as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.IsInstanceOfType(result.Value, typeof(Home));
        Assert.AreEqual("calle", (result.Value as Home)?.AddressStreet);
        Assert.AreEqual(1234, (result.Value as Home)?.AddressNumber);
    }

    [TestMethod]
    public void GetById_WithInvalidArgument_ShouldReturnFail()
    {
        // Arrange
        var homeGuid = Guid.NewGuid();
        var home = new Home(homeGuid, "calle", 1234, "32.9821", "87.98", 5, []);
        _homeRepository.Setup(h => h.Exists(homeGuid)).Returns(false);

        try
        {
            // Act
            var result = _homeController.GetById(homeGuid.ToString()) as OkObjectResult;
        }
        catch (ArgumentException ex)
        {
            // Assert
            Assert.AreEqual("homeGuid", ex.Message);
        }
    }

    [TestMethod]
    public void DeleteById_WithInvalidArgument_ShouldReturnFail()
    {
        // Arrange
        var homeGuid = Guid.NewGuid();
        var home = new Home(homeGuid, "calle", 1234, "32.9821", "87.98", 5, []);
        _homeRepository.Setup(h => h.Exists(homeGuid)).Returns(false);

        try
        {
            // Act
            var result = _homeController.GetById(homeGuid.ToString()) as OkObjectResult;
        }
        catch (ArgumentException ex)
        {
            // Assert
            Assert.AreEqual("homeGuid", ex.Message);
        }
    }

    [TestMethod]
    public void DeleteById_WithValidArgument_ShouldReturnHome()
    {
        // Arrange
        var homeGuid = Guid.NewGuid();
        var home = new Home(homeGuid, "calle", 1234, "32.9821", "87.98", 5, []);
        _homeRepository.Setup(h => h.GetById(homeGuid)).Returns(home);
        _homeRepository.Setup(h => h.Exists(homeGuid)).Returns(true);

        // Act
        var result = _homeController.DeleteById(homeGuid.ToString()) as OkResult;

        // Assert
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public void AddDevice_ShouldReturnFail_WhenHomeNotExist()
    {
        // Arrange
        var homeGuid = Guid.NewGuid();
        var deviceGuid = Guid.NewGuid();
        var token = "test_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner"));
        loggedUser.Role.AddPermission(new Permit("ManageDevices") { Id = Permit.ManageDevices });

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        try
        {
            // Act
            var result = _homeController.AddDevice(homeGuid.ToString(), deviceGuid.ToString(), token) as OkResult;
        }
        catch (ArgumentException ex)
        {
            Assert.AreEqual("The home does not exist", ex.Message);
        }
    }

    [TestMethod]
    public void AddDevice_ShouldReturnFail_WhenUserIsNotLoggedIn()
    {
        // Arrange
        var homeGuid = Guid.NewGuid();
        var home = new Home(homeGuid, "calle", 1234, "32.9821", "87.98", 5, []);
        var deviceGuid = Guid.NewGuid();
        var token = "test_token";
        _homeRepository.Setup(h => h.GetById(homeGuid)).Returns(home);

        try
        {
            // Act
            var result = _homeController.AddDevice(homeGuid.ToString(), deviceGuid.ToString(), token) as OkResult;
        }
        catch (AuthenticationException err)
        {
            // Assert
            Assert.AreEqual("You are not logged in or your token have expired", err.Message);
        }
    }

    [TestMethod]
    public void AddDevice_ShouldReturnFail_WhenUserIsNotAMember()
    {
        // Arrange
        var homeGuid = Guid.NewGuid();
        var home = new Home(homeGuid, "calle", 1234, "32.9821", "87.98", 5, []);
        var deviceGuid = Guid.NewGuid();
        var token = "test_token";

        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner"));
        loggedUser.Role.AddPermission(new Permit("ManageDevices") { Id = Permit.ManageDevices });

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _homeRepository.Setup(h => h.GetById(homeGuid)).Returns(home);

        try
        {
            // Act
            var result = _homeController.AddDevice(homeGuid.ToString(), deviceGuid.ToString(), token) as OkResult;
        }
        catch (PermissionDeniedException err)
        {
            // Assert
            Assert.AreEqual("You are not a member of this home", err.Message);
        }
    }

    [TestMethod]
    public void AddDevice_ShouldReturnFail_WhenUserIsAMemberButNotHavePermits()
    {
        // Arrange
        var homeGuid = Guid.NewGuid();
        var home = new Home(homeGuid, "calle", 1234, "32.9821", "87.98", 5, []);
        var deviceGuid = Guid.NewGuid();
        var token = "test_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner"));
        loggedUser.Role.AddPermission(new Permit("ManageDevices") { Id = Permit.ManageDevices });

        var associatedHome = new AssociatedHome(loggedUser.Id, homeGuid, [], false);
        home.Members = [associatedHome];
        _homeRepository.Setup(h => h.GetById(homeGuid)).Returns(home);

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        try
        {
            // Act
            var result = _homeController.AddDevice(homeGuid.ToString(), deviceGuid.ToString(), token) as OkResult;
        }
        catch (PermissionDeniedException err)
        {
            // Assert
            Assert.AreEqual("You does not have permission to add devices", err.Message);
        }
    }

    [TestMethod]
    public void AddDevice_ShouldReturnFail_WhenDeviceNotExist()
    {
        // Arrange
        var homeGuid = Guid.NewGuid();
        var home = new Home(homeGuid, "calle", 1234, "32.9821", "87.98", 5, []);
        var deviceGuid = Guid.NewGuid();
        var token = "test_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner"));
        loggedUser.Role.AddPermission(new Permit("ManageDevices") { Id = Permit.ManageDevices });
        var associatedHome =
            new AssociatedHome(loggedUser.Id, homeGuid, [new HomePermit(Guid.NewGuid(), "AddDevices")], true);
        home.Members = [associatedHome];
        _homeRepository.Setup(h => h.GetById(homeGuid)).Returns(home);

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        try
        {
            // Act
            var result = _homeController.AddDevice(homeGuid.ToString(), deviceGuid.ToString(), token) as OkResult;
        }
        catch (ArgumentException err)
        {
            // Assert
            Assert.AreEqual("Device does not exist", err.Message);
        }
    }

    [TestMethod]
    public void AddDevice_ShouldReturnOk_WhenArgumentAreCorrect()
    {
        // Arrange
        var homeGuid = Guid.NewGuid();
        var home = new Home(homeGuid, "calle", 1234, "32.9821", "87.98", 5, []);
        var token = "test_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner"));
        loggedUser.Role.AddPermission(new Permit("ManageDevices") { Id = Permit.ManageDevices });

        loggedUser.IsIncomplete = false;
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser, "logoPath", 123456789);
        var device = new Camera(new CreateCameraArgs("camara", "model1", "prueba", ["path"], true, true),
            new DeviceType("camera"), loggedUser.OwnedCompany);
        var associatedHome =
            new AssociatedHome(loggedUser.Id, homeGuid, [new HomePermit(Guid.NewGuid(), "AddDevices")], true);
        home.Members = [associatedHome];
        _homeRepository.Setup(h => h.GetById(homeGuid)).Returns(home);

        _deviceRepository.Setup(d => d.GetById(device.Id)).Returns(device);

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        // Act
        var result = _homeController.AddDevice(homeGuid.ToString(), device.Id.ToString(), token) as OkResult;

        // Assert
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public void AddMember_ShouldReturnFail_WhenUserIsAlreadyAMember()
    {
        // Arrange
        var homeGuid = Guid.NewGuid();
        var home = new Home(homeGuid, "calle", 1234, "32.9821", "87.98", 5, []);
        var token = "test_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner"));
        loggedUser.Role.AddPermission(new Permit("ManageMembers") { Id = Permit.ManageMembers });
        var associatedHome =
            new AssociatedHome(loggedUser.Id, homeGuid, [new HomePermit(Guid.NewGuid(), "AddDevices")], true);
        home.Members = [associatedHome];
        _homeRepository.Setup(h => h.GetById(homeGuid)).Returns(home);

        _userRepository.Setup(u => u.GetById(loggedUser.Id)).Returns(loggedUser);

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        var args = new AddMemberArgs { Notifications = false, AddDevices = true, ListDevices = false };

        try
        {
            // Act
            var result =
                _homeController.AddMember(homeGuid.ToString(), token, loggedUser.Id.ToString(), args) as
                    OkResult;
        }
        catch (Exception err)
        {
            // Assert
            Assert.AreEqual("User its already a member of this home", err.Message);
        }
    }

    [TestMethod]
    public void AddMember_ShouldReturnFail_WhenHomeGuidIsNullOrEmpty()
    {
        // Arrange
        var homeGuid = Guid.Empty;
        var home = new Home(homeGuid, "calle", 1234, "32.9821", "87.98", 5, []);
        var token = "test_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner") { Id = Role.HomeOwner });
        loggedUser.IsIncomplete = false;
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser, "logoPath", 123456789);
        var device = new Camera(new CreateCameraArgs("camara", "model1", "prueba", ["path"], true, true),
            new DeviceType("camera"), loggedUser.OwnedCompany);
        _homeRepository.Setup(h => h.GetById(Guid.NewGuid())).Returns(home);

        _deviceRepository.Setup(d => d.GetById(device.Id)).Returns(device);

        _userRepository.Setup(u => u.GetById(loggedUser.Id)).Returns(loggedUser);

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        var args = new AddMemberArgs { Notifications = false, AddDevices = true, ListDevices = false };

        // Act
        var result =
            _homeController.AddMember(string.Empty, token, loggedUser.Id.ToString(), args) as
                BadRequestObjectResult;

        // Assert
        Assert.AreEqual("Home GUID is required.", result.Value);
    }

    [TestMethod]
    public void AddMember_ShouldReturnFail_WhenTokenIsNullOrEmpty()
    {
        // Arrange
        var homeGuid = Guid.NewGuid();
        var home = new Home(homeGuid, "calle", 1234, "32.9821", "87.98", 5, []);
        var token = "test_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner") { Id = Role.HomeOwner });
        loggedUser.IsIncomplete = false;
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser, "logoPath", 123456789);
        var device = new Camera(new CreateCameraArgs("camara", "model1", "prueba", ["path"], true, true),
            new DeviceType("camera"), loggedUser.OwnedCompany);
        _homeRepository.Setup(h => h.GetById(homeGuid)).Returns(home);

        _deviceRepository.Setup(d => d.GetById(device.Id)).Returns(device);

        _userRepository.Setup(u => u.GetById(loggedUser.Id)).Returns(loggedUser);

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        var args = new AddMemberArgs { Notifications = false, AddDevices = true, ListDevices = false };

        // Act
        var result =
            _homeController.AddMember(homeGuid.ToString(), string.Empty, loggedUser.Id.ToString(), args)
                as BadRequestObjectResult;

        // Assert
        Assert.AreEqual("Token is required.", result.Value);
    }

    [TestMethod]
    public void AddMember_ShouldReturnOK_WhenDataIsOk()
    {
        // Arrange
        var homeGuid = Guid.NewGuid();
        var home = new Home(homeGuid, "calle", 1234, "32.9821", "87.98", 5, []);
        var token = "test_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner") { Id = Role.HomeOwner });
        loggedUser.Role.AddPermission(new Permit("ManageMembers") { Id = Permit.ManageMembers });
        var associatedHome =
            new AssociatedHome(loggedUser.Id, homeGuid, [new HomePermit(Guid.NewGuid(), "AddDevices")], true);
        home.Members = [associatedHome];

        var user = new User("Pedro", "Sanchez",
            "pedro@test.com", "4321", new Role("Member"));

        _homeRepository.Setup(h => h.GetById(homeGuid)).Returns(home);

        _userRepository.Setup(u => u.GetById(loggedUser.Id)).Returns(loggedUser);

        _userRepository.Setup(u => u.GetById(user.Id)).Returns(user);

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        var args = new AddMemberArgs { Notifications = false, AddDevices = true, ListDevices = false };

        // Act
        var result =
            _homeController.AddMember(homeGuid.ToString(), token, user.Id.ToString(), args) as OkResult;

        // Assert
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public void AddMember_ShouldReturnFail_WhenHomeIsFull()
    {
        // Arrange
        var homeGuid = Guid.NewGuid();
        var home = new Home(homeGuid, "calle", 1234, "32.9821", "87.98", 1, []);
        var token = "test_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner") { Id = Role.HomeOwner });
        loggedUser.Role.AddPermission(new Permit("ManageMembers") { Id = Permit.ManageMembers });
        var associatedHome =
            new AssociatedHome(loggedUser.Id, homeGuid, [new HomePermit(Guid.NewGuid(), "AddDevices")], true);
        home.Members = [associatedHome];

        var user = new User("Pedro", "Sanchez",
            "pedro@test.com", "4321", new Role("Member"));

        _homeRepository.Setup(h => h.GetById(homeGuid)).Returns(home);

        _userRepository.Setup(u => u.GetById(loggedUser.Id)).Returns(loggedUser);

        _userRepository.Setup(u => u.GetById(user.Id)).Returns(user);

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        var args = new AddMemberArgs { Notifications = false, AddDevices = true, ListDevices = false };

        try
        {
            // Act
            var result =
                _homeController.AddMember(homeGuid.ToString(), token, user.Id.ToString(), args) as
                    OkResult;
        }
        catch (Exception ex)
        {
            // Assert
            Assert.AreEqual("Home is full", ex.Message);
        }
    }

    [TestMethod]
    public void GetMembers_ShouldReturnFail_WhenHomeNotExist()
    {
        // Arrange
        var homeGuid = Guid.NewGuid();
        var token = "test_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password", new Role("HomeOwner"));
        loggedUser.Role.AddPermission(new Permit("ManageMembers") { Id = Permit.ManageMembers });

        _sessionRepository.Setup(s => s.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        try
        {
            // Act
            var result = _homeController.GetMembers(homeGuid.ToString(), token) as OkResult;
        }
        catch (ArgumentException err)
        {
            // Assert
            Assert.AreEqual("The home does not exist", err.Message);
        }
    }

    [TestMethod]
    public void GetMembers_ShouldReturnFail_WhenUserIsNotLoggedIn()
    {
        // Arrange
        var homeGuid = Guid.NewGuid();
        var home = new Home(homeGuid, "calle", 1234, "32.9821", "87.98", 5, []);
        var token = "test_token";
        _homeRepository.Setup(h => h.GetById(homeGuid)).Returns(home);

        try
        {
            // Act
            var result = _homeController.GetMembers(homeGuid.ToString(), token) as OkResult;
        }
        catch (AuthenticationException err)
        {
            // Assert
            Assert.AreEqual("You are not logged in or your token have expired", err.Message);
        }
    }

    [TestMethod]
    public void GetMembers_ShouldReturnFail_WhenUserIsNotAMember()
    {
        // Arrange
        var homeGuid = Guid.NewGuid();
        var home = new Home(homeGuid, "calle", 1234, "32.9821", "87.98", 5, []);
        var token = "test_token";
        var loggedUser = new User("Juan", "Perez",
            "juan@test.com", "1234", new Role("Owner"));
        loggedUser.Role.AddPermission(new Permit("ManageMembers") { Id = Permit.ManageMembers });

        _homeRepository.Setup(h => h.GetById(homeGuid)).Returns(home);

        _sessionRepository.Setup(s => s.GetSessionByToken(token)).Returns(new Session(token, loggedUser));

        try
        {
            // Act
            var result = _homeController.GetMembers(homeGuid.ToString(), token) as OkResult;
        }
        catch (PermissionDeniedException err)
        {
            // Assert
            Assert.AreEqual("You must be the owner to do this", err.Message);
        }
    }

    [TestMethod]
    public void GetMembers_ShouldReturnOk_WhenArgumentsAreCorrect()
    {
        // Arrange
        var homeGuid = Guid.NewGuid();
        var home = new Home(homeGuid, "calle", 1234, "32.9821", "87.98", 5, []);
        var token = "test_token";
        var loggedUser = new User("Juan", "Perez",
            "juan@test.com", "1234", new Role("Owner"));
        var otherUser = new User("Pedor", "Perez",
            "Pedor@test.com", "1234", new Role("Member"));
        loggedUser.Role.AddPermission(new Permit("ManageMembers") { Id = Permit.ManageMembers });

        var associatedHome =
            new AssociatedHome(loggedUser.Id, homeGuid, [new HomePermit(Guid.NewGuid(), "ownwe")], true);
        home.Members =
        [
            associatedHome,
            new AssociatedHome(otherUser.Id, homeGuid, [new HomePermit(Guid.NewGuid(), "member")], false)
        ];
        _homeRepository.Setup(h => h.GetById(homeGuid)).Returns(home);

        _sessionRepository.Setup(s => s.GetSessionByToken(token)).Returns(new Session(token, loggedUser));

        _userRepository.Setup(u => u.GetById(loggedUser.Id)).Returns(loggedUser);

        _userRepository.Setup(u => u.GetById(otherUser.Id)).Returns(otherUser);

        // Act
        var result = _homeController.GetMembers(homeGuid.ToString(), token) as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(2, (result.Value as List<MemberInfoDto>).Count);
        Assert.AreEqual("Juan", (result.Value as List<MemberInfoDto>)[0].Name);
        Assert.AreEqual("Pedor", (result.Value as List<MemberInfoDto>)[1].Name);
    }

    [TestMethod]
    public void GetDevices_ShouldReturnFail_WhenHomeNotExist()
    {
        // Arrange
        var homeGuid = Guid.NewGuid();
        var token = "test_token";
        var loggedUser = new User("Juan", "Perez",
            "juan@test.com", "1234", new Role("Owner"));
        loggedUser.Role.AddPermission(new Permit("ManageDevices") { Id = Permit.ManageDevices });

        _sessionRepository.Setup(s => s.GetSessionByToken(token)).Returns(new Session(token, loggedUser));

        try
        {
            // Act
            var result = _homeController.GetDevices(homeGuid.ToString(), token) as OkResult;
        }
        catch (ArgumentException err)
        {
            // Assert
            Assert.AreEqual("The home does not exist", err.Message);
        }
    }

    [TestMethod]
    public void GetDevices_ShouldReturnFail_WhenUserIsNotLoggedIn()
    {
        // Arrange
        var homeGuid = Guid.NewGuid();
        var home = new Home(homeGuid, "calle", 1234, "32.9821", "87.98", 5, []);
        var token = "test_token";
        _homeRepository.Setup(h => h.GetById(homeGuid)).Returns(home);

        try
        {
            // Act
            var result = _homeController.GetDevices(homeGuid.ToString(), token) as OkResult;
        }
        catch (AuthenticationException err)
        {
            // Assert
            Assert.AreEqual("You are not logged in or your token have expired", err.Message);
        }
    }

    [TestMethod]
    public void GetDevices_ShouldReturnFail_WhenUserIsNotAMember()
    {
        // Arrange
        var homeGuid = Guid.NewGuid();
        var home = new Home(homeGuid, "calle", 1234, "32.9821", "87.98", 5, []);
        var token = "test_token";
        var loggedUser = new User("Juan", "Perez",
            "juan@test.com", "1234", new Role("Owner"));
        loggedUser.Role.AddPermission(new Permit("ManageDevices") { Id = Permit.ManageDevices });
        loggedUser.IsIncomplete = false;
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser, "logoPath", 123456789);
        _homeRepository.Setup(h => h.GetById(homeGuid)).Returns(home);

        _sessionRepository.Setup(s => s.GetSessionByToken(token)).Returns(new Session(token, loggedUser));

        try
        {
            // Act
            var result = _homeController.GetDevices(homeGuid.ToString(), token) as OkResult;
        }
        catch (PermissionDeniedException err)
        {
            // Assert
            Assert.AreEqual("You are not a member of this home", err.Message);
        }
    }

    [TestMethod]
    public void GetDevices_ShouldReturnOk_WhenArgumentsAreCorrect()
    {
        // Arrange
        var homeGuid = Guid.NewGuid();
        var home = new Home(homeGuid, "calle", 1234, "32.9821", "87.98", 5, []);
        var token = "test_token";
        var loggedUser = new User("Juan", "Perez",
            "juan@test.com", "1234", new Role("Owner"));
        loggedUser.Role.AddPermission(new Permit("ManageDevices") { Id = Permit.ManageDevices });

        loggedUser.IsIncomplete = false;
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser, "logoPath", 123456789);
        var device = new Camera(new CreateCameraArgs("camara", "model1", "prueba", ["path"], true, true),
            new DeviceType("camera"), loggedUser.OwnedCompany);
        var associatedHome =
            new AssociatedHome(loggedUser.Id, homeGuid, [new HomePermit(Guid.NewGuid(), "AddDevices")], true);
        var associatedDevice = new AssociatedDevice(device.Id, homeGuid);
        home.AssociatedDevices = [associatedDevice];
        home.Members = [associatedHome];
        _homeRepository.Setup(h => h.GetById(homeGuid)).Returns(home);

        _deviceRepository.Setup(d => d.GetById(device.Id)).Returns(device);

        _sessionRepository.Setup(s => s.GetSessionByToken(token)).Returns(new Session(token, loggedUser));

        // Act
        var result = _homeController.GetDevices(homeGuid.ToString(), token) as OkObjectResult;
        var list = result.Value as List<DeviceHomeItemDto>;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(1, list.Count);
        Assert.AreEqual("camara", list[0].Name);
    }

    [TestMethod]
    public void GetDevices_ShouldReturnFail_WhenUserNotHaveCorrectPermits()
    {
        // Arrange
        var homeGuid = Guid.NewGuid();
        var home = new Home(homeGuid, "calle", 1234, "32.9821", "87.98", 5, []);
        var token = "test_token";
        var loggedUser = new User("Juan", "Perez",
            "juan@test.com", "1234", new Role("Owner"));
        loggedUser.Role.AddPermission(new Permit("ManageDevices") { Id = Permit.ManageDevices });
        loggedUser.IsIncomplete = false;
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser, "logoPath", 123456789);
        var device = new Camera(new CreateCameraArgs("camara", "model1", "prueba", ["path"], true, true),
            new DeviceType("camera"), loggedUser.OwnedCompany);
        var associatedHome = new AssociatedHome(loggedUser.Id, homeGuid, [], false);
        var associatedDevice = new AssociatedDevice(device.Id, homeGuid);
        home.AssociatedDevices = [associatedDevice];
        home.Members = [associatedHome];
        _homeRepository.Setup(h => h.GetById(homeGuid)).Returns(home);

        _deviceRepository.Setup(d => d.GetById(device.Id)).Returns(device);

        _sessionRepository.Setup(s => s.GetSessionByToken(token)).Returns(new Session(token, loggedUser));

        try
        {
            // Act
            var result = _homeController.GetDevices(homeGuid.ToString(), token) as OkObjectResult;
        }
        catch (PermissionDeniedException err)
        {
            // Assert
            Assert.AreEqual("You dont have permission to do this", err.Message);
        }
    }

    [TestMethod]
    public void ReceivesNotifications_ReturnsFail_WithUserNotRegistered()
    {
        // Arrange
        var homeGuid = Guid.NewGuid();
        var token = "test_token";
        var loggedUser = new User("Juan", "Perez",
            "juan@test.com", "1234", new Role("Owner"));
        loggedUser.Role.AddPermission(new Permit("ConfigureNotifications") { Id = Permit.ConfigureNotifications });
        var userGuid = Guid.NewGuid().ToString();
        var home = new Home(homeGuid, "calle", 1234, "32.9821", "87.98", 5, []);
        var associatedHome =
            new AssociatedHome(loggedUser.Id, homeGuid, [new HomePermit(Guid.NewGuid(), "AddDevices")], true);
        home.Members = [associatedHome];
        _homeRepository.Setup(h => h.GetById(homeGuid)).Returns(home);

        _sessionRepository.Setup(s => s.GetSessionByToken(token)).Returns(new Session(token, loggedUser));

        try
        {
            // Act
            var result = _homeController.ReceivesNotifications(homeGuid.ToString(), token, userGuid) as OkResult;
        }
        catch (ArgumentException err)
        {
            // Assert
            Assert.AreEqual("The user is not registered", err.Message);
        }
    }

    [TestMethod]
    public void ReceivesNotifications_ReturnsOk_WithOkData()
    {
        // Arrange
        var homeGuid = Guid.NewGuid();
        var token = "test_token";
        var loggedUser = new User("Juan", "Perez",
            "juan@test.com", "1234", new Role("Owner"));
        loggedUser.Role.AddPermission(new Permit("ConfigureNotifications") { Id = Permit.ConfigureNotifications });
        var user = new User("Pedro", "Sanchez",
            "pedro@test.com", "4321", new Role("Member"));
        var home = new Home(homeGuid, "calle", 1234, "32.9821", "87.98", 5, []);
        var associatedHome =
            new AssociatedHome(loggedUser.Id, homeGuid, [new HomePermit(Guid.NewGuid(), "AddDevices")], true);
        var associateHomeUser =
            new AssociatedHome(user.Id, homeGuid, [new HomePermit(Guid.NewGuid(), "AddDevices")], false);
        home.Members = [associateHomeUser, associatedHome];
        _homeRepository.Setup(h => h.GetById(homeGuid)).Returns(home);

        _sessionRepository.Setup(s => s.GetSessionByToken(token)).Returns(new Session(token, loggedUser));

        _userRepository.Setup(u => u.GetById(user.Id)).Returns(user);

        // Act
        var result = _homeController.ReceivesNotifications(homeGuid.ToString(), token, user.Id.ToString()) as OkResult;

        // Assert
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public void ReceivesNotifications_ReturnsFail_WithUserNotMember()
    {
        // Arrange
        var homeGuid = Guid.NewGuid();
        var token = "test_token";
        var loggedUser = new User("Juan", "Perez",
            "juan@test.com", "1234", new Role("Owner"));
        loggedUser.Role.AddPermission(new Permit("ConfigureNotifications") { Id = Permit.ConfigureNotifications });

        var user = new User("Pedro", "Sanchez",
            "pedro@test.com", "4321", new Role("Member"));
        var home = new Home(homeGuid, "calle", 1234, "32.9821", "87.98", 5, []);
        var associatedHome =
            new AssociatedHome(loggedUser.Id, homeGuid, [new HomePermit(Guid.NewGuid(), "AddDevices")], true);
        home.Members = [associatedHome];
        _homeRepository.Setup(h => h.GetById(homeGuid)).Returns(home);

        _sessionRepository.Setup(s => s.GetSessionByToken(token)).Returns(new Session(token, loggedUser));

        _userRepository.Setup(u => u.GetById(user.Id)).Returns(user);

        try
        {
            // Act
            var result =
                _homeController.ReceivesNotifications(homeGuid.ToString(), token, user.Id.ToString()) as OkResult;
        }
        catch (Exception ex)
        {
            // Assert
            Assert.AreEqual("You are not a member of this home", ex.Message);
        }
    }
}
