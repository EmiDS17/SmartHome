using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Test.DeviceTests;

[TestClass]
public class DeviceTest
{
    private User _companyOwner = null!;
    private Company _company = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _companyOwner = new User("John", "Doe",
            "email@email.com", "password",
            new Role("CompanyOwner"));
        _company = new Company("name", _companyOwner,
            "./logoAddress", 123456789);
    }

    #region error cases

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [ExpectedException(typeof(ArgumentNullException))]
    public void DeviceNameNullOrEmpty_ShouldThrowException(string? name)
    {
        // Arrange
        var model = "model";
        var description = "description";
        var deviceType = new DeviceType("Camera") { Id = DeviceType.Camera };

        // Act
        _ = new Camera(name, model, description, deviceType, [],
            _company, true, true);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [ExpectedException(typeof(ArgumentNullException))]
    public void DeviceModelNullOrEmpty_ShouldThrowException(string? model)
    {
        // Arrange
        var name = "name";
        var description = "description";
        var deviceType = new DeviceType("Camera") { Id = DeviceType.Camera };

        // Act
        _ = new Camera(name, model, description, deviceType, [],
            _company, true, true);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [ExpectedException(typeof(ArgumentNullException))]
    public void DeviceDescriptionNullOrEmpty_ShouldThrowException(string? description)
    {
        // Arrange
        var name = "name";
        var model = "model";
        var deviceType = new DeviceType("Camera") { Id = DeviceType.Camera };

        // Act
        _ = new Camera(name, model, description, deviceType, [],
            _company, true, true);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void DeviceCompanyNull_ShouldThrowException()
    {
        // Arrange
        var name = "name";
        var model = "model";
        var description = "description";
        var deviceType = new DeviceType("Camera") { Id = DeviceType.Camera };

        // Act
        _ = new Camera(name, model, description, deviceType, [],
            null, true, true);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void DeviceName_LongerThan50Chars_ShouldThrowException()
    {
        // Arrange
        var name = new string('a', 51);
        var model = "model";
        var description = "description";
        var deviceType = new DeviceType("Camera") { Id = DeviceType.Camera };

        // Act
        _ = new Camera(name, model, description, deviceType, [],
            _company, true, true);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void DeviceModel_LongerThan50Chars_ShouldThrowException()
    {
        // Arrange
        var name = "name";
        var model = new string('a', 51);
        var description = "description";
        var deviceType = new DeviceType("Camera") { Id = DeviceType.Camera };

        // Act
        _ = new Camera(name, model, description, deviceType, [],
            _company, true, true);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void DeviceDescription_LongerThan500Chars_ShouldThrowException()
    {
        // Arrange
        var name = "name";
        var model = "model";
        var description = new string('a', 501);
        var deviceType = new DeviceType("Camera") { Id = DeviceType.Camera };

        // Act
        _ = new Camera(name, model, description, deviceType, [],
            _company, true, true);
    }

    #endregion

    [TestMethod]
    public void ValidDeviceArgs_ShouldCreateCamera()
    {
        // Arrange
        var name = "name";
        var model = "model";
        var description = "description";
        var photos = new List<string>();
        var supportsMotionDetection = true;
        var supportsPersonDetection = true;
        var deviceType = new DeviceType("Camera") { Id = DeviceType.Camera };

        // Act
        var camera = new Camera(name, model, description, deviceType, photos,
            _company, supportsMotionDetection, supportsPersonDetection);

        // Assert
        Assert.AreEqual(name, camera.Name);
        Assert.AreEqual(model, camera.Model);
        Assert.AreEqual(description, camera.Description);
        Assert.AreEqual(photos, camera.Photos);
        Assert.AreEqual(_company, camera.Company);
        Assert.AreEqual(supportsMotionDetection, camera.SupportsMotionDetection);
        Assert.AreEqual(supportsPersonDetection, camera.SupportsPersonDetection);
    }
}
