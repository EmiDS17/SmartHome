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
            .Include(d => d.Company)
            .Include(d => d.Type)
            .ToList();

        devices.Should().HaveCount(1);

        Camera deviceSaved = (Camera)devices[0];
        deviceSaved.Id.Should().Be(deviceToAdd.Id);
        deviceSaved.Name.Should().Be(deviceToAdd.Name);
        deviceSaved.Model.Should().Be(deviceToAdd.Model);
        deviceSaved.Description.Should().Be(deviceToAdd.Description);
        deviceSaved.Photos.Should().BeEmpty();
        deviceSaved.SupportsMotionDetection.Should().BeTrue();
    }
}
