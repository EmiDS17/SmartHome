using System.Security.Authentication;
using Microsoft.AspNetCore.Mvc;
using ModeloValidador.Abstracciones;
using Moq;
using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Devices.DTOs;
using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.BusinessLogic.Homes;
using SmartHome.BusinessLogic.Homes.Entities;
using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.BusinessLogic.Utility.Exceptions;
using SmartHome.WebApi.Controllers;

namespace SmartHome.WebApi.Test.ControllersTests;

[TestClass]
public class HomeControllerTests
{
    private HomeController _homeController = null!;
    private Mock<IHomeService> _homeService = null!;
    private Mock<IModeloValidador> _modelValidator = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _homeService = new Mock<IHomeService>(MockBehavior.Strict);
        _homeController = new HomeController(_homeService.Object);
        _modelValidator = new Mock<IModeloValidador>(MockBehavior.Strict);
    }

    [TestMethod]
    public void CreateHome_WithValidArgs_ShouldReturnOk()
    {
        // Arrange
        var token = "token";
        var homeArgs = new CreateHomeArgs("home", "calle", 121, "0.2321", "21.32131", 2);
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner"));
        loggedUser.Role.AddPermission(new Permit("CreateHome") { Id = Permit.CreateHome });

        _homeService.Setup(i => i.Create(homeArgs, token))
            .Returns(new HomeDataDto());

        // Act
        var result = _homeController.Create(token, homeArgs) as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.IsInstanceOfType(result.Value, typeof(HomeDataDto));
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
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser,
            "logoPath", 123456789, _modelValidator.Object);

        _homeService.Setup(i => i.Create(null, token));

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
        var homeArgs = new CreateHomeArgs("Home", "calle", 121, "0.2321", "21.32131", 2);
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner"));
        loggedUser.IsIncomplete = false;
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser,
            "logoPath", 123456789, _modelValidator.Object);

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
        var street = new string('a', 50);
        var homeArgs = new CreateHomeArgs("Home", street, 121, "0.2321", "21.32131", 2);
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner"));
        var home = new Home();
        loggedUser.IsIncomplete = false;
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser,
            "logoPath", 123456789, _modelValidator.Object);

        _homeService.Setup(i => i.Create(homeArgs, token)).Returns(new HomeDataDto());

        try
        {
            // Act
            var result = _homeController.Create(token, homeArgs) as OkObjectResult;
        }
        catch (ArgumentException ex)
        {
            // Assert
            Assert.AreEqual("The address street is too long (Parameter '" + street + "')", ex.Message);
        }
    }

    [TestMethod]
    public void CreateHome_WithEmptyStreet_ShouldReturnFail()
    {
        // Arrange
        var token = "token";
        var street = string.Empty;
        var homeArgs = new CreateHomeArgs("Home", street, 121, "0.2321", "21.32131", 2);
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner"));
        loggedUser.IsIncomplete = false;
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser,
            "logoPath", 123456789, _modelValidator.Object);

        _homeService.Setup(i => i.Create(homeArgs, token))
            .Returns(new HomeDataDto());

        try
        {
            // Act
            var result = _homeController.Create(token, homeArgs) as OkObjectResult;
        }
        catch (ArgumentNullException ex)
        {
            // Assert
            Assert.AreEqual("The address street is null or empty", ex.Message);
        }
    }

    [TestMethod]
    public void CreateHome_WithLargeNumber_ShouldReturnFail()
    {
        // Arrange
        var token = "token";
        var homeArgs = new CreateHomeArgs("Home", "calle", 1212222, "0.2321", "21.32131", 2);
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner"));
        loggedUser.IsIncomplete = false;
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser,
            "logoPath", 123456789, _modelValidator.Object);

        _homeService.Setup(i => i.Create(homeArgs, token))
            .Returns(new HomeDataDto());

        try
        {
            // Act
            var result = _homeController.Create(token, homeArgs) as OkObjectResult;
        }
        catch (ArgumentException ex)
        {
            // Assert
            Assert.AreEqual("The address number is too long (Parameter '" + 1212222 + "')", ex.Message);
        }
    }

    [TestMethod]
    public void CreateHome_WithLargeLatitude_ShouldReturnFail()
    {
        // Arrange
        var token = "token";
        var latitude = "calleaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
        var homeArgs = new CreateHomeArgs("Home", "calle", 121, latitude, "21.32131", 2);
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner"));
        loggedUser.IsIncomplete = false;
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser,
            "logoPath", 123456789, _modelValidator.Object);

        _homeService.Setup(i => i.Create(homeArgs, token))
            .Returns(new HomeDataDto());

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
        var homeArgs = new CreateHomeArgs("Home", "calle", 121, "34.3232", longitude, 2);
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner"));
        loggedUser.IsIncomplete = false;
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser,
            "logoPath", 123456789, _modelValidator.Object);

        _homeService.Setup(i => i.Create(homeArgs, token))
            .Returns(new HomeDataDto());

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
        var homeArgs = new CreateHomeArgs("Home", "calle", 121, "34.3232", "22.54", 0);
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner"));
        loggedUser.IsIncomplete = false;
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser,
            "logoPath", 123456789, _modelValidator.Object);

        _homeService.Setup(i => i.Create(homeArgs, token))
            .Returns(new HomeDataDto());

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
        var home = new Home(homeGuid, "home", "calle", 1234, "32.9821", "87.98", 5, []);

        _homeService.Setup(i => i.GetById(homeGuid.ToString()))
            .Returns(new HomeDataDto(home));

        // Act
        var result = _homeController.GetById(homeGuid.ToString()) as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.IsInstanceOfType(result.Value, typeof(HomeDataDto));
        Assert.AreEqual("calle", (result.Value as HomeDataDto)?.AddressStreet);
        Assert.AreEqual(1234, (result.Value as HomeDataDto)?.AddressNumber);
    }

    [TestMethod]
    public void GetById_WithInvalidArgument_ShouldReturnFail()
    {
        // Arrange
        var homeGuid = Guid.NewGuid();
        var home = new Home(homeGuid, "home", "calle", 1234, "32.9821", "87.98", 5, []);
        _homeService.Setup(i => i.GetById(homeGuid.ToString()))
            .Returns((HomeDataDto?)null);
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
        var home = new Home(homeGuid, "home", "calle", 1234, "32.9821", "87.98", 5, []);

        _homeService.Setup(i => i.DeleteById(homeGuid.ToString()));

        try
        {
            // Act
            var result = _homeController.DeleteById(homeGuid.ToString()) as OkObjectResult;
        }
        catch (ArgumentException ex)
        {
            // Assert
            Assert.AreEqual("homeGuid", ex.Message);
        }
    }

    [TestMethod]
    public void DeleteById_WithValidArgument_ShouldReturnOk()
    {
        // Arrange
        var homeGuid = Guid.NewGuid();
        var home = new Home(homeGuid, "home", "calle", 1234, "32.9821", "87.98", 5, []);
        _homeService.Setup(i => i.DeleteById(homeGuid.ToString()));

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
        _homeService.Setup(i => i.AddDevice(homeGuid.ToString(), deviceGuid.ToString(), token, string.Empty));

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
        var home = new Home(homeGuid, "home", "calle", 1234, "32.9821", "87.98", 5, []);
        var deviceGuid = Guid.NewGuid();
        var token = "test_token";
        _homeService.Setup(i => i.AddDevice(homeGuid.ToString(), deviceGuid.ToString(), token, string.Empty));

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
        var home = new Home(homeGuid, "home", "calle", 1234, "32.9821", "87.98", 5, []);
        var deviceGuid = Guid.NewGuid();
        var token = "test_token";

        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner"));
        loggedUser.Role.AddPermission(new Permit("ManageDevices") { Id = Permit.ManageDevices });
        _homeService.Setup(i => i.AddDevice(homeGuid.ToString(), deviceGuid.ToString(), token, string.Empty));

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
        var home = new Home(homeGuid, "home", "calle", 1234, "32.9821", "87.98", 5, []);
        var deviceGuid = Guid.NewGuid();
        var token = "test_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner"));
        loggedUser.Role.AddPermission(new Permit("ManageDevices") { Id = Permit.ManageDevices });

        var associatedHome = new AssociatedHome(loggedUser.Id, homeGuid, false);
        home.Members = [associatedHome];
        _homeService.Setup(i => i.AddDevice(homeGuid.ToString(), deviceGuid.ToString(), token, string.Empty));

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
        var home = new Home(homeGuid, "home", "calle", 1234, "32.9821", "87.98", 5, []);
        var deviceGuid = Guid.NewGuid();
        var token = "test_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner"));
        loggedUser.Role.AddPermission(new Permit("ManageDevices") { Id = Permit.ManageDevices });
        var associatedHome =
            new AssociatedHome(loggedUser.Id, homeGuid, true);
        home.Members = [associatedHome];
        home.Members[0].AddPermit([new HomePermit(Guid.Parse("3410b141-f8f2-494f-b596-ba4dc8e3de10"), "AddDevice")]);
        _homeService.Setup(i => i.AddDevice(homeGuid.ToString(), deviceGuid.ToString(), token, string.Empty));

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
        var home = new Home(homeGuid, "home", "calle", 1234, "32.9821", "87.98", 5, []);
        var token = "test_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner"));
        loggedUser.Role.AddPermission(new Permit("ManageDevices") { Id = Permit.ManageDevices });

        loggedUser.IsIncomplete = false;
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser,
            "logoPath", 123456789, _modelValidator.Object);
        var model = new Modelo("Modelo");
        var device = new Camera(new CreateCameraArgs("camara", model, "prueba", ["path"], true, true),
            new DeviceType("camera"), loggedUser.OwnedCompany);
        var associatedHome =
            new AssociatedHome(loggedUser.Id, homeGuid, true);
        home.Members = [associatedHome];
        home.Members[0].AddPermit([new HomePermit(Guid.Parse("3410b141-f8f2-494f-b596-ba4dc8e3de10"), "AddDevice")]);

        _homeService.Setup(i => i.AddDevice(homeGuid.ToString(), device.Id.ToString(), token, string.Empty));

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
        var home = new Home(homeGuid, "home", "calle", 1234, "32.9821", "87.98", 5, []);
        var token = "test_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner"));
        loggedUser.Role.AddPermission(new Permit("ManageMembers") { Id = Permit.ManageMembers });
        var associatedHome =
            new AssociatedHome(loggedUser.Id, homeGuid, true);
        home.Members = [associatedHome];
        home.Members[0].AddPermit([new HomePermit(Guid.Parse("3410b141-f8f2-494f-b596-ba4dc8e3de10"), "AddDevice")]);

        var args = new AddMemberArgs { Notifications = false, AddDevices = true, ListDevices = false, };
        _homeService.Setup(i => i.AddMember(homeGuid.ToString(), loggedUser.Id.ToString(),
            token, args.Notifications, args.AddDevices, args.ListDevices));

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
        var home = new Home(homeGuid, "home", "calle", 1234, "32.9821", "87.98", 5, []);
        var token = "test_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner") { Id = Role.HomeOwner });
        loggedUser.IsIncomplete = false;
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser,
            "logoPath", 123456789, _modelValidator.Object);
        var model = new Modelo("Modelo");
        var device = new Camera(new CreateCameraArgs("camara", model, "prueba", ["path"], true, true),
            new DeviceType("camera"), loggedUser.OwnedCompany);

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
        var home = new Home(homeGuid, "home", "calle", 1234, "32.9821", "87.98", 5, []);
        var token = "test_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner") { Id = Role.HomeOwner });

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
        var home = new Home(homeGuid, "home", "calle", 1234, "32.9821", "87.98", 5, []);
        var token = "test_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner") { Id = Role.HomeOwner });
        loggedUser.Role.AddPermission(new Permit("ManageMembers") { Id = Permit.ManageMembers });
        var associatedHome =
            new AssociatedHome(loggedUser.Id, homeGuid, true);
        home.Members = [associatedHome];
        home.Members[0].AddPermit([new HomePermit(Guid.Parse("3410b141-f8f2-494f-b596-ba4dc8e3de10"), "AddDevice")]);

        var user = new User("Pedro", "Sanchez",
            "pedro@test.com", "4321", new Role("Member"));

        var args = new AddMemberArgs
        {
            Notifications = false,
            AddDevices = true,
            ListDevices = false
        };
        _homeService.Setup(i => i.AddMember(homeGuid.ToString(), user.Id.ToString(),
            token, args.Notifications, args.AddDevices, args.ListDevices));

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
        var home = new Home(homeGuid, "home", "calle", 1234, "32.9821", "87.98", 1, []);
        var token = "test_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("HomeOwner") { Id = Role.HomeOwner });
        loggedUser.Role.AddPermission(new Permit("ManageMembers") { Id = Permit.ManageMembers });
        var associatedHome =
            new AssociatedHome(loggedUser.Id, homeGuid, true);
        home.Members = [associatedHome];
        home.Members[0].AddPermit([new HomePermit(Guid.Parse("3410b141-f8f2-494f-b596-ba4dc8e3de10"), "AddDevice")]);

        var user = new User("Pedro", "Sanchez",
            "pedro@test.com", "4321", new Role("Member"));

        var args = new AddMemberArgs
        {
            Notifications = false,
            AddDevices = true,
            ListDevices = false
        };
        _homeService.Setup(i => i.AddMember(homeGuid.ToString(), user.Id.ToString(),
            token, args.Notifications, args.AddDevices, args.ListDevices));

        try
        {
            // Act
            var result =
                _homeController.AddMember(homeGuid.ToString(), token, user.Id.ToString(), args) as
                    OkResult;
        }
        catch (InvalidOperationException ex)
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

        _homeService.Setup(i => i.GetMembers(homeGuid.ToString(), token))
            .Returns([]);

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
        var home = new Home(homeGuid, "home", "calle", 1234, "32.9821", "87.98", 5, []);
        var token = "test_token";
        _homeService.Setup(i => i.GetMembers(homeGuid.ToString(), token))
            .Returns([]);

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
        var home = new Home(homeGuid, "home", "calle", 1234, "32.9821", "87.98", 5, []);
        var token = "test_token";
        var loggedUser = new User("Juan", "Perez",
            "juan@test.com", "1234", new Role("Owner"));
        loggedUser.Role.AddPermission(new Permit("ManageMembers") { Id = Permit.ManageMembers });
        _homeService.Setup(i => i.GetMembers(homeGuid.ToString(), token))
            .Returns([]);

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
        var home = new Home(homeGuid, "home", "calle", 1234, "32.9821", "87.98", 5, []);
        var token = "test_token";
        var loggedUser = new User("Juan", "Perez",
            "juan@test.com", "1234", new Role("Owner"));
        var otherUser = new User("Pedro", "Perez",
            "Pedro@test.com", "1234", new Role("Member"));
        loggedUser.Role.AddPermission(new Permit("ManageMembers") { Id = Permit.ManageMembers });

        var associatedHome =
            new AssociatedHome(loggedUser.Id, homeGuid, true);

        var associatedHome2 =
            new AssociatedHome(otherUser.Id, homeGuid, false);
        home.Members = [associatedHome, associatedHome2];

        var memberDto1 = new MemberInfoDto(loggedUser, associatedHome.Permits!);
        var memberDto2 = new MemberInfoDto(otherUser, associatedHome2.Permits!);

        _homeService.Setup(i => i.GetMembers(homeGuid.ToString(), token))
            .Returns([memberDto1, memberDto2]);

        // Act
        var result = _homeController.GetMembers(homeGuid.ToString(), token) as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(2, (result.Value as List<MemberInfoDto>).Count);
        Assert.AreEqual("Juan", (result.Value as List<MemberInfoDto>)[0].Name);
        Assert.AreEqual("Pedro", (result.Value as List<MemberInfoDto>)[1].Name);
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

        _homeService.Setup(i => i.GetDevices(homeGuid.ToString(), token, string.Empty))
            .Returns([]);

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
        var home = new Home(homeGuid, "home", "calle", 1234, "32.9821", "87.98", 5, []);
        var token = "test_token";
        _homeService.Setup(i => i.GetDevices(homeGuid.ToString(), token, string.Empty))
            .Returns([]);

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
        var home = new Home(homeGuid, "home", "calle", 1234, "32.9821", "87.98", 5, []);
        var token = "test_token";
        var loggedUser = new User("Juan", "Perez",
            "juan@test.com", "1234", new Role("Owner"));
        loggedUser.Role.AddPermission(new Permit("ManageDevices") { Id = Permit.ManageDevices });
        loggedUser.IsIncomplete = false;
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser,
            "logoPath", 123456789, _modelValidator.Object);
        _homeService.Setup(i => i.GetDevices(homeGuid.ToString(), token, string.Empty))
            .Returns([]);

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
        var home = new Home(homeGuid, "home", "calle", 1234, "32.9821", "87.98", 5, []);
        var token = "test_token";
        var loggedUser = new User("Juan", "Perez",
            "juan@test.com", "1234", new Role("Owner"));
        loggedUser.Role.AddPermission(new Permit("ManageDevices") { Id = Permit.ManageDevices });

        loggedUser.IsIncomplete = false;
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser,
            "logoPath", 123456789, _modelValidator.Object);
        var model = new Modelo("Modelo");
        var device = new Camera(new CreateCameraArgs("camara", model, "prueba", ["path"], true, true),
            new DeviceType("camera"), loggedUser.OwnedCompany);
        var associatedHome =
            new AssociatedHome(loggedUser.Id, homeGuid, true);
        var associatedDevice = new AssociatedDevice(device.Id, homeGuid, device.Name!);
        home.AssociatedDevices = [associatedDevice];
        home.Members = [associatedHome];
        home.Members[0].AddPermit([new HomePermit(Guid.Parse("3410b141-f8f2-494f-b596-ba4dc8e3de10"), "AddDevice")]);

        var deviceDto =
            new DeviceHomeItemDto(device.Name!, associatedDevice.HardwareId.ToString(), device.Model.ModeloValue!,
                device.Name!, device.Photos![0],
                associatedDevice.IsConnected, associatedDevice.State);

        _homeService.Setup(i => i.GetDevices(homeGuid.ToString(), token, string.Empty))
            .Returns([deviceDto]);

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
        var home = new Home(homeGuid, "home", "calle", 1234, "32.9821", "87.98", 5, []);
        var token = "test_token";
        var loggedUser = new User("Juan", "Perez",
            "juan@test.com", "1234", new Role("Owner"));
        loggedUser.Role.AddPermission(new Permit("ManageDevices") { Id = Permit.ManageDevices });
        loggedUser.IsIncomplete = false;
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser,
            "logoPath", 123456789, _modelValidator.Object);
        var model = new Modelo("Modelo");
        var device = new Camera(new CreateCameraArgs("camara", model, "prueba", ["path"], true, true),
            new DeviceType("camera"), loggedUser.OwnedCompany);
        var associatedHome = new AssociatedHome(loggedUser.Id, homeGuid, false);
        var associatedDevice = new AssociatedDevice(device.Id, homeGuid, device.Name!);
        home.AssociatedDevices = [associatedDevice];
        home.Members = [associatedHome];
        _homeService.Setup(i => i.GetDevices(homeGuid.ToString(), token, string.Empty))
            .Returns([]);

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
        var home = new Home(homeGuid, "home", "calle", 1234, "32.9821", "87.98", 5, []);
        var associatedHome =
            new AssociatedHome(loggedUser.Id, homeGuid, true);
        home.Members = [associatedHome];
        home.Members[0].AddPermit([new HomePermit(Guid.Parse("3410b141-f8f2-494f-b596-ba4dc8e3de10"), "AddDevice")]);
        _homeService.Setup(i => i.ReceivesNotifications(homeGuid.ToString(), token, userGuid));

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
        var home = new Home(homeGuid, "home", "calle", 1234, "32.9821", "87.98", 5, []);
        var associatedHome =
            new AssociatedHome(loggedUser.Id, homeGuid, true);
        var associateHomeUser =
            new AssociatedHome(user.Id, homeGuid, false);
        home.Members = [associateHomeUser, associatedHome];
        _homeService.Setup(i => i.ReceivesNotifications(homeGuid.ToString(), token, user.Id.ToString()));
        home.Members[0].AddPermit([new HomePermit(Guid.Parse("3410b141-f8f2-494f-b596-ba4dc8e3de10"), "AddDevice")]);
        home.Members[1].AddPermit([new HomePermit(Guid.Parse("3410b141-f8f2-494f-b596-ba4dc8e3de10"), "AddDevice")]);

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
        var home = new Home(homeGuid, "home", "calle", 1234, "32.9821", "87.98", 5, []);
        var associatedHome =
            new AssociatedHome(loggedUser.Id, homeGuid, true);
        home.Members = [associatedHome];
        home.Members[0].AddPermit([new HomePermit(Guid.Parse("3410b141-f8f2-494f-b596-ba4dc8e3de10"), "AddDevice")]);

        _homeService.Setup(i => i.ReceivesNotifications(homeGuid.ToString(), token, user.Id.ToString()));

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

    [TestMethod]
    public void ChangeAlias_ReturnOk_WhenDataIsCorrect()
    {
        var homeGuid = Guid.NewGuid();
        var token = Guid.NewGuid();
        var hardwareId = Guid.NewGuid();
        var alias = "new alias";

        _homeService.Setup(i => i.ChangeAlias(hardwareId.ToString(), token.ToString(), alias.ToString()));

        var result =
            _homeController.ChangeAlias(token.ToString(), hardwareId.ToString(),
                alias) as OkResult;

        Assert.AreEqual(200, result!.StatusCode);
    }

    [TestMethod]
    public void AddDeviceToRoom_ReturnOk_WhenDataIsCorrect()
    {
        var homeGuid = Guid.NewGuid();
        var token = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var deviceId = Guid.NewGuid();

        _homeService.Setup(i =>
            i.AddDeviceToRoom(homeGuid.ToString(), "Living Room", deviceId.ToString(), token.ToString()));

        var result =
            _homeController.AddDeviceToRoom(homeGuid.ToString(), "Living Room", token.ToString(), deviceId.ToString())
                as OkResult;

        Assert.AreEqual(200, result!.StatusCode);
    }

    [TestMethod]
    public void GetUserHomes_ReturnOk_WhenDataIsCorrect()
    {
        var token = Guid.NewGuid().ToString();
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        var userGuid = user.Id;
        var homeGuid = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.Parse(homeGuid),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            1,
            [
            ]);
        var associatedHome = new AssociatedHome(userGuid, Guid.Parse(homeGuid), true);
        user.AssociatedHomes.Add(associatedHome);
        home.Members.Add(associatedHome);
        var homedata = new HomeDataDto(home);

        _homeService.Setup(x => x.GetUserHomes(token)).Returns([homedata]);

        var result = _homeController.GetUserHomes(token) as OkObjectResult;

        Assert.AreEqual(200, result!.StatusCode);
    }
}
