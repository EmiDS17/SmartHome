using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ModeloValidador.Abstracciones;
using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.BusinessLogic.Homes.Entities;
using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.Persistence.Repositories;
using SmartHome.Persistence.Test.Utility;

namespace SmartHome.Persistence.Test;

[TestClass]
public class HomeRepositoryTest
{
    private readonly DbContext _context = DbContextBuilder.BuildTestDbContext();
    private HomeRepository _homeRepository = null!;

    [TestInitialize]
    public void Initilize()
    {
        _homeRepository = new HomeRepository(_context);
        _context.Database.EnsureCreated();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
    }

    [TestMethod]
    public void Add_WhenInfoIsProvided_ShouldReturnHome()
    {
        // Arrange
        var home = new Home(Guid.NewGuid(), "Name", "TestAddress", 1234, "1234", "1234", 4, []);

        // Act
        _homeRepository.Add(home);

        // Assert
        using var otherContext = DbContextBuilder.BuildTestDbContext();

        var homes = otherContext.Homes.ToList();

        homes.Should().HaveCount(1);
        var homeSaved = homes[0];
        homeSaved.Id.Should().Be(home.Id);
        homeSaved.AddressNumber.Should().Be(home.AddressNumber);
    }

    // [TestMethod]
    // public void AddAssociatedDevice_WhenInfoIsProvided_ShouldReturnAssociatedDevice()
    // {
    //     // Arrange
    //     var home = new Home(Guid.NewGuid(), "Name", "TestAddress", 1234, "1234", "1234", 4, []);
    //
    //     var loggedUser = new User("John", "Doe",
    //         "email@email.com", "password",
    //         new Role("CompanyOwner"));
    //
    //     var company = new Company("name", loggedUser,
    //         "./logoAddress", 123456789, "validador");
    //     var device = new WindowSensor("sensor", new Modelo("modelo"), "descripcion", new DeviceType("Sensor"),
    //         company, []);
    //     var associatedDevice = new AssociatedDevice(device.Id, home.Id, "C320");
    //
    //     loggedUser.Role.AddPermission(new Permit { Id = Permit.CreateCamera, Name = "CreateCamera" });
    //     loggedUser.OwnedCompany = company;
    //     loggedUser.IsIncomplete = false;
    //
    //     // Act
    //     home.AssociatedDevices.Add(associatedDevice);
    //
    //     _homeRepository.AddAssociatedDevice(associatedDevice);
    //
    //     // Assert
    //     using var otherContext = DbContextBuilder.BuildTestDbContext();
    //
    //     var associatedDevices = otherContext.AssociatedDevices.ToList();
    //
    //     associatedDevices.Should().HaveCount(1);
    //     var associatedDeviceSaved = associatedDevices[0];
    //     associatedDeviceSaved.HardwareId.Should().Be(associatedDevice.HardwareId);
    // }

    [TestMethod]
    public void GetById_WhenHomeExists_ShouldReturnHome()
    {
        // Arrange
        var home = new Home(Guid.NewGuid(), "Name", "TestAddress", 1234, "1234", "1234", 4, []);
        _context.Add(home);
        _context.SaveChanges();

        // Act
        var homeFound = _homeRepository.GetById(home.Id);

        // Assert
        homeFound.Should().NotBeNull();
        homeFound.Id.Should().Be(home.Id);
    }

    [TestMethod]
    public void GetById_WhenHomeDoesNotExist_ShouldReturnNull()
    {
        // Arrange
        var home = new Home(Guid.NewGuid(), "Name", "TestAddress", 1234, "1234", "1234", 4, []);
        _context.Add(home);
        _context.SaveChanges();

        // Act
        var homeFound = _homeRepository.GetById(Guid.NewGuid());

        // Assert
        homeFound.Should().BeNull();
    }

    [TestMethod]
    public void Exists_WhenHomeExists_ShouldReturnTrue()
    {
        // Arrange
        var home = new Home(Guid.NewGuid(), "Name", "TestAddress", 1234, "1234", "1234", 4, []);
        _context.Add(home);
        _context.SaveChanges();

        // Act
        var exists = _homeRepository.Exists(home.Id);

        // Assert
        exists.Should().BeTrue();
    }

    [TestMethod]
    public void Exists_WhenHomeDoesNotExist_ShouldReturnFalse()
    {
        // Arrange
        var home = new Home(Guid.NewGuid(), "Name", "TestAddress", 1234, "1234", "1234", 4, []);
        _context.Add(home);
        _context.SaveChanges();

        // Act
        var exists = _homeRepository.Exists(Guid.NewGuid());

        // Assert
        exists.Should().BeFalse();
    }

    [TestMethod]
    public void Delete_WhenHomeExists_ShouldDeleteHome()
    {
        // Arrange
        var home = new Home(Guid.NewGuid(), "Name", "TestAddress", 1234, "1234", "1234", 4, []);
        _context.Add(home);
        _context.SaveChanges();

        // Act
        _homeRepository.Delete(home.Id);
        var otherContext = DbContextBuilder.BuildTestDbContext();

        // Assert
        var homeFound = otherContext.Homes.FirstOrDefault(h => h.Id == home.Id);
        homeFound.Should().BeNull();
    }

    [TestMethod]
    public void Update_WhenHomeExists_ShouldUpdateHome()
    {
        // Arrange
        var home = new Home(Guid.NewGuid(), "Name", "TestAddress", 1234, "1234", "1234", 4, []);
        _context.Add(home);
        _context.SaveChanges();
        var user = new User("User", "Test", "Test@Test", "12345678", new Role("HomeOwner"));
        var userGuid = user.Id;

        // Act
        var associatedHome = new AssociatedHome(userGuid, home.Id, false);
        _context.Add(user);
        _context.Add(associatedHome);
        _context.SaveChanges();
        home.Members.Add(associatedHome);

        _homeRepository.Update(home);
        var otherContext = DbContextBuilder.BuildTestDbContext();

        // Assert
        var homeFound = otherContext.Homes.Include(x => x.Members).FirstOrDefault(h => h.Id == home.Id);
        homeFound?.Members[0].UserId.Should().Be(userGuid);
    }

    [TestMethod]
    public void GetHomeByHardwareId_WhenHomeDoesNotExists_ShouldReturnNull()
    {
        var hardwareId = Guid.NewGuid();

        // Act
        var homeFound = _homeRepository.GetHomeByHardware(hardwareId);

        // Assert
        homeFound.Should().BeNull();
    }

    // [TestMethod]
    // public void GetHomeByHardwareId_WhenHomeExists_ShouldReturnHome()
    // {
    //     var home = new Home(Guid.NewGuid(), "Name", "TestAddress", 1234, "1234", "1234", 4, []);
    //     var associatedDevice = new AssociatedDevice(Guid.NewGuid(), home.Id, "C320");
    //     var hardwareId = associatedDevice.HardwareId;
    //     home.AssociatedDevices.Add(associatedDevice);
    //     _context.Add(home);
    //     _context.SaveChanges();
    //
    //     // Act
    //     var homeFound = _homeRepository.GetHomeByHardware(hardwareId);
    //
    //     // Assert
    //     homeFound.Should().Be(home);
    // }

    [TestMethod]
    public void GetHomePermitById_WhenPermitDoesNotExist_ShouldReturnNull()
    {
        var homepermit = Guid.NewGuid();
        var permit = _homeRepository.GetHomePermitById(homepermit);
        permit.Should().BeNull();
    }

    [TestMethod]
    public void GetHomePermitById_WhenPermitExist_ShouldReturnPermit()
    {
        var permitId = HomePermit.ReceiveNotifications;
        var homePermit = new HomePermit(permitId, "RecieveNotifications");
        _context.Add(homePermit);
        _context.SaveChanges();

        var permitFound = _homeRepository.GetHomePermitById(permitId);

        permitFound.Should().Be(homePermit);
    }
}
