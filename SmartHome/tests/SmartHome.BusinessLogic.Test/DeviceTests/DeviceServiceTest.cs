using FluentAssertions;
using Moq;
using SmartHome.BusinessLogic.Companies;
using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Devices;
using SmartHome.BusinessLogic.Devices.DTOs;
using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.BusinessLogic.Sessions;
using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Test.DeviceTests;

[TestClass]
public class DeviceServiceTest
{
    private Mock<IDeviceRepository> _deviceRepository = null!;
    private Mock<ISessionRepository> _sessionRepository = null!;
    private Mock<ICompanyRepository> _companyRepository = null!;
    private DeviceService _deviceService = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _deviceRepository = new Mock<IDeviceRepository>(MockBehavior.Strict);
        _sessionRepository = new Mock<ISessionRepository>(MockBehavior.Strict);
        _companyRepository = new Mock<ICompanyRepository>(MockBehavior.Strict);
        _deviceService =
            new DeviceService(_deviceRepository.Object, _sessionRepository.Object, _companyRepository.Object);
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
        act.Should().Throw<UnauthorizedAccessException>()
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
        var deviceName = "name";
        var model = "model";
        var description = "description";
        List<string> photos = ["./photo1", "./photo2"];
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
            _deviceService.RegisterSensor(token, deviceName, model, description, photos);
        };

        // Assert
        act.Should().Throw<UnauthorizedAccessException>()
            .WithMessage("You do not have permission to register a sensor");
        _sessionRepository.VerifyAll();
    }

    [TestMethod]
    public void RegisterSensor_WithIncompleteAccount_ShouldThrowException()
    {
        // Arrange
        var token = "token";
        var deviceName = "name";
        var model = "model";
        var description = "description";
        List<string> photos = ["./photo1", "./photo2"];
        var loggedUser = new User("John", "Doe",
            "email@email.com", "password",
            new Role("CompanyOwner"));
        loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateSensor, Name = "CreateSensor" });
        loggedUser.IsIncomplete = true;

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        // Act
        var act = () =>
        {
            _deviceService.RegisterSensor(token, deviceName, model, description,
                photos);
        };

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
        act.Should().Throw<UnauthorizedAccessException>()
            .WithMessage("Invalid session or token.");
    }

    [TestMethod]
    public void RegisterSensor_WithSessionNotFound_ShouldThrowException()
    {
        // Arrange
        var token = "token";

        _sessionRepository
            .Setup(i => i.GetSessionByToken(token))
            .Returns((Session?)null);

        // Act
        var act = () => _deviceService.RegisterSensor(token, "deviceName", "model", "description",
            []);

        // Assert
        act.Should().Throw<UnauthorizedAccessException>()
            .WithMessage("Invalid session or token.");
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
        var deviceName = "name";
        var model = "model";
        var description = "description";
        List<string> photos = ["./photo1", "./photo2"];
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

        _deviceRepository
            .Setup(i => i.AddDevice(It.IsAny<Sensor>()));

        _companyRepository
            .Setup(i => i.UpdateCompany(It.IsAny<Company>()));

        // Act
        var act = () => _deviceService.RegisterSensor(token, deviceName, model, description,
            photos);

        // Assert
        act.Should().NotThrow();
        loggedUser.OwnedCompany.Devices.Should().HaveCount(1);
        loggedUser.OwnedCompany.Devices[0].Name.Should().Be(deviceName);
        loggedUser.OwnedCompany.Devices[0].Model.Should().Be(model);
        loggedUser.OwnedCompany.Devices[0].Description.Should().Be(description);
        loggedUser.OwnedCompany.Devices[0].Photos.Should().BeEquivalentTo(photos);
        _deviceRepository.VerifyAll();
        _sessionRepository.VerifyAll();
        _companyRepository.VerifyAll();
    }
}
