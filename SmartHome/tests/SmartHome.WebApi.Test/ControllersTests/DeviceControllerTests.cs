using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using ModeloValidador.Abstracciones;
using Moq;
using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Devices;
using SmartHome.BusinessLogic.Devices.DTOs;
using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.BusinessLogic.Utility;
using SmartHome.BusinessLogic.Utility.Exceptions;
using SmartHome.WebApi.Controllers;

namespace SmartHome.WebApi.Test.ControllersTests;

[TestClass]
public class DeviceControllerTests
{
    private DeviceController _controller = null!;
    private Mock<IMemoryCache> _cacheMock = null!;
    private Mock<IDeviceService> _deviceService = null!;
    private Mock<IModeloValidador> _modelValidator = null!;

    [TestInitialize]
    public void Setup()
    {
        _cacheMock = new Mock<IMemoryCache>();
        _deviceService = new Mock<IDeviceService>(MockBehavior.Strict);
        _controller = new DeviceController(_deviceService.Object, _cacheMock.Object);
        _modelValidator = new Mock<IModeloValidador>(MockBehavior.Strict);
    }

    [TestMethod]
    public void RegisterCamera_ShouldReturnOk_WhenRegistrationIsSuccessful()
    {
        // Arrange
        var model = new Modelo("Modelo");
        var createCameraArgs = new CreateCameraArgs("Nombre", model, "descripción", ["foto1", "foto2"], true, true);
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCamera, Name = "CreateCamera" });
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCompany, Name = "CreateCompany" });
        loggedUser.IsIncomplete = false;
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser,
            "logoPath", 123456789, "validador");
        _deviceService.Setup(i => i.RegisterCamera(token, createCameraArgs, It.IsAny<string>()));

        // Act
        var result = _controller.RegisterCamera(token, createCameraArgs) as OkResult;

        // Assert
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public void RegisterCamera_ShouldReturnError_WhenUserNotHaveCompanyOwned()
    {
        // Arrange
        var model = new Modelo("Modelo");
        var createCameraArgs = new CreateCameraArgs("Nombre", model, "descripción", ["foto1", "foto2"], true, true);
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCamera, Name = "CreateCamera" });
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCompany, Name = "CreateCompany" });
        loggedUser.IsIncomplete = false;

        _deviceService.Setup(i => i.RegisterCamera(token, createCameraArgs, It.IsAny<string>()));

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
        var model = new Modelo("Modelo");
        var createCameraArgs = new CreateCameraArgs("Nombre", model, "descripción", null, true, true);
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCompany, Name = "CreateCompany" });
        loggedUser.IsIncomplete = false;
        _deviceService.Setup(i => i.RegisterCamera(token, createCameraArgs, It.IsAny<string>()));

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
        var model = new Modelo("Modelo");
        var createCameraArgs = new CreateCameraArgs("Nombre", model, "descripción", ["foto1", "foto2"], true, true);
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCamera, Name = "CreateCamera" });
        loggedUser.IsIncomplete = true;

        _deviceService.Setup(i => i.RegisterCamera(token, createCameraArgs, It.IsAny<string>()));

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
    public void RegisterWindowSensor_ShouldReturnOk_WhenRegistrationIsSuccessful()
    {
        // Arrange
        var model = new Modelo("Modelo");
        var createSensorArgs = new CreateWindowSensorArgs("Nombre", model, "descripción", ["foto1", "foto2"]);
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateWindowSensor, Name = "CreateSensor" });
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCompany, Name = "CreateCompany" });
        loggedUser.IsIncomplete = false;
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser,
            "logoPath", 123456789, "validador");
        _deviceService.Setup(i => i.RegisterWindowSensor(token, createSensorArgs, It.IsAny<string>()));

        // Act
        var result = _controller.RegisterWindowSensor(token, createSensorArgs) as OkResult;

        // Assert
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public void RegisterMovementSensor_ShouldReturnOk_WhenRegistrationIsSuccessful()
    {
        // Arrange
        var model = new Modelo("Modelo");
        var createMovementSensorArgs = new CreateMovementSensorArgs("Nombre", model, "descripción", ["foto1", "foto2"]);
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateMovementSensor, Name = "CreateMovementSensor" });
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCompany, Name = "CreateCompany" });
        loggedUser.IsIncomplete = false;
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser,
            "logoPath", 123456789, "validador");
        _deviceService.Setup(i => i.RegisterMovementSensor(token, createMovementSensorArgs, It.IsAny<string>()));

        // Act
        var result = _controller.RegisterMovementSensor(token, createMovementSensorArgs) as OkResult;

        // Assert
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public void RegisterLamp_ShouldReturnOk_WhenRegistrationIsSuccessful()
    {
        // Arrange
        var model = new Modelo("Modelo");
        var lampArgs = new CreateLampArgs("Nombre", model, "descripción", ["foto1", "foto2"]);
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateLamp, Name = "CreateLamp" });
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCompany, Name = "CreateCompany" });
        loggedUser.IsIncomplete = false;
        loggedUser.OwnedCompany = new Company("Company 1", loggedUser,
            "logoPath", 123456789, "validador");
        _deviceService.Setup(i => i.RegisterLamp(token, lampArgs, It.IsAny<string>()));

        // Act
        var result = _controller.RegisterLamp(token, lampArgs) as OkResult;

        // Assert
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public void RegisterWindowSensor_ShouldReturnError_WhenUserNotHaveCompanyOwned()
    {
        // Arrange
        var model = new Modelo("Modelo");
        var createSensorArgs = new CreateWindowSensorArgs("Nombre", model, "descripción", ["foto1", "foto2"]);
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateWindowSensor, Name = "CreateCamera" });
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCompany, Name = "CreateCompany" });
        loggedUser.IsIncomplete = false;
        _deviceService.Setup(i => i.RegisterWindowSensor(token, createSensorArgs, It.IsAny<string>()));

        try
        {
            // Act
            var result = _controller.RegisterWindowSensor(token, createSensorArgs) as OkResult;
        }
        catch (ArgumentException err)
        {
            // Assert
            Assert.AreEqual("Device company cannot be null (Parameter 'company')", err.Message);
        }
    }

    [TestMethod]
    public void RegisterWindowSensor_ShouldReturnError_WhenUserNotHavePermissions()
    {
        // Arrange
        var model = new Modelo("Modelo");
        var createSensorArgs = new CreateWindowSensorArgs("Nombre", model, "descripción", ["foto1", "foto2"]);
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCompany, Name = "CreateCompany" });
        loggedUser.IsIncomplete = false;
        _deviceService.Setup(i => i.RegisterWindowSensor(token, createSensorArgs, It.IsAny<string>()));

        try
        {
            // Act
            var result = _controller.RegisterWindowSensor(token, createSensorArgs) as OkResult;
        }
        catch (PermissionDeniedException err)
        {
            // Assert
            Assert.AreEqual("You do not have permission to register a window sensor", err.Message);
        }
    }

    [TestMethod]
    public void RegisterWindowSensor_ShouldReturnError_WhenUserIsIncomplete()
    {
        // Arrange
        var model = new Modelo("Modelo");
        var createSensorArgs = new CreateWindowSensorArgs("Nombre", model, "descripción", ["foto1", "foto2"]);
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateWindowSensor, Name = "CreateSensor" });
        loggedUser.IsIncomplete = true;
        _deviceService.Setup(i => i.RegisterWindowSensor(token, createSensorArgs, It.IsAny<string>()));

        try
        {
            // Act
            var result = _controller.RegisterWindowSensor(token, createSensorArgs) as OkResult;
        }
        catch (InvalidOperationException err)
        {
            // Assert
            Assert.AreEqual("You need to complete your account in order to register a window sensor", err.Message);
        }
    }

    [TestMethod]
    public void SendNotification_ShouldReturOk_WhenNotificationIsSended()
    {
        var hardwareId = Guid.NewGuid().ToString();
        _deviceService.Setup(x => x.SendNotification(It.IsAny<string>(), It.IsAny<NotificationTypes>())).Verifiable();
        var act = () =>
            _controller.SendNotification(hardwareId.ToString(), NotificationTypes.MovementDetected) as OkObjectResult;

        Assert.IsNotNull(act);
    }

    [TestMethod]
    public void GetPaginatedFilteredDevices_ShouldReturnOk_WhenDevicesFound()
    {
        // Arrange
        var token = "valid_token";
        var loggedUser = new User("Juan", "Perez",
            "juan@test.com", "1234", new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateWindowSensor, Name = "CreateCamera" });
        loggedUser.IsIncomplete = true;

        var page = 1;
        var pageSize = 10;
        var filters = new DeviceFilters();
        var model = new Modelo("Modelo");
        List<Device> devices =
        [
            new Camera("Camera 1", model, "Description 1", new DeviceType("camera"), ["photo1"],
                new Company("company", loggedUser, "path", 123, "validador"),
                true, true),
            new Camera("Camera 2", model, "Description 1", new DeviceType("camera"), ["photo2"],
                new Company("company", loggedUser, "path", 123, "validador"),
                true, true),
        ];

        var devicesToReturn = devices.Select(d => new DeviceItemDto(d.Id.ToString(),
            d.Name!, d.Model.Value, d.Photos![0], d.Company!.Name!)).ToList();

        var paginatedDevices = new PaginatedResult<DeviceItemDto>
        {
            PageNumber = page,
            PageSize = pageSize,
            Records = devicesToReturn
        };

        _deviceService.Setup(i => i.GetPaginatedDevices(token, filters, page, pageSize))
            .Returns(paginatedDevices);

        // Act
        var result = _controller.GetPaginatedFilteredDevices(token, filters, page, pageSize) as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);
        var returnedDevices = result.Value as PaginatedResult<DeviceItemDto>;
        Assert.AreEqual(2, returnedDevices!.Records.Count);
    }

    [TestMethod]
    public void GetDeviceTypes_ShouldReturnOk_WhenDeviceTypesFound()
    {
        // Arrange
        var deviceTypes = new List<string> { "Sensor", "Camera" };

        object cacheValue;
        _cacheMock.Setup(c => c.TryGetValue(It.IsAny<object>(), out cacheValue)).Returns(false);

        var cacheEntryMock = new Mock<ICacheEntry>();
        _cacheMock.Setup(c => c.CreateEntry(It.IsAny<object>())).Returns(cacheEntryMock.Object);
        _deviceService.Setup(i => i.GetDeviceTypes())
            .Returns(deviceTypes);

        // Act
        var result = _controller.GetDeviceTypes() as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);
        var returnedDeviceTypes = result.Value as List<string>;
        Assert.AreEqual(deviceTypes.Count, returnedDeviceTypes!.Count);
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
    }

    [TestMethod]
    public void GetDeviceTypes_ShouldReturnNotFound_WhenNoDeviceTypesFound()
    {
        // Arrange
        object cacheValue;
        _cacheMock.Setup(c => c.TryGetValue(It.IsAny<object>(), out cacheValue)).Returns(false);

        _deviceService.Setup(i => i.GetDeviceTypes())
            .Returns([]);

        // Act
        var result = _controller.GetDeviceTypes() as NotFoundObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(404, result.StatusCode);
        Assert.AreEqual("No device types found.", result.Value);
    }

    [TestMethod]
    public void Disconnect_ShouldReturnOk_WhenDeviceIsDisconnected()
    {
        // Arrange
        var hardwareId = Guid.NewGuid().ToString();
        _deviceService.Setup(i => i.DisconnectDevice(hardwareId)).Verifiable();

        // Act
        var result = _controller.DisconnectDevice(hardwareId) as OkResult;

        // Assert
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public void Connect_ShouldReturnOk_WhenDeviceIsConnected()
    {
        // Arrange
        var hardwareId = Guid.NewGuid().ToString();
        _deviceService.Setup(i => i.ConnectDevice(hardwareId)).Verifiable();

        // Act
        var result = _controller.ConnectDevice(hardwareId) as OkResult;

        // Assert
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public void ChangeState_ShouldReturnOk_WhenStateIsChanged()
    {
        // Arrange
        var hardwareId = Guid.NewGuid().ToString();
        var state = DeviceState.Close;
        _deviceService.Setup(i => i.ChangeState(hardwareId, state)).Verifiable();

        // Act
        var result = _controller.ChangeState(hardwareId, state) as OkResult;

        // Assert
        Assert.IsNotNull(result);
    }
}
