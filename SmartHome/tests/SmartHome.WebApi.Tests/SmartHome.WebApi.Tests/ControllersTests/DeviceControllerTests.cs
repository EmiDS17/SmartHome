using FluentAssertions;
using Microsoft.AspNetCore.Mvc;

using Microsoft.Extensions.Caching.Memory;

using Moq;
using SmartHome.BusinessLogic.Companies;
using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Devices;
using SmartHome.BusinessLogic.Devices.DTOs;
using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.BusinessLogic.Homes;
using SmartHome.BusinessLogic.Homes.Entities;
using SmartHome.BusinessLogic.Sessions;
using SmartHome.BusinessLogic.Users.Entities;

using SmartHome.BusinessLogic.Users.Repositories;

using SmartHome.BusinessLogic.Utility;

using SmartHome.BusinessLogic.Utility.Exceptions;
using SmartHome.WebApi.Controllers;

namespace SmartHome.WebApi.Tests.ControllersTests;

[TestClass]
public class DeviceControllerTests
{
    private DeviceController? _controller;
    private Mock<IDeviceRepository> _deviceRepositoryMock = null;
    private Mock<ISessionRepository> _sessionRepositoryMock = null;
    private Mock<ICompanyRepository> _companyRepositoryMock = null;

    private Mock<IHomeRepository> _homeRepositoryMock = null;
    private Mock<IUserRepository> _userRepositoryMock = null;

    private Mock<IMemoryCache>? _cacheMock;

    private DeviceService? _deviceService;

    [TestInitialize]
    public void Setup()
    {
        _deviceRepositoryMock = new Mock<IDeviceRepository>();
        _sessionRepositoryMock = new Mock<ISessionRepository>();
        _companyRepositoryMock = new Mock<ICompanyRepository>();

        _homeRepositoryMock = new Mock<IHomeRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _deviceService = new DeviceService(_deviceRepositoryMock.Object, _sessionRepositoryMock.Object,
            _companyRepositoryMock.Object, _homeRepositoryMock.Object, _userRepositoryMock.Object);
        _controller = new DeviceController(_deviceService);
        _cacheMock = new Mock<IMemoryCache>();
        _controller = new DeviceController(_deviceService, _cacheMock.Object);
    }

    [TestMethod]
    public void RegisterCamera_ShouldReturnOk_WhenRegistrationIsSuccessfull()
    {
        // Arrange
        var createCameraArgs = new CreateCameraArgs("Nombre", "Modelo", "descripción", ["foto1", "foto2"], true, true);
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCamera, Name = "CreateCamera" });
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCompany, Name = "CreateCompany" });
        loggedUser.IsIncomplete = false;
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser, "logoPath", 123456789);

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _deviceRepositoryMock.Setup(i => i.AddDevice(It.IsAny<Device>()));
        _deviceRepositoryMock.Setup(i => i.GetDeviceTypeById(DeviceType.Camera)).Returns(new DeviceType("Camera"));
        _companyRepositoryMock.Setup(i => i.UpdateCompany(It.IsAny<Company>()));

        // Act
        var result = _controller.RegisterCamera(token, createCameraArgs) as OkResult;

        // Assert
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public void RegisterCamera_ShouldReturnError_WhenUserNotHaveCompanyOwned()
    {
        // Arrange
        var createCameraArgs = new CreateCameraArgs("Nombre", "Modelo", "descripción", ["foto1", "foto2"], true, true);
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCamera, Name = "CreateCamera" });
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCompany, Name = "CreateCompany" });
        loggedUser.IsIncomplete = false;

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _deviceRepositoryMock.Setup(i => i.AddDevice(It.IsAny<Device>()));
        _companyRepositoryMock.Setup(i => i.UpdateCompany(It.IsAny<Company>()));
        _deviceRepositoryMock.Setup(i => i.GetDeviceTypeById(DeviceType.Camera)).Returns(new DeviceType("Camera"));

        try
        {
            // Act
            var result = _controller.RegisterCamera(token, createCameraArgs) as OkResult;
        }
        catch (ArgumentException err)
        {
            // Assert
            Assert.AreEqual("Device company cannot be null (Parameter 'company')", err.Message);
        }
    }

    [TestMethod]
    public void RegisterCamera_ShouldReturnError_WhenUserNotHavePermissions()
    {
        // Arrange
        var createCameraArgs = new CreateCameraArgs("Nombre", "Modelo", "descripción", null, true, true);
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCompany, Name = "CreateCompany" });
        loggedUser.IsIncomplete = false;

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _deviceRepositoryMock.Setup(i => i.AddDevice(It.IsAny<Device>()));
        _companyRepositoryMock.Setup(i => i.UpdateCompany(It.IsAny<Company>()));

        try
        {
            // Act
            var result = _controller.RegisterCamera(token, createCameraArgs) as OkResult;
        }
        catch (PermissionDeniedException err)
        {
            // Assert
            Assert.AreEqual("You do not have permission to register a camera", err.Message);
        }
    }

    [TestMethod]
    public void RegisterCamera_ShouldReturnError_WhenUserIsIncomplete()
    {
        // Arrange
        var createCameraArgs = new CreateCameraArgs("Nombre", "Modelo", "descripción", ["foto1", "foto2"], true, true);
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCamera, Name = "CreateCamera" });
        loggedUser.IsIncomplete = true;

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _deviceRepositoryMock.Setup(i => i.AddDevice(It.IsAny<Device>()));
        _companyRepositoryMock.Setup(i => i.UpdateCompany(It.IsAny<Company>()));

        try
        {
            // Act
            var result = _controller.RegisterCamera(token, createCameraArgs) as OkResult;
        }
        catch (InvalidOperationException err)
        {
            // Assert
            Assert.AreEqual("You need to complete your account in order to register a camera", err.Message);
        }
    }

    [TestMethod]
    public void RegisterSensor_ShouldReturnOk_WhenRegistrationIsSuccessfull()
    {
        // Arrange
        var createSensorArgs = new CreateSensorArgs("Nombre", "Modelo", "descripción", ["foto1", "foto2"]);
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateSensor, Name = "CreateSensor" });
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCompany, Name = "CreateCompany" });
        loggedUser.IsIncomplete = false;
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser, "logoPath", 123456789);

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _deviceRepositoryMock.Setup(i => i.AddDevice(It.IsAny<Device>()));
        _deviceRepositoryMock.Setup(i => i.GetDeviceTypeById(DeviceType.Sensor)).Returns(new DeviceType("Sensor"));
        _companyRepositoryMock.Setup(i => i.UpdateCompany(It.IsAny<Company>()));

        // Act
        var result = _controller.RegisterSensor(token, createSensorArgs) as OkResult;

        // Assert
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public void RegisterSensor_ShouldReturnError_WhenUserNotHaveCompanyOwned()
    {
        // Arrange
        var createSensorArgs = new CreateSensorArgs("Nombre", "Modelo", "descripción", ["foto1", "foto2"]);
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateSensor, Name = "CreateCamera" });
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCompany, Name = "CreateCompany" });
        loggedUser.IsIncomplete = false;

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _deviceRepositoryMock.Setup(i => i.AddDevice(It.IsAny<Device>()));
        _deviceRepositoryMock.Setup(i => i.GetDeviceTypeById(DeviceType.Sensor)).Returns(new DeviceType("Sensor"));
        _companyRepositoryMock.Setup(i => i.UpdateCompany(It.IsAny<Company>()));

        try
        {
            // Act
            var result = _controller.RegisterSensor(token, createSensorArgs) as OkResult;
        }
        catch (ArgumentException err)
        {
            // Assert
            Assert.AreEqual("Device company cannot be null (Parameter 'company')", err.Message);
        }
    }

    [TestMethod]
    public void RegisterSensor_ShouldReturnError_WhenUserNotHavePermissions()
    {
        // Arrange
        var createSensorArgs = new CreateSensorArgs("Nombre", "Modelo", "descripción", ["foto1", "foto2"]);
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCompany, Name = "CreateCompany" });
        loggedUser.IsIncomplete = false;

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _deviceRepositoryMock.Setup(i => i.AddDevice(It.IsAny<Device>()));
        _companyRepositoryMock.Setup(i => i.UpdateCompany(It.IsAny<Company>()));

        try
        {
            // Act
            var result = _controller.RegisterSensor(token, createSensorArgs) as OkResult;
        }
        catch (PermissionDeniedException err)
        {
            // Assert
            Assert.AreEqual("You do not have permission to register a sensor", err.Message);
        }
    }

    [TestMethod]
    public void RegisterSensor_ShouldReturnError_WhenUserIsIncomplete()
    {
        // Arrange
        var createSensorArgs = new CreateSensorArgs("Nombre", "Modelo", "descripción", ["foto1", "foto2"]);
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateSensor, Name = "CreateSensor" });
        loggedUser.IsIncomplete = true;

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _deviceRepositoryMock.Setup(i => i.AddDevice(It.IsAny<Device>()));
        _companyRepositoryMock.Setup(i => i.UpdateCompany(It.IsAny<Company>()));

        try
        {
            // Act
            var result = _controller.RegisterSensor(token, createSensorArgs) as OkResult;
        }
        catch (InvalidOperationException err)
        {
            // Assert
            Assert.AreEqual("You need to complete your account in order to register a sensor", err.Message);
        }
    }

    [TestMethod]

    public void SendNotification_ShouldReturnError_WhenHardwareIsnRegistered()
    {
        var camera = new Camera("name", "model", "description", new DeviceType("Camera"), ["./photo1", "./photo2"],
            new Company("company", new User("John", "Doe", "email@a", "password", new Role("CompanyOwner")),
                "./logo", 123456789), true, true);
        var user = new User("John", "Doe", "email@a", "password", new Role("CompanyOwner"));
        var homeid = Guid.NewGuid();
        var home = new Home(homeid, "AddressStret", 1512, "2152", "1234", 2,
            new List<AssociatedHome>([new AssociatedHome(user.Id, homeid, [], true)]));
        var associatedDevice = new AssociatedDevice(camera.Id, homeid);
        associatedDevice.IsConnected = true;
        var hardwareId = associatedDevice.HardwareId;

        home.AssociatedDevices.Add(associatedDevice);

        _homeRepositoryMock.Setup(x => x.GetHomeByHardware(It.IsAny<Guid>())).Returns(() => null!);

        var act = () => _controller.SendNotification(hardwareId.ToString(), NotificationTypes.MovementDetected);

        act.Should().Throw<ArgumentException>("Theeee device is not associated with any home");
    }

    [TestMethod]
    public void SendNotification_ShouldReturnError_WhenHardwareIsNotConnected()
    {
        var camera = new Camera("name", "model", "description", new DeviceType("Camera"), ["./photo1", "./photo2"],
            new Company("company", new User("John", "Doe", "email@a", "password", new Role("CompanyOwner")),
                "./logo", 123456789), true, true);
        var user = new User("John", "Doe", "email@a", "password", new Role("CompanyOwner"));
        var homeid = Guid.NewGuid();
        var home = new Home(homeid, "AddressStret", 1512, "2152", "1234", 2,
            new List<AssociatedHome>([new AssociatedHome(user.Id, homeid, [], true)]));
        var associatedDevice = new AssociatedDevice(camera.Id, homeid);
        associatedDevice.IsConnected = false;
        var hardwareId = associatedDevice.HardwareId;

        home.AssociatedDevices.Add(associatedDevice);

        _homeRepositoryMock.Setup(x => x.GetHomeByHardware(It.IsAny<Guid>())).Returns(home);

        var act = () => _controller.SendNotification(hardwareId.ToString(), NotificationTypes.MovementDetected);

        act.Should().Throw<Exception>("The device is not connected");
    }

    [TestMethod]
    public void SendNotification_ShouldReturOk_WhenNotificationIsSended()
    {
        var camera = new Camera("name", "model", "description", new DeviceType("Camera"), ["./photo1", "./photo2"],
            new Company("company", new User("John", "Doe", "email@a", "password", new Role("CompanyOwner")),
                "./logo", 123456789), true, true);
        var user = new User("John", "Doe", "email@a", "password", new Role("CompanyOwner"));
        var homeid = Guid.NewGuid();
        var home = new Home(homeid, "AddressStret", 1512, "2152", "1234", 2,
            new List<AssociatedHome>([new AssociatedHome(user.Id, homeid, [], true)]));
        var associatedDevice = new AssociatedDevice(camera.Id, homeid);
        associatedDevice.IsConnected = true;
        var hardwareId = associatedDevice.HardwareId;

        home.AssociatedDevices.Add(associatedDevice);

        _homeRepositoryMock.Setup(x => x.GetHomeByHardware(It.IsAny<Guid>())).Returns(home);

        var act = () => _controller.SendNotification(hardwareId.ToString(), NotificationTypes.MovementDetected);

        act.Should().NotThrow<Exception>();

    public void GetPaginatedFilteredDevices_ShouldReturnOk_WhenDevicesFound()
    {
        // Arrange
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez",
            "juan@test.com", "1234", new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateSensor, Name = "CreateSensor" });
        loggedUser.IsIncomplete = true;

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        List<Device> devices =
            [
                new Camera("Camera 1", "Model 1", "Description 1", new DeviceType("camera"), ["photo1"], new Company("company", loggedUser, "path", 123), true, true),
                new Camera("Camera 2", "Model 1", "Description 1", new DeviceType("camera"), ["photo2"], new Company("company", loggedUser, "path", 123), true, true),
            ];
        _deviceRepositoryMock.Setup(s => s.GetAll()).Returns(devices);

        // Act
        var result = _controller.GetPaginatedFilteredDevices(token, new DeviceFilters(), 1, 10) as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);
        var returnedDevices = result.Value as PaginatedResult<DeviceItemDto>;
        Assert.AreEqual(2, returnedDevices.Records.Count);
    }

    [TestMethod]
    public void GetPaginatedFilteredDevices_ShouldReturnNotFound_WhenNoDevicesFound()
    {
        // Arrange
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez",
            "juan@test.com", "1234", new Role("CompanyOwner"));
        _sessionRepositoryMock.Setup(u => u.GetSessionByToken(token)).Returns(new Session(token, loggedUser));
        _deviceRepositoryMock.Setup(s => s.GetAll()).Returns([]);

        // Act
        var result = _controller.GetPaginatedFilteredDevices(token, new DeviceFilters(), 1, 10) as NotFoundObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(404, result.StatusCode);
        Assert.AreEqual("No devices found for the given filters and pagination.", result.Value);
    }

    [TestMethod]
    public void GetDeviceTypes_ShouldReturnOk_WhenDeviceTypesFound()
    {
        // Arrange
        var deviceTypes = new List<DeviceType> { new DeviceType("Sensor"), new DeviceType("Camera") };
        _deviceRepositoryMock.Setup(s => s.GetDeviceTypes()).Returns(deviceTypes);

        object cacheValue;
        _cacheMock.Setup(c => c.TryGetValue(It.IsAny<object>(), out cacheValue)).Returns(false);

        var cacheEntryMock = new Mock<ICacheEntry>();
        _cacheMock.Setup(c => c.CreateEntry(It.IsAny<object>())).Returns(cacheEntryMock.Object);

        // Act
        var result = _controller.GetDeviceTypes() as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);
        var returnedDeviceTypes = result.Value as List<string>;
        Assert.AreEqual(2, returnedDeviceTypes.Count);
    }

    [TestMethod]
    public void GetDeviceTypes_ShouldReturnFromCache_WhenCacheIsNotEmpty()
    {
        // Arrange
        var deviceTypes = new List<string> { "Sensor", "Camera" };

        object cachedDeviceTypes = deviceTypes;

        _cacheMock.Setup(c => c.TryGetValue("deviceTypes", out cachedDeviceTypes)).Returns(true);

        // Act
        var result = _controller.GetDeviceTypes() as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);
        var returnedDeviceTypes = result.Value as List<string>;
        Assert.AreEqual(2, returnedDeviceTypes.Count);

        _deviceRepositoryMock.Verify(s => s.GetDeviceTypes(), Times.Never);
    }

    [TestMethod]
    public void GetDeviceTypes_ShouldReturnNotFound_WhenNoDeviceTypesFound()
    {
        // Arrange
        _deviceRepositoryMock.Setup(s => s.GetDeviceTypes()).Returns([]);

        object cacheValue;
        _cacheMock.Setup(c => c.TryGetValue(It.IsAny<object>(), out cacheValue)).Returns(false);

        // Act
        var result = _controller.GetDeviceTypes() as NotFoundObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(404, result.StatusCode);
        Assert.AreEqual("No device types found.", result.Value);

    }
}
