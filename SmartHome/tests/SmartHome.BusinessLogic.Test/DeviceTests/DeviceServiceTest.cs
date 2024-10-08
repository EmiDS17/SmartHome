using System.Security.Authentication;
using FluentAssertions;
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
    private DeviceService _deviceService = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _deviceRepository = new Mock<IDeviceRepository>(MockBehavior.Strict);
        _sessionRepository = new Mock<ISessionRepository>(MockBehavior.Strict);
        _companyRepository = new Mock<ICompanyRepository>(MockBehavior.Strict);
        _homeRepository = new Mock<IHomeRepository>(MockBehavior.Strict);
        _userRepository = new Mock<IUserRepository>(MockBehavior.Strict);
        _deviceService =
            new DeviceService(_deviceRepository.Object, _sessionRepository.Object, _companyRepository.Object,
                _homeRepository.Object, _userRepository.Object);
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
            Model = "model",
            Description = "description",
            Photos = ["./photo1", "./photo2"],
            SupportsMotionDetection = true,
            SupportsPersonDetection = true
        };

        var loggedUser = new User("John", "Doe",
            "email@email.com", "password",
            new Role("CompanyOwner"));

        var company = new Company("name", loggedUser,
            "./logoAddress", 123456789);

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
            Model = "model",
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
    public void RegisterSensor_WithoutPermission_ShouldThrowException()
    {
        // Arrange
        var token = "token";
        var sensorArgs = new CreateSensorArgs("name", "model",
            "description", []);

        var loggedUser = new User("John", "Doe",
            "email@email.com", "password",
            new Role("CompanyOwner"));

        var company = new Company("name", loggedUser,
            "./logoAddress", 123456789);

        loggedUser.OwnedCompany = company;
        loggedUser.IsIncomplete = false;

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        // Act
        var act = () =>
        {
            _deviceService.RegisterSensor(token, sensorArgs);
        };

        // Assert
        act.Should().Throw<PermissionDeniedException>()
            .WithMessage("You do not have permission to register a sensor");
        _sessionRepository.VerifyAll();
    }

    [TestMethod]
    public void RegisterSensor_WithIncompleteAccount_ShouldThrowException()
    {
        // Arrange
        var token = "token";
        var sensorArgs = new CreateSensorArgs("name", "model",
            "description", []);

        var loggedUser = new User("John", "Doe",
            "email@email.com", "password",
            new Role("CompanyOwner"));

        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateSensor, Name = "CreateSensor" });
        loggedUser.IsIncomplete = true;

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        // Act
        var act = () => _deviceService.RegisterSensor(token, sensorArgs);

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("You need to complete your account in order to register a sensor");
        _sessionRepository.VerifyAll();
    }

    [TestMethod]
    public void RegisterCamera_WithSessionNotFound_ShouldThrowException()
    {
        // Arrange
        var token = "token";
        var cameraArgs = new CreateCameraArgs
        {
            Name = "name",
            Model = "model",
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
    public void RegisterSensor_WithSessionNotFound_ShouldThrowException()
    {
        // Arrange
        var token = "token";
        var sensorArgs = new CreateSensorArgs("name", "model",
            "description", []);

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns((Session?)null);

        // Act
        var act = () => _deviceService.RegisterSensor(token, sensorArgs);

        // Assert
        act.Should().Throw<AuthenticationException>()
            .WithMessage("Invalid session or token.");
    }

    [TestMethod]
    public void GetPaginatedFilteredDevices_WithSessionNotFound_ShouldThrowException()
    {
        _sessionRepository
            .Setup(i => i.GetSessionByToken("token"))
            .Returns((Session?)null);

        var act = () => _deviceService.GetPaginatedFilteredDevices("token", new DeviceFilters(), 1, 1);

        act.Should().Throw<AuthenticationException>()
            .WithMessage("Invalid session or token.");
    }

    [TestMethod]
    public void GetDeviceTypes_WhenThereAreNoDeviceTypes_ShouldReturnEmptyList()
    {
        _deviceRepository
            .Setup(i => i.GetDeviceTypes())
            .Returns(() => null!);

        var result = _deviceService.GetDeviceTypes();
        result.Should().BeEmpty();
    }

    #endregion

    [TestMethod]
    public void RegisterCamera_WithPermissionAndCompleteAccount_ShouldRegisterCamera()
    {
        // Arrange
        var token = "token";
        var cameraArgs = new CreateCameraArgs
        {
            Name = "name",
            Model = "model",
            Description = "description",
            Photos = ["./photo1", "./photo2"],
            SupportsMotionDetection = true,
            SupportsPersonDetection = true
        };

        var loggedUser = new User("John", "Doe",
            "email@email.com", "password",
            new Role("CompanyOwner"));

        var company = new Company("name", loggedUser,
            "./logoAddress", 123456789);

        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCamera, Name = "CreateCamera" });
        loggedUser.OwnedCompany = company;
        loggedUser.IsIncomplete = false;

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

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
        loggedUser.OwnedCompany.Devices[0].Model.Should().Be(cameraArgs.Model);
        loggedUser.OwnedCompany.Devices[0].Description.Should().Be(cameraArgs.Description);
        loggedUser.OwnedCompany.Devices[0].Photos.Should().BeEquivalentTo(cameraArgs.Photos);
        var camera = (Camera)loggedUser.OwnedCompany.Devices[0];
        camera.SupportsMotionDetection.Should().Be(cameraArgs.SupportsMotionDetection);
        camera.SupportsPersonDetection.Should().Be(cameraArgs.SupportsPersonDetection);
        _deviceRepository.VerifyAll();
        _sessionRepository.VerifyAll();
        _companyRepository.VerifyAll();
    }

    [TestMethod]
    public void RegisterSensor_WithPermissionAndCompleteAccount_ShouldRegisterSensor()
    {
        // Arrange
        var token = "token";
        var sensorArgs = new CreateSensorArgs("name", "model",
            "description", []);

        var loggedUser = new User("John", "Doe",
            "email@email.com", "password",
            new Role("CompanyOwner"));

        var company = new Company("name", loggedUser,
            "./logoAddress", 123456789);

        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateSensor, Name = "CreateSensor" });
        loggedUser.OwnedCompany = company;
        loggedUser.IsIncomplete = false;

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _deviceRepository.Setup(i => i.GetDeviceTypeById(DeviceType.Sensor))
            .Returns(new DeviceType("Sensor") { Id = DeviceType.Sensor });

        _deviceRepository
            .Setup(i => i.AddDevice(It.IsAny<Sensor>()));

        _companyRepository
            .Setup(i => i.UpdateCompany(It.IsAny<Company>()));

        // Act
        var act = () => _deviceService.RegisterSensor(token, sensorArgs);

        // Assert
        act.Should().NotThrow();
        loggedUser.OwnedCompany.Devices.Should().HaveCount(1);
        loggedUser.OwnedCompany.Devices[0].Name.Should().Be(sensorArgs.Name);
        loggedUser.OwnedCompany.Devices[0].Model.Should().Be(sensorArgs.Model);
        loggedUser.OwnedCompany.Devices[0].Description.Should().Be(sensorArgs.Description);
        loggedUser.OwnedCompany.Devices[0].Photos.Should().BeEquivalentTo(sensorArgs.Photos);
        _deviceRepository.VerifyAll();
        _sessionRepository.VerifyAll();
        _companyRepository.VerifyAll();
    }

    [TestMethod]
    [DataRow("nombre", "", "", "")]
    [DataRow("", "modelo", "", "")]
    [DataRow("", "", "compania", "")]
    [DataRow("", "", "", "Camera")]
    public void GetFilteredDevices_ShouldReturnFilteredDevices(string name, string model, string companyName,
        string deviceType)
    {
        var token = Guid.NewGuid().ToString();
        var user = new User("John", "Doe", "email@a", "password", new Role("CompanyOwner"));
        var company = new Company("compania", user, "./logo", 123456789);
        var company2 = new Company("company2", user, "./logo", 123456789);
        var cameraType = new DeviceType("Camera") { Id = DeviceType.Camera };
        var camera = new Camera("nombre", "modelo", "descripcion", cameraType, ["./photo1", "./photo2"],
            company, true, true);
        company.AddDevice(camera);
        var sensorType = new DeviceType("Sensor") { Id = DeviceType.Sensor };
        var sensor = new Sensor("nome", "model", "description", sensorType, company2, ["./photo1", "./photo2"]);
        company.AddDevice(sensor);

        _deviceRepository
            .Setup(i => i.GetAll())
            .Returns([camera, sensor]);
        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, user));

        var filteredDevices =
            _deviceService.GetPaginatedFilteredDevices(token, new DeviceFilters(name, model, companyName, deviceType))
                .Records;
        filteredDevices.Should().HaveCount(1);
        filteredDevices[0].Name.Should().Be(camera.Name);
        filteredDevices[0].Model.Should().Be(camera.Model);
        filteredDevices[0].Photo.Should().Be(camera.Photos![0]);
        filteredDevices[0].CompanyName.Should().Be(company.Name);
    }

    [TestMethod]
    public void GetPaginatedFilteredDevices_ShouldReturnPaginatedFilteredDevices()
    {
        var token = Guid.NewGuid().ToString();
        var user = new User("John", "Doe", "email@a", "password", new Role("CompanyOwner"));
        var company = new Company("compania", user, "./logo", 123456789);
        var company2 = new Company("company2", user, "./logo", 123456789);
        var cameraType = new DeviceType("Camera") { Id = DeviceType.Camera };
        var camera = new Camera("nombre", "modelo", "descripcion", cameraType, ["./photo1", "./photo2"],
            company, true, true);
        company.AddDevice(camera);
        var sensorType = new DeviceType("Sensor") { Id = DeviceType.Sensor };
        var sensor = new Sensor("nome", "model", "description", sensorType, company2, ["./photo1", "./photo2"]);
        company.AddDevice(sensor);

        _deviceRepository
            .Setup(i => i.GetAll())
            .Returns([camera, sensor]);
        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, user));

        var paginatedFilteredDevices =
            _deviceService.GetPaginatedFilteredDevices(token, new DeviceFilters(), 1, 1);
        paginatedFilteredDevices.Records.Should().HaveCount(1);
        paginatedFilteredDevices.Records[0].Name.Should().Be(camera.Name);
        paginatedFilteredDevices.Records[0].Model.Should().Be(camera.Model);
        paginatedFilteredDevices.Records[0].Photo.Should().Be(camera.Photos![0]);
        paginatedFilteredDevices.Records[0].CompanyName.Should().Be(company.Name);
        paginatedFilteredDevices.PageNumber.Should().Be(1);
        paginatedFilteredDevices.PageSize.Should().Be(1);
        paginatedFilteredDevices.TotalRecords.Should().Be(2);
        paginatedFilteredDevices.TotalPages.Should().Be(2);

        paginatedFilteredDevices = _deviceService.GetPaginatedFilteredDevices(token, new DeviceFilters(), 2, 1);

        paginatedFilteredDevices.Records.Should().HaveCount(1);
        paginatedFilteredDevices.Records[0].Name.Should().Be(sensor.Name);
        paginatedFilteredDevices.Records[0].Model.Should().Be(sensor.Model);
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
        var sensorType = new DeviceType("Sensor") { Id = DeviceType.Sensor };
        var deviceTypes = new List<DeviceType> { cameraType, sensorType };

        _deviceRepository
            .Setup(i => i.GetDeviceTypes())
            .Returns(deviceTypes);

        var result = _deviceService.GetDeviceTypes();
        result.Should().BeEquivalentTo(deviceTypes.Select(x => x.Type));
    }

    [TestMethod]
    public void SendMovementNotification_WhenHardwareIdDoesntExist_ShouldThrowException()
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

        _homeRepository.Setup(x => x.GetHomeByHardware(It.IsAny<Guid>())).Returns(() => null!);

        var act = () => _deviceService.SendMovementNotification(hardwareId.ToString(), "message");

        act.Should().Throw<ArgumentException>("The device is not associated with any home");
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void SendMovementNotification_WhenMessageIsNull_ShouldThrowException()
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

        _homeRepository.Setup(x => x.GetHomeByHardware(It.IsAny<Guid>())).Returns(home);

        _deviceService.SendMovementNotification(hardwareId.ToString(), null!);
    }

    [TestMethod]
    public void SendMovementNotification_WhenDeviceIsOffline_ShouldThrowException()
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

        _homeRepository.Setup(x => x.GetHomeByHardware(It.IsAny<Guid>())).Returns(home);
        _userRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(user);
        _userRepository.Setup(x => x.UpdateUser(It.IsAny<User>())).Verifiable();

        var act = () => _deviceService.SendMovementNotification(hardwareId.ToString(), "Movement detected");

        act.Should().Throw<Exception>("The device is offline");
    }

    [TestMethod]
    public void SendMovementNotification_WhenAllIsCorrect_ShouldSendNotification()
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

        _homeRepository.Setup(x => x.GetHomeByHardware(It.IsAny<Guid>())).Returns(home);
        _userRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(user);
        _userRepository.Setup(x => x.UpdateUser(It.IsAny<User>())).Verifiable();

        _deviceService.SendMovementNotification(hardwareId.ToString(), "Movement detected");

        user.Notifications.Should().HaveCount(1);
        user.Notifications[0].Home.Should().Be(home);
        user.Notifications[0].Device.Should().Be(associatedDevice);
        user.Notifications[0].NotificationType.Should().Be("Movement detected");
        user.Notifications[0].IsRead.Should().BeFalse();
    }
}
