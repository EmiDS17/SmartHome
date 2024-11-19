using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ModeloValidador.Abstracciones;
using Moq;
using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Devices.DTOs;
using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.Persistence.Repositories;
using SmartHome.Persistence.Test.Utility;

namespace SmartHome.Persistence.Test;

[TestClass]
public class DeviceRepositoryTest
{
    private readonly DbContext _context = DbContextBuilder.BuildTestDbContext();
    private DeviceRepository _deviceRepository = null!;
    private Mock<IModeloValidador> _modelValidator = null!;

    [TestInitialize]
    public void Initialize()
    {
        _deviceRepository = new DeviceRepository(_context);
        _modelValidator = new Mock<IModeloValidador>(MockBehavior.Strict);
        _context.Database.EnsureCreated();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
    }

    [TestMethod]
    public void AddDevice_WhenInfoIsProvided_ShouldAddDeviceToDatabase()
    {
        // Arrange
        var owner = new User("Dummy", "Dummy",
            "dummy@email.com", "password",
            new Role("CompanyOwner") { Id = Role.CompanyOwner });

        var company = new Company("Dummy Company", owner,
            "testPath", 1234, _modelValidator.Object);
        var model = new Modelo("Model");
        var cameraArgs = new CreateCameraArgs
        {
            Name = "Camera",
            Model = model,
            Description = "Description",
            Photos = [],
            SupportsMotionDetection = true,
            SupportsPersonDetection = true
        };

        var deviceType = new DeviceType("Camera") { Id = DeviceType.Camera };
        var deviceToAdd = new Camera(cameraArgs, deviceType, company);

        // Act
        _deviceRepository.AddDevice(deviceToAdd);

        // Assert
        using var otherContext = DbContextBuilder.BuildTestDbContext();

        var devices = otherContext.Devices
            .Include(d => d.Company)
            .Include(d => d.Type)
            .ToList();

        devices.Should().HaveCount(1);

        var deviceSaved = (Camera)devices[0];
        deviceSaved.Id.Should().Be(deviceToAdd.Id);
        deviceSaved.Name.Should().Be(deviceToAdd.Name);
        deviceSaved.Model.Value.Should().BeEquivalentTo(deviceToAdd.Model.Value);
        deviceSaved.Description.Should().Be(deviceToAdd.Description);
        deviceSaved.Photos.Should().BeEmpty();
        deviceSaved.SupportsMotionDetection.Should().BeTrue();
    }

    [TestMethod]
    public void GetById_WhenDeviceExists_ShouldReturnDevice()
    {
        // Arrange
        var owner = new User("Dummy", "Dummy",
            "dummy@email.com", "password",
            new Role("CompanyOwner") { Id = Role.CompanyOwner });

        var company = new Company("Dummy Company", owner,
            "testPath", 1234, _modelValidator.Object);

        var model = new Modelo("Model");
        var sensorArgs = new CreateWindowSensorArgs("Sensor", model,
            "Description", []);

        var deviceType = new DeviceType("Sensor") { Id = DeviceType.WindowSensor };
        var deviceToAdd = new WindowSensor(sensorArgs, deviceType, company);

        var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.Devices.Add(deviceToAdd);
        otherContext.SaveChanges();

        // Act
        var device = _deviceRepository.GetById(deviceToAdd.Id);

        // Assert
        device.Should().NotBeNull();
        device.Id.Should().Be(deviceToAdd.Id);
        device.Name.Should().Be(deviceToAdd.Name);
        device.Model.Value.Should().BeEquivalentTo(deviceToAdd.Model.Value);
        device.Description.Should().Be(deviceToAdd.Description);
        device.Photos.Should().BeEmpty();
    }

    [TestMethod]
    public void GetAll_WhenDevicesExist_ShouldReturnAllDevices()
    {
        // Arrange
        var owner = new User("Dummy", "Dummy",
            "dummy@email.com", "password",
            new Role("CompanyOwner") { Id = Role.CompanyOwner });

        var company = new Company("Dummy Company", owner,
            "testPath", 1234, _modelValidator.Object);

        var model = new Modelo("Model");
        var cameraArgs = new CreateCameraArgs
        {
            Name = "Camera",
            Model = model,
            Description = "Description",
            Photos = [],
            SupportsMotionDetection = true,
            SupportsPersonDetection = true
        };

        var cameraType = new DeviceType("Camera") { Id = DeviceType.Camera };
        var camera = new Camera(cameraArgs, cameraType, company);

        var sensorArgs = new CreateWindowSensorArgs("Sensor", model,
            "Description", []);

        var sensorType = new DeviceType("Sensor") { Id = DeviceType.WindowSensor };
        var sensor = new WindowSensor(sensorArgs, sensorType, company);

        var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.Devices.Add(camera);
        otherContext.Devices.Add(sensor);
        otherContext.SaveChanges();

        // Act
        var devices = _deviceRepository.GetAll();

        // Assert
        devices.Should().HaveCount(2);
        devices.Exists(d => d.Id == camera.Id).Should().BeTrue();
        devices.Exists(d => d.Id == sensor.Id).Should().BeTrue();
    }

    [TestMethod]
    public void GetDeviceType_WhenDeviceTypeExists_ShouldReturnDeviceType()
    {
        // Arrange
        var deviceType = new DeviceType("Sensor") { Id = DeviceType.WindowSensor };
        var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.DeviceTypes.Add(deviceType);
        otherContext.SaveChanges();

        // Act
        var deviceTypeReturned = _deviceRepository.GetDeviceTypeById(deviceType.Id);

        // Assert
        deviceTypeReturned.Should().NotBeNull();
        deviceTypeReturned.Id.Should().Be(deviceType.Id);
        deviceTypeReturned.Type.Should().Be(deviceType.Type);
    }

    [TestMethod]
    public void GetAllDeviceTypes_WhenCalled_ShouldReturnAllDeviceTypes()
    {
        // Arrange
        var deviceType1 = new DeviceType("Sensor") { Id = DeviceType.WindowSensor };
        var deviceType2 = new DeviceType("Camera") { Id = DeviceType.Camera };

        var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.DeviceTypes.Add(deviceType1);
        otherContext.DeviceTypes.Add(deviceType2);
        otherContext.SaveChanges();

        // Act
        var deviceTypes = _deviceRepository.GetDeviceTypes();

        // Assert
        deviceTypes.Should().HaveCount(2);
        deviceTypes.Should().Contain(deviceType1);
        deviceTypes.Should().Contain(deviceType2);
    }

    [TestMethod]
    public void GetFilteredPaginatedDevices_WhenCalled_ShouldReturnFilteredDevices()
    {
        // Arrange
        var role = new Role("CompanyOwner") { Id = Role.CompanyOwner };
        var owner1 = new User("Dummy", "Dummy",
            "dummy@email.com", "password",
            role);
        var company1 = new Company("Dummy Company", owner1,
            "path", 1234, _modelValidator.Object);

        var owner2 = new User("Dummy", "Dummy",
            "email2@dummy.com", "password",
            role);
        var company2 = new Company("Dummy Company 2", owner2,
            "path", 4321, _modelValidator.Object);

        var model = new Modelo("Model");
        var cameraArgs = new CreateCameraArgs
        {
            Name = "Camera",
            Model = model,
            Description = "Description",
            Photos = [],
            SupportsMotionDetection = true,
            SupportsPersonDetection = true
        };

        var cameraType = new DeviceType("Camera") { Id = DeviceType.Camera };

        var camera1 = new Camera(cameraArgs, cameraType, company1);
        var camera2 = new Camera(cameraArgs, cameraType, company2);

        var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.Devices.Add(camera1);
        otherContext.Devices.Add(camera2);
        otherContext.SaveChanges();

        var filters = new DeviceFilters(companyName: "Dummy Company 2", deviceType: "Camera");

        // Act
        var devices = _deviceRepository
            .GetFilteredPaginatedDevices(1, 10,
                d => d.Company!.Name == filters.CompanyName
                     && d.Type.Type == filters.DeviceType);

        // Assert
        devices.Should().HaveCount(1);
        var device = devices.First();
        device.Company!.Name.Should().Be(filters.CompanyName);
        device.Type.Type.Should().Be(filters.DeviceType);
    }

    [TestMethod]
    public void GetFilteredDevicesCount_WhenCalled_ShouldReturnFilteredDevicesCount()
    {
        // Arrange
        var role = new Role("CompanyOwner") { Id = Role.CompanyOwner };
        var owner1 = new User("Dummy", "Dummy",
            "dummy@email.com", "password",
            role);
        var company1 = new Company("Dummy Company", owner1,
            "path", 1234, _modelValidator.Object);

        var owner2 = new User("Dummy", "Dummy",
            "email2@dummy.com", "password",
            role);
        var company2 = new Company("Dummy Company 2", owner2,
            "path", 4321, _modelValidator.Object);

        var model = new Modelo("Model");
        var cameraArgs = new CreateCameraArgs
        {
            Name = "Camera",
            Model = model,
            Description = "Description",
            Photos = [],
            SupportsMotionDetection = true,
            SupportsPersonDetection = true
        };

        var cameraType = new DeviceType("Camera") { Id = DeviceType.Camera };

        var camera1 = new Camera(cameraArgs, cameraType, company1);
        var camera2 = new Camera(cameraArgs, cameraType, company2);

        var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.Devices.Add(camera1);
        otherContext.Devices.Add(camera2);
        otherContext.SaveChanges();

        var filters = new DeviceFilters(companyName: "Dummy Company 2", deviceType: "Camera");

        // Act
        var count = _deviceRepository.GetFilteredDevicesCount(
            d => d.Company!.Name == filters.CompanyName
                 && d.Type.Type == filters.DeviceType);

        // Assert
        count.Should().Be(1);
    }
}
