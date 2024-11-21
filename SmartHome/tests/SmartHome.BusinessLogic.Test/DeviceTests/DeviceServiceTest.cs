using System.Linq.Expressions;
using System.Security.Authentication;
using FluentAssertions;
using ModeloValidador.Abstracciones;
using Moq;
using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Companies.Repositories;
using SmartHome.BusinessLogic.Devices;
using SmartHome.BusinessLogic.Devices.DTOs;
using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.BusinessLogic.Homes.Entities;
using SmartHome.BusinessLogic.Homes.Repositories;
using SmartHome.BusinessLogic.Sessions.Entities;
using SmartHome.BusinessLogic.Sessions.Repositories;
using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.BusinessLogic.Users.Repositories;
using SmartHome.BusinessLogic.Utility.AssemblyLoaders;
using SmartHome.BusinessLogic.Utility.Exceptions;

namespace SmartHome.BusinessLogic.Test.DeviceTests;

[TestClass]
public class DeviceServiceTest
{
    private Mock<IDeviceRepository> _deviceRepository = null!;
    private Mock<ISessionRepository> _sessionRepository = null!;
    private Mock<ICompanyRepository> _companyRepository = null!;
    private Mock<IHomeRepository> _homeRepository = null!;
    private Mock<IUserRepository> _userRepository = null!;
    private Mock<IAssemblyLoader<IModeloValidador>> _assemblyLoader = null!;
    private DeviceService _deviceService = null!;

    private Mock<IModeloValidador> _modeloValidador = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _deviceRepository = new Mock<IDeviceRepository>(MockBehavior.Strict);
        _sessionRepository = new Mock<ISessionRepository>(MockBehavior.Strict);
        _companyRepository = new Mock<ICompanyRepository>(MockBehavior.Strict);
        _homeRepository = new Mock<IHomeRepository>(MockBehavior.Strict);
        _userRepository = new Mock<IUserRepository>(MockBehavior.Strict);
        _modeloValidador = new Mock<IModeloValidador>(MockBehavior.Strict);
        _assemblyLoader = new Mock<IAssemblyLoader<IModeloValidador>>(MockBehavior.Strict);
        _deviceService =
            new DeviceService(_deviceRepository.Object, _sessionRepository.Object, _companyRepository.Object,
                _homeRepository.Object, _userRepository.Object, _assemblyLoader.Object);
    }

    #region error cases

    [TestMethod]
    public void RegisterCamera_WithoutPermission_ShouldThrowException()
    {
        // Arrange
        var token = "token";
        var cameraArgs = new CreateCameraArgs
        {
            Name = "name",
            Model = new Modelo("modelo"),
            Description = "description",
            Photos = ["./photo1", "./photo2"],
            SupportsMotionDetection = true,
            SupportsPersonDetection = true
        };

        var loggedUser = new User("John", "Doe",
            "email@email.com", "password",
            new Role("CompanyOwner"));

        var company = new Company("name", loggedUser,
            "./logoAddress", 123456789, "validador");

        loggedUser.OwnedCompany = company;
        loggedUser.IsIncomplete = false;

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        // Act
        var act = () =>
        {
            _deviceService.RegisterCamera(token, cameraArgs);
        };

        // Assert
        act.Should().Throw<PermissionDeniedException>()
            .WithMessage("You do not have permission to register a camera");
        _sessionRepository.VerifyAll();
    }

    [TestMethod]
    public void RegisterCamera_WithIncompleteAccount_ShouldThrowException()
    {
        // Arrange
        var token = "token";
        var cameraArgs = new CreateCameraArgs
        {
            Name = "name",
            Model = new Modelo("modelo"),
            Description = "description",
            Photos = ["./photo1", "./photo2"],
            SupportsMotionDetection = true,
            SupportsPersonDetection = true
        };

        var loggedUser = new User("John", "Doe",
            "email@email.com", "password",
            new Role("CompanyOwner"));

        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCamera, Name = "CreateCamera" });
        loggedUser.IsIncomplete = true;

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        // Act
        var act = () =>
        {
            _deviceService.RegisterCamera(token, cameraArgs);
        };

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("You need to complete your account in order to register a camera");
        _sessionRepository.VerifyAll();
    }

    [TestMethod]
    public void RegisterWindowSensor_WithoutPermission_ShouldThrowException()
    {
        // Arrange
        var token = "token";
        var model = new Modelo("modelo");
        var sensorArgs = new CreateWindowSensorArgs("name", model,
            "description", []);

        var loggedUser = new User("John", "Doe",
            "email@email.com", "password",
            new Role("CompanyOwner"));

        var company = new Company("name", loggedUser,
            "./logoAddress", 123456789, "validador");

        loggedUser.OwnedCompany = company;
        loggedUser.IsIncomplete = false;

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        // Act
        var act = () =>
        {
            _deviceService.RegisterWindowSensor(token, sensorArgs);
        };

        // Assert
        act.Should().Throw<PermissionDeniedException>()
            .WithMessage("You do not have permission to register a window sensor");
        _sessionRepository.VerifyAll();
    }

    [TestMethod]
    public void RegisterWindowSensor_WithIncompleteAccount_ShouldThrowException()
    {
        // Arrange
        var token = "token";
        var model = new Modelo("modelo");
        var sensorArgs = new CreateWindowSensorArgs("name", model,
            "description", []);

        var loggedUser = new User("John", "Doe",
            "email@email.com", "password",
            new Role("CompanyOwner"));

        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateWindowSensor, Name = "CreateSensor" });
        loggedUser.IsIncomplete = true;

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        // Act
        var act = () => _deviceService.RegisterWindowSensor(token, sensorArgs);

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("You need to complete your account in order to register a window sensor");
        _sessionRepository.VerifyAll();
    }

    [TestMethod]
    public void RegisterMovementSensor_WithSessionNotFound_ShouldThrowException()
    {
        // Arrange
        var token = "token";
        var model = new Modelo("modelo");
        var movementSensorArgs = new CreateMovementSensorArgs("name", model,
            "description", []);

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns((Session?)null);

        // Act
        var act = () => _deviceService.RegisterMovementSensor(token, movementSensorArgs);

        // Assert
        act.Should().Throw<AuthenticationException>()
            .WithMessage("Invalid session or token.");
    }

    [TestMethod]
    public void RegisterMovementSensor_WithoutPermission_ShouldThrowException()
    {
        // Arrange
        var token = "token";
        var model = new Modelo("modelo");
        var movementSensorArgs = new CreateMovementSensorArgs("name", model,
            "description", []);

        var loggedUser = new User("John", "Doe",
            "email@email.com", "password",
            new Role("CompanyOwner"));

        var company = new Company("name", loggedUser,
            "./logoAddress", 123456789, "validador");

        loggedUser.OwnedCompany = company;
        loggedUser.IsIncomplete = false;

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        // Act
        var act = () =>
        {
            _deviceService.RegisterMovementSensor(token, movementSensorArgs);
        };

        // Assert
        act.Should().Throw<PermissionDeniedException>()
            .WithMessage("You do not have permission to register a movement sensor");
        _sessionRepository.VerifyAll();
    }

    [TestMethod]
    public void RegisterMovementSensor_WithIncompleteAccount_ShouldThrowException()
    {
        // Arrange
        var token = "token";
        var model = new Modelo("modelo");
        var movementSensorArgs = new CreateMovementSensorArgs("name", model,
            "description", []);

        var loggedUser = new User("John", "Doe",
            "email@email.com", "password",
            new Role("CompanyOwner"));

        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateMovementSensor, Name = "CreateMovementSensor" });
        loggedUser.IsIncomplete = true;

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        // Act
        var act = () => _deviceService.RegisterMovementSensor(token, movementSensorArgs);

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("You need to complete your account in order to register a movement sensor");
        _sessionRepository.VerifyAll();
    }

    [TestMethod]
    public void RegisterMovementSensor_WhenModelIsInvalid_ShouldThrowException()
    {
        // Arrange
        var token = Guid.NewGuid().ToString();
        var model = new Modelo("modelo");
        var movementSensorArgs = new CreateMovementSensorArgs("name", model,
            "description", []);

        var loggedUser = new User("John", "Doe", "email@a", "password", new Role("CompanyOwner"));
        var company = new Company("compania", loggedUser, "./logo", 123456789, "validador");

        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateMovementSensor, Name = "CreateMovementSensor" });
        loggedUser.OwnedCompany = company;
        loggedUser.IsIncomplete = false;

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _assemblyLoader
            .Setup(i => i.GetImplementation("validador"))
            .Returns(_modeloValidador.Object);

        _modeloValidador
            .Setup(i => i.EsValido(movementSensorArgs.Model))
            .Returns(false);

        // Act
        var act = () => _deviceService.RegisterMovementSensor(token, movementSensorArgs);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Device model does not meet the required validation.");
        _deviceRepository.VerifyAll();
        _sessionRepository.VerifyAll();
        _companyRepository.VerifyAll();
        _modeloValidador.VerifyAll();
    }

    [TestMethod]
    public void RegisterCamera_WithSessionNotFound_ShouldThrowException()
    {
        // Arrange
        var token = "token";
        var cameraArgs = new CreateCameraArgs
        {
            Name = "name",
            Model = new Modelo("modelo"),
            Description = "description",
            Photos = ["./photo1", "./photo2"],
            SupportsMotionDetection = true,
            SupportsPersonDetection = true
        };

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns((Session?)null);

        // Act
        var act = () => _deviceService.RegisterCamera(token, cameraArgs);

        // Assert
        act.Should().Throw<AuthenticationException>()
            .WithMessage("Invalid session or token.");
    }

    [TestMethod]
    public void RegisterWindowSensor_WithSessionNotFound_ShouldThrowException()
    {
        // Arrange
        var token = "token";
        var model = new Modelo("modelo");
        var sensorArgs = new CreateWindowSensorArgs("name", model,
            "description", []);

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns((Session?)null);

        // Act
        var act = () => _deviceService.RegisterWindowSensor(token, sensorArgs);

        // Assert
        act.Should().Throw<AuthenticationException>()
            .WithMessage("Invalid session or token.");
    }

    [TestMethod]
    public void RegisterLamp_WithSessionNotFound_ShouldThrowException()
    {
        // Arrange
        var token = "token";
        var lampArgs = new CreateLampArgs
        {
            Name = "name",
            Model = new Modelo("modelo"),
            Description = "description",
            Photos = ["./photo1", "./photo2"]
        };

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns((Session?)null);

        // Act
        var act = () => _deviceService.RegisterLamp(token, lampArgs);

        // Assert
        act.Should().Throw<AuthenticationException>()
            .WithMessage("Invalid session or token.");
    }

    [TestMethod]
    public void RegisterLamp_WithoutPermission_ShouldThrowException()
    {
        // Arrange
        var token = "token";
        var model = new Modelo("modelo");
        var lampArgs = new CreateLampArgs("name", model,
            "description", []);

        var loggedUser = new User("John", "Doe",
            "email@email.com", "password",
            new Role("CompanyOwner"));

        var company = new Company("name", loggedUser,
            "./logoAddress", 123456789, "validador");

        loggedUser.OwnedCompany = company;
        loggedUser.IsIncomplete = false;

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        // Act
        var act = () =>
        {
            _deviceService.RegisterLamp(token, lampArgs);
        };

        // Assert
        act.Should().Throw<PermissionDeniedException>()
            .WithMessage("You do not have permission to register a lamp");
        _sessionRepository.VerifyAll();
    }

    [TestMethod]
    public void RegisterLamp_WithIncompleteAccount_ShouldThrowException()
    {
        // Arrange
        var token = "token";
        var model = new Modelo("modelo");
        var lampArgs = new CreateLampArgs("name", model,
            "description", []);

        var loggedUser = new User("John", "Doe",
            "email@email.com", "password",
            new Role("CompanyOwner"));

        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateLamp, Name = "CreateLamp" });
        loggedUser.IsIncomplete = true;

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        // Act
        var act = () => _deviceService.RegisterLamp(token, lampArgs);

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("You need to complete your account in order to register a lamp");
        _sessionRepository.VerifyAll();
    }

    [TestMethod]
    public void RegisterLamp_WhenModelIsInvalid_ShouldThrowException()
    {
        // Arrange
        var token = Guid.NewGuid().ToString();
        var model = new Modelo("modelo");
        var lampArgs = new CreateLampArgs("name", model,
            "description", []);

        var loggedUser = new User("John", "Doe", "email@a", "password", new Role("CompanyOwner"));
        var company = new Company("compania", loggedUser, "./logo", 123456789, "validador");

        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateLamp, Name = "CreateLamp" });
        loggedUser.OwnedCompany = company;
        loggedUser.IsIncomplete = false;

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _assemblyLoader
            .Setup(i => i.GetImplementation("validador"))
            .Returns(_modeloValidador.Object);

        _modeloValidador
            .Setup(i => i.EsValido(lampArgs.Model))
            .Returns(false);

        // Act
        var act = () => _deviceService.RegisterLamp(token, lampArgs);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Device model does not meet the required validation.");
        _deviceRepository.VerifyAll();
        _sessionRepository.VerifyAll();
        _companyRepository.VerifyAll();
        _modeloValidador.VerifyAll();
    }

    [TestMethod]
    public void GetDeviceTypes_WhenThereAreNoDeviceTypes_ShouldReturnEmptyList()
    {
        _deviceRepository
            .Setup(i => i.GetDeviceTypes())
            .Returns([]);

        var result = _deviceService.GetDeviceTypes();
        result.Should().BeEmpty();
    }

    [TestMethod]
    public void RegisterCamera_WhenModelIsInvalid_ShouldThrowException()
    {
        // Arrange
        var token = Guid.NewGuid().ToString();
        var cameraArgs = new CreateCameraArgs
        {
            Name = "name",
            Model = new Modelo("modelo"),
            Description = "description",
            Photos = ["./photo1", "./photo2"],
            SupportsMotionDetection = true,
            SupportsPersonDetection = true
        };

        var loggedUser = new User("John", "Doe", "email@a", "password", new Role("CompanyOwner"));
        var company = new Company("compania", loggedUser, "./logo", 123456789, "validador");

        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCamera, Name = "CreateCamera" });
        loggedUser.OwnedCompany = company;
        loggedUser.IsIncomplete = false;

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _assemblyLoader
            .Setup(i => i.GetImplementation("validador"))
            .Returns(_modeloValidador.Object);

        _modeloValidador
            .Setup(i => i.EsValido(cameraArgs.Model))
            .Returns(false);

        // Act
        var act = () => _deviceService.RegisterCamera(token, cameraArgs);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Device model does not meet the required validation.");
        _deviceRepository.VerifyAll();
        _sessionRepository.VerifyAll();
        _companyRepository.VerifyAll();
        _modeloValidador.VerifyAll();
    }

    [TestMethod]
    public void RegisterWindowSensor_WhenModelIsInvalid_ShouldThrowException()
    {
        // Arrange
        var token = Guid.NewGuid().ToString();
        var model = new Modelo("modelo");
        var sensorArgs = new CreateWindowSensorArgs("name", model,
            "description", []);

        var loggedUser = new User("John", "Doe", "email@a", "password", new Role("CompanyOwner"));
        var company = new Company("compania", loggedUser, "./logo", 123456789, "validador");

        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateWindowSensor, Name = "CreateSensor" });
        loggedUser.OwnedCompany = company;
        loggedUser.IsIncomplete = false;

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _assemblyLoader
            .Setup(i => i.GetImplementation("validador"))
            .Returns(_modeloValidador.Object);

        _modeloValidador
            .Setup(i => i.EsValido(sensorArgs.Model))
            .Returns(false);

        // Act
        var act = () => _deviceService.RegisterWindowSensor(token, sensorArgs);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Device model does not meet the required validation.");
        _deviceRepository.VerifyAll();
        _sessionRepository.VerifyAll();
        _companyRepository.VerifyAll();
        _modeloValidador.VerifyAll();
    }

    [TestMethod]
    public void SendNotification_WhenHardwareIdDoesntExist_ShouldThrowException()
    {
        var camera = new Camera("name", new Modelo("model"), "description", new DeviceType("Camera"),
            ["./photo1", "./photo2"],
            new Company("company", new User("John", "Doe", "email@a", "password", new Role("CompanyOwner")),
                "./logo", 123456789, "validador"), true, true);
        var user = new User("John", "Doe", "email@a", "password", new Role("CompanyOwner"));
        var homeid = Guid.NewGuid();
        var home = new Home(homeid, "Name", "AddressStret", 1512, "2152", "1234", 2,
            new List<AssociatedHome>([new AssociatedHome(user.Id, homeid, true)]));
        var associatedDevice = new AssociatedDevice(camera.Id, homeid, camera.Name!, camera.Type.Type);
        associatedDevice.IsConnected = true;
        var hardwareId = associatedDevice.HardwareId;

        home.AssociatedDevices.Add(associatedDevice);

        _homeRepository.Setup(x => x.GetHomeByHardware(It.IsAny<Guid>())).Returns(() => null!);
        _homeRepository.Setup(x => x.Update(It.IsAny<Home>())).Verifiable();

        var act = () => _deviceService.SendNotification(hardwareId.ToString(), NotificationTypes.MovementDetected);

        act.Should().Throw<ArgumentException>("The device is not associated with any home");
    }

    [TestMethod]
    public void SendNotification_WhenDeviceIsOffline_ShouldThrowException()
    {
        var camera = new Camera("name", new Modelo("model"), "description", new DeviceType("Camera"),
            ["./photo1", "./photo2"],
            new Company("company", new User("John", "Doe", "email@a", "password", new Role("CompanyOwner")),
                "./logo", 123456789, "validador"), true, true);
        var user = new User("John", "Doe", "email@a", "password", new Role("CompanyOwner"));
        var homeid = Guid.NewGuid();
        var home = new Home(homeid, "Name", "AddressStret", 1512, "2152", "1234", 2,
            new List<AssociatedHome>([new AssociatedHome(user.Id, homeid, true)]));
        var associatedDevice = new AssociatedDevice(camera.Id, homeid, camera.Name!, camera.Type.Type);
        associatedDevice.IsConnected = false;
        var hardwareId = associatedDevice.HardwareId;
        home.AssociatedDevices.Add(associatedDevice);

        _homeRepository.Setup(x => x.GetHomeByHardware(It.IsAny<Guid>())).Returns(home);
        _homeRepository.Setup(x => x.Update(It.IsAny<Home>())).Verifiable();

        var act = () => _deviceService.SendNotification(hardwareId.ToString(), NotificationTypes.MovementDetected);

        act.Should().Throw<Exception>("The device is offline");
    }

    [TestMethod]
    public void ChangeState_WhenHardwareIdIsInvalid_ShouldThrowException()
    {
        var hardwareId = Guid.NewGuid().ToString();
        var state = DeviceState.NoState;
        _homeRepository.Setup(x => x.GetHomeByHardware(It.IsAny<Guid>())).Returns(() => null!);

        var act = () => _deviceService.ChangeState(hardwareId, state);

        act.Should().Throw<ArgumentException>();
    }

    [TestMethod]
    public void ChangeState_WhenHardwareIsOffline_ShouldThrowException()
    {
        var camera = new Camera("name", new Modelo("model"), "description", new DeviceType("Camera"),
            ["./photo1", "./photo2"],
            new Company("company", new User("John", "Doe", "email@a", "password", new Role("CompanyOwner")),
                "./logo", 123456789, "validador"), true, true);
        var user = new User("John", "Doe", "email@a", "password", new Role("CompanyOwner"));
        var homeid = Guid.NewGuid();
        var home = new Home(homeid, "Name", "AddressStret", 1512, "2152", "1234", 2,
            new List<AssociatedHome>([new AssociatedHome(user.Id, homeid, true)]));
        var associatedDevice = new AssociatedDevice(camera.Id, homeid, camera.Name!, camera.Type.Type);
        associatedDevice.IsConnected = false;
        var hardwareId = associatedDevice.HardwareId;
        home.AssociatedDevices.Add(associatedDevice);

        _homeRepository.Setup(x => x.GetHomeByHardware(It.IsAny<Guid>())).Returns(home);

        var act = () => _deviceService.ChangeState(hardwareId.ToString(), DeviceState.NoState);

        act.Should().Throw<Exception>("The device is offline");
    }

    [TestMethod]
    public void ConnectDevice_WhenHardwareIdIsInvalid_ShouldThrowException()
    {
        var hardwareId = Guid.NewGuid().ToString();
        _homeRepository.Setup(x => x.GetHomeByHardware(It.IsAny<Guid>())).Returns(() => null!);

        var act = () => _deviceService.ConnectDevice(hardwareId);

        act.Should().Throw<ArgumentException>();
    }

    [TestMethod]
    public void DisconnectDevice_WhenHardwareIdIsInvalid_ShouldThrowException()
    {
        var hardwareId = Guid.NewGuid().ToString();
        _homeRepository.Setup(x => x.GetHomeByHardware(It.IsAny<Guid>())).Returns(() => null!);

        var act = () => _deviceService.DisconnectDevice(hardwareId);

        act.Should().Throw<ArgumentException>();
    }

    #endregion

    [TestMethod]
    public void RegisterCamera_WithPermissionAndCompleteAccount_ShouldRegisterCamera()
    {
        // Arrange
        var token = "token";
        var model = new Modelo("modelo");
        var cameraArgs = new CreateCameraArgs
        {
            Name = "name",
            Model = model,
            Description = "description",
            Photos = ["./photo1", "./photo2"],
            SupportsMotionDetection = true,
            SupportsPersonDetection = true
        };

        var loggedUser = new User("John", "Doe",
            "email@email.com", "password",
            new Role("CompanyOwner"));

        var company = new Company("name", loggedUser,
            "./logoAddress", 123456789, "validador");

        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCamera, Name = "CreateCamera" });
        loggedUser.OwnedCompany = company;
        loggedUser.IsIncomplete = false;

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _assemblyLoader
            .Setup(i => i.GetImplementation("validador"))
            .Returns(_modeloValidador.Object);

        _modeloValidador
            .Setup(i => i.EsValido(model))
            .Returns(true);

        _deviceRepository.Setup(i => i.GetDeviceTypeById(DeviceType.Camera))
            .Returns(new DeviceType("Camera") { Id = DeviceType.Camera });

        _deviceRepository
            .Setup(i => i.AddDevice(It.IsAny<Camera>()));

        _companyRepository
            .Setup(i => i.UpdateCompany(It.IsAny<Company>()));

        // Act
        var act = () => _deviceService.RegisterCamera(token, cameraArgs);

        // Assert
        act.Should().NotThrow();
        loggedUser.OwnedCompany.Devices.Should().HaveCount(1);
        loggedUser.OwnedCompany.Devices[0].Name.Should().Be(cameraArgs.Name);
        loggedUser.OwnedCompany.Devices[0].Model.Modelo.Should().Be(cameraArgs.Model);
        loggedUser.OwnedCompany.Devices[0].Description.Should().Be(cameraArgs.Description);
        loggedUser.OwnedCompany.Devices[0].Photos.Should().BeEquivalentTo(cameraArgs.Photos);
        _deviceRepository.VerifyAll();
        _sessionRepository.VerifyAll();
        _companyRepository.VerifyAll();
    }

    [TestMethod]
    public void RegisterWindowSensor_WithPermissionAndCompleteAccount_ShouldRegisterWindowSensor()
    {
        // Arrange
        var token = "token";
        var model = new Modelo("modelo");
        var sensorArgs = new CreateWindowSensorArgs("name", model,
            "description", []);

        var loggedUser = new User("John", "Doe",
            "email@email.com", "password",
            new Role("CompanyOwner"));

        var company = new Company("name", loggedUser,
            "./logoAddress", 123456789, "validador");

        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateWindowSensor, Name = "CreateSensor" });
        loggedUser.OwnedCompany = company;
        loggedUser.IsIncomplete = false;

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _assemblyLoader
            .Setup(i => i.GetImplementation("validador"))
            .Returns(_modeloValidador.Object);

        _deviceRepository.Setup(i => i.GetDeviceTypeById(DeviceType.WindowSensor))
            .Returns(new DeviceType("Sensor") { Id = DeviceType.WindowSensor });

        _deviceRepository
            .Setup(i => i.AddDevice(It.IsAny<WindowSensor>()));

        _companyRepository
            .Setup(i => i.UpdateCompany(It.IsAny<Company>()));

        _modeloValidador
            .Setup(i => i.EsValido(model))
            .Returns(true);

        // Act
        var act = () => _deviceService.RegisterWindowSensor(token, sensorArgs);

        // Assert
        act.Should().NotThrow();
        loggedUser.OwnedCompany.Devices.Should().HaveCount(1);
        loggedUser.OwnedCompany.Devices[0].Name.Should().Be(sensorArgs.Name);
        loggedUser.OwnedCompany.Devices[0].Photos.Should().BeEquivalentTo(sensorArgs.Photos);
        _deviceRepository.VerifyAll();
        _sessionRepository.VerifyAll();
        _companyRepository.VerifyAll();
    }

    [TestMethod]
    public void RegisterLamp_WithPermissionAndCompleteAccount_ShouldRegisterLamp()
    {
        // Arrange
        var token = "token";
        var model = new Modelo("modelo");
        var lampArgs = new CreateLampArgs("name", model,
            "description", []);

        var loggedUser = new User("John", "Doe",
            "email@email.com", "password",
            new Role("CompanyOwner"));

        var company = new Company("name", loggedUser,
            "./logoAddress", 123456789, "validador");

        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateLamp, Name = "CreateLamp" });
        loggedUser.OwnedCompany = company;
        loggedUser.IsIncomplete = false;

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _assemblyLoader
            .Setup(i => i.GetImplementation("validador"))
            .Returns(_modeloValidador.Object);

        _deviceRepository.Setup(i => i.GetDeviceTypeById(DeviceType.Lamp))
            .Returns(new DeviceType("Lamp") { Id = DeviceType.Lamp });

        _deviceRepository
            .Setup(i => i.AddDevice(It.IsAny<Lamp>()));

        _companyRepository
            .Setup(i => i.UpdateCompany(It.IsAny<Company>()));

        _modeloValidador
            .Setup(i => i.EsValido(model))
            .Returns(true);

        // Act
        var act = () => _deviceService.RegisterLamp(token, lampArgs);

        // Assert
        act.Should().NotThrow();
        loggedUser.OwnedCompany.Devices.Should().HaveCount(1);
        loggedUser.OwnedCompany.Devices[0].Name.Should().Be(lampArgs.Name);
        loggedUser.OwnedCompany.Devices[0].Model.Modelo.Should().BeEquivalentTo(lampArgs.Model);
        loggedUser.OwnedCompany.Devices[0].Description.Should().Be(lampArgs.Description);
        loggedUser.OwnedCompany.Devices[0].Photos.Should().BeEquivalentTo(lampArgs.Photos);
        _deviceRepository.VerifyAll();
        _sessionRepository.VerifyAll();
        _companyRepository.VerifyAll();
    }

    [TestMethod]
    public void RegisterMovementSensor_WithPermissionAndCompleteAccount_ShouldRegisterMovementSensor()
    {
        // Arrange
        var token = "token";
        var model = new Modelo("modelo");
        var movementSensorArgs = new CreateMovementSensorArgs("name", model,
            "description", []);

        var loggedUser = new User("John", "Doe",
            "email@email.com", "password",
            new Role("CompanyOwner"));

        var company = new Company("name", loggedUser,
            "./logoAddress", 123456789, "validador");

        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateMovementSensor, Name = "CreateMovementSensor" });
        loggedUser.OwnedCompany = company;
        loggedUser.IsIncomplete = false;

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _assemblyLoader
            .Setup(i => i.GetImplementation("validador"))
            .Returns(_modeloValidador.Object);

        _deviceRepository.Setup(i => i.GetDeviceTypeById(DeviceType.MovementSensor))
            .Returns(new DeviceType("MovementSensor") { Id = DeviceType.MovementSensor });

        _deviceRepository
            .Setup(i => i.AddDevice(It.IsAny<MovementSensor>()));

        _companyRepository
            .Setup(i => i.UpdateCompany(It.IsAny<Company>()));

        _modeloValidador
            .Setup(i => i.EsValido(model))
            .Returns(true);

        // Act
        var act = () => _deviceService.RegisterMovementSensor(token, movementSensorArgs);

        // Assert
        act.Should().NotThrow();
        loggedUser.OwnedCompany.Devices.Should().HaveCount(1);
        loggedUser.OwnedCompany.Devices[0].Name.Should().Be(movementSensorArgs.Name);
        loggedUser.OwnedCompany.Devices[0].Photos.Should().BeEquivalentTo(movementSensorArgs.Photos);
        _deviceRepository.VerifyAll();
        _sessionRepository.VerifyAll();
        _companyRepository.VerifyAll();
    }

    [TestMethod]
    [DataRow("nombre", "", "", "")]
    [DataRow("", "modelo", "", "")]
    [DataRow("", "", "compania", "")]
    [DataRow("", "", "", "Camera")]
    public void GetFilteredDevices_ShouldReturnFilteredDevices(string name, string modelValue, string companyName,
        string deviceType)
    {
        _modeloValidador
            .Setup(i => i.EsValido(It.IsAny<Modelo>()))
            .Returns(true);

        var token = Guid.NewGuid().ToString();
        var user = new User("John", "Doe", "email@a", "password", new Role("CompanyOwner"));
        var company = new Company("compania", user, "./logo", 123456789, "validador");
        var company2 = new Company("company2", user, "./logo", 123456789, "validador");
        var cameraType = new DeviceType("Camera") { Id = DeviceType.Camera };
        var camera = new Camera("nombre", new Modelo("modelo"), "descripcion", cameraType, ["./photo1", "./photo2"],
            company, true, true);
        company.AddDevice(camera);
        var sensorType = new DeviceType("Sensor") { Id = DeviceType.WindowSensor };
        var sensor = new WindowSensor("nome", new Modelo("model"), "description", sensorType, company2,
            ["./photo1", "./photo2"]);
        company.AddDevice(sensor);

        var filters = new DeviceFilters(name, modelValue, companyName, deviceType);
        var page = 1;
        var pageSize = 10;

        _deviceRepository
            .Setup(i => i.GetFilteredDevicesCount(It.IsAny<Expression<Func<Device, bool>>>()))
            .Returns(1);

        _deviceRepository
            .Setup(i => i.GetFilteredPaginatedDevices(page, pageSize, It.IsAny<Expression<Func<Device, bool>>>()))
            .Returns([camera]);

        var filteredDevices =
            _deviceService.GetPaginatedDevices(token, filters, page, pageSize)
                .Records;
        filteredDevices.Should().HaveCount(1);
        filteredDevices[0].Name.Should().Be(camera.Name);
        filteredDevices[0].Model.Should().Be(camera.Model.Value);
        filteredDevices[0].Photo.Should().Be(camera.Photos![0]);
        filteredDevices[0].CompanyName.Should().Be(company.Name);
    }

    [TestMethod]
    public void GetPaginatedFilteredDevices_ShouldReturnPaginatedFilteredDevices()
    {
        _modeloValidador
            .Setup(i => i.EsValido(It.IsAny<Modelo>()))
            .Returns(true);

        var token = Guid.NewGuid().ToString();
        var user = new User("John", "Doe", "email@a", "password", new Role("CompanyOwner"));
        var company = new Company("compania", user, "./logo", 123456789, "validador");
        var company2 = new Company("company2", user, "./logo", 123456789, "validador");
        var cameraType = new DeviceType("Camera") { Id = DeviceType.Camera };
        var camera = new Camera("nombre", new Modelo("modelo"), "descripcion", cameraType, ["./photo1", "./photo2"],
            company, true, true);
        company.AddDevice(camera);
        var sensorType = new DeviceType("Sensor") { Id = DeviceType.WindowSensor };
        var sensor = new WindowSensor("nome", new Modelo("model"), "description", sensorType, company2,
            ["./photo1", "./photo2"]);
        company.AddDevice(sensor);

        _deviceRepository
            .Setup(i => i.GetFilteredDevicesCount(It.IsAny<Expression<Func<Device, bool>>>()))
            .Returns(2);

        _deviceRepository
            .Setup(i => i.GetFilteredPaginatedDevices(1, 1, It.IsAny<Expression<Func<Device, bool>>>()))
            .Returns([camera]);

        _deviceRepository
            .Setup(i => i.GetFilteredPaginatedDevices(2, 1, It.IsAny<Expression<Func<Device, bool>>>()))
            .Returns([sensor]);

        var paginatedFilteredDevices =
            _deviceService.GetPaginatedDevices(token, new DeviceFilters(), 1, 1);
        paginatedFilteredDevices.Records.Should().HaveCount(1);
        paginatedFilteredDevices.Records[0].Name.Should().Be(camera.Name);
        paginatedFilteredDevices.Records[0].Model.Should().Be(camera.Model.Value);
        paginatedFilteredDevices.Records[0].Photo.Should().Be(camera.Photos![0]);
        paginatedFilteredDevices.Records[0].CompanyName.Should().Be(company.Name);
        paginatedFilteredDevices.PageNumber.Should().Be(1);
        paginatedFilteredDevices.PageSize.Should().Be(1);
        paginatedFilteredDevices.TotalRecords.Should().Be(2);
        paginatedFilteredDevices.TotalPages.Should().Be(2);

        paginatedFilteredDevices = _deviceService.GetPaginatedDevices(token, new DeviceFilters(), 2, 1);

        paginatedFilteredDevices.Records.Should().HaveCount(1);
        paginatedFilteredDevices.Records[0].Name.Should().Be(sensor.Name);
        paginatedFilteredDevices.Records[0].Model.Should().Be(sensor.Model.Value);
        paginatedFilteredDevices.Records[0].Photo.Should().Be(sensor.Photos![0]);
        paginatedFilteredDevices.Records[0].CompanyName.Should().Be(company2.Name);
        paginatedFilteredDevices.PageNumber.Should().Be(2);
        paginatedFilteredDevices.PageSize.Should().Be(1);
        paginatedFilteredDevices.TotalRecords.Should().Be(2);
        paginatedFilteredDevices.TotalPages.Should().Be(2);
    }

    [TestMethod]
    public void GetDeviceTypes_ShouldReturnDeviceTypes()
    {
        var cameraType = new DeviceType("Camera") { Id = DeviceType.Camera };
        var sensorType = new DeviceType("Sensor") { Id = DeviceType.WindowSensor };
        var deviceTypes = new List<DeviceType> { cameraType, sensorType };

        _deviceRepository
            .Setup(i => i.GetDeviceTypes())
            .Returns(deviceTypes);

        var result = _deviceService.GetDeviceTypes();
        result.Should().BeEquivalentTo(deviceTypes.Select(x => x.Type));
    }

    [TestMethod]
    public void SendNotification_WhenAllIsCorrect_ShouldSendNotification()
    {
        var camera = new Camera("name", new Modelo("model"), "description", new DeviceType("Camera"),
            ["./photo1", "./photo2"],
            new Company("company", new User("John", "Doe", "email@a", "password", new Role("CompanyOwner")),
                "./logo", 123456789, "validador"), true, true);
        var user = new User("John", "Doe", "email@a", "password", new Role("CompanyOwner"));
        var homeid = Guid.NewGuid();
        var home = new Home(homeid, "Name", "AddressStret", 1512, "2152", "1234", 2,
            new List<AssociatedHome>([new AssociatedHome(user.Id, homeid, true)]));
        var associatedDevice = new AssociatedDevice(camera.Id, homeid, camera.Name!, camera.Type.Type);
        associatedDevice.IsConnected = true;
        var hardwareId = associatedDevice.HardwareId;
        home.AssociatedDevices.Add(associatedDevice);

        _homeRepository.Setup(x => x.GetHomeByHardware(It.IsAny<Guid>())).Returns(home);
        _homeRepository.Setup(x => x.Update(It.IsAny<Home>())).Verifiable();
        _userRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(user);
        _userRepository.Setup(x => x.AddNotification(It.IsAny<Notification>())).Verifiable();
        _userRepository.Setup(x => x.UpdateUser(It.IsAny<User>())).Verifiable();

        _deviceService.SendNotification(hardwareId.ToString(), NotificationTypes.MovementDetected);
    }

    [TestMethod]
    public void ChangeState_WhenAllIsCorrect_ShouldChangeState()
    {
        var camera = new Camera("name", new Modelo("model"), "description", new DeviceType("Camera"),
            ["./photo1", "./photo2"],
            new Company("company", new User("John", "Doe", "email@a", "password", new Role("CompanyOwner")),
                "./logo", 123456789, "validador"), true, true);
        var user = new User("John", "Doe", "email@a", "password", new Role("CompanyOwner"));
        var homeid = Guid.NewGuid();
        var home = new Home(homeid, "Name", "AddressStret", 1512, "2152", "1234", 2,
            new List<AssociatedHome>([new AssociatedHome(user.Id, homeid, true)]));
        var associatedDevice = new AssociatedDevice(camera.Id, homeid, camera.Name!, camera.Type.Type);
        associatedDevice.IsConnected = true;
        var hardwareId = associatedDevice.HardwareId;
        home.AssociatedDevices.Add(associatedDevice);

        _homeRepository.Setup(x => x.GetHomeByHardware(It.IsAny<Guid>())).Returns(home);
        _homeRepository.Setup(x => x.Update(It.IsAny<Home>())).Verifiable();

        _deviceService.ChangeState(hardwareId.ToString(), DeviceState.Close);
        associatedDevice.State.Should().Be(DeviceState.Close);
    }

    [TestMethod]
    public void ConnectDevice_WhenAllIsCorrect_ShouldConnectDevice()
    {
        var camera = new Camera("name", new Modelo("model"), "description", new DeviceType("Camera"),
            ["./photo1", "./photo2"],
            new Company("company", new User("John", "Doe", "email@a", "password", new Role("CompanyOwner")),
                "./logo", 123456789, "validador"), true, true);
        var user = new User("John", "Doe", "email@a", "password", new Role("CompanyOwner"));
        var homeid = Guid.NewGuid();
        var home = new Home(homeid, "Name", "AddressStret", 1512, "2152", "1234", 2,
            new List<AssociatedHome>([new AssociatedHome(user.Id, homeid, true)]));
        var associatedDevice = new AssociatedDevice(camera.Id, homeid, camera.Name!, camera.Type.Type);
        associatedDevice.IsConnected = false;
        var hardwareId = associatedDevice.HardwareId;
        home.AssociatedDevices.Add(associatedDevice);

        _homeRepository.Setup(x => x.GetHomeByHardware(It.IsAny<Guid>())).Returns(home);
        _homeRepository.Setup(x => x.Update(It.IsAny<Home>())).Verifiable();

        _deviceService.ConnectDevice(hardwareId.ToString());
        associatedDevice.IsConnected.Should().BeTrue();
    }

    [TestMethod]
    public void DisconnectDevice_WhenAllIsCorrect_ShouldDisconnectDevice()
    {
        var camera = new Camera("name", new Modelo("model"), "description", new DeviceType("Camera"),
            ["./photo1", "./photo2"],
            new Company("company", new User("John", "Doe", "email@a", "password", new Role("CompanyOwner")),
                "./logo", 123456789, "validador"), true, true);
        var user = new User("John", "Doe", "email@a", "password", new Role("CompanyOwner"));
        var homeid = Guid.NewGuid();
        var home = new Home(homeid, "Name", "AddressStret", 1512, "2152", "1234", 2,
            new List<AssociatedHome>([new AssociatedHome(user.Id, homeid, true)]));
        var associatedDevice = new AssociatedDevice(camera.Id, homeid, camera.Name!, camera.Type.Type);
        associatedDevice.IsConnected = true;
        var hardwareId = associatedDevice.HardwareId;
        home.AssociatedDevices.Add(associatedDevice);

        _homeRepository.Setup(x => x.GetHomeByHardware(It.IsAny<Guid>())).Returns(home);
        _homeRepository.Setup(x => x.Update(It.IsAny<Home>())).Verifiable();

        _deviceService.DisconnectDevice(hardwareId.ToString());
        associatedDevice.IsConnected.Should().BeFalse();
    }
}
