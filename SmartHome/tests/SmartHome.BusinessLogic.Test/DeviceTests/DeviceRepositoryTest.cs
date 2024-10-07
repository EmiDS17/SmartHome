using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Devices;
using SmartHome.BusinessLogic.Devices.DTOs;
using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.BusinessLogic.Test.Utility;
using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Test.DeviceTests;

[TestClass]
public class DeviceRepositoryTest
{
    private readonly DbContext _context = DbContextBuilder.BuildTestDbContext();
    private DeviceRepository _deviceRepository = null!;

    [TestInitialize]
    public void Initialize()
    {
        _deviceRepository = new DeviceRepository(_context);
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
            "testPath", 1234);

        var cameraArgs = new CreateCameraArgs
        {
            Name = "Camera",
            Model = "Model",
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
            .Include(device => device.Company).ToList();

        Assert.AreEqual(1, devices.Count);

        var addedDevice = devices.First();
        addedDevice.Should().BeEquivalentTo(deviceToAdd);
        addedDevice.Company.Should().BeEquivalentTo(company);
    }
}
