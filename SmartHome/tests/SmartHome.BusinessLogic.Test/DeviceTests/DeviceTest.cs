using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Test.DeviceTests;

[TestClass]
public class DeviceTest
{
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
        var photos = new List<string>();
        var companyOwner = new User("John", "Doe",
            "email@email.com", "password",
            new Role("CompanyOwner"));
        var company = new Company("name", companyOwner,
            "./logoAddress", 123456789);
        var supportsMotionDetection = true;
        var supportsPersonDetection = true;

        // Act
        _ = new Camera(name, model, description, photos,
            company, supportsMotionDetection, supportsPersonDetection);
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
        var photos = new List<string>();
        var companyOwner = new User("John", "Doe",
            "email@email.com", "password",
            new Role("CompanyOwner"));
        var company = new Company("name", companyOwner,
            "./logoAddress", 123456789);
        var supportsMotionDetection = true;
        var supportsPersonDetection = true;

        // Act
        _ = new Camera(name, model, description, photos,
            company, supportsMotionDetection, supportsPersonDetection);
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
        var photos = new List<string>();
        var companyOwner = new User("John", "Doe",
            "email@email.com", "password",
            new Role("CompanyOwner"));
        var company = new Company("name", companyOwner,
            "./logoAddress", 123456789);
        var supportsMotionDetection = true;
        var supportsPersonDetection = true;

        // Act
        _ = new Camera(name, model, description, photos,
            company, supportsMotionDetection, supportsPersonDetection);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void DeviceCompanyNull_ShouldThrowException()
    {
        // Arrange
        var name = "name";
        var model = "model";
        var description = "description";
        var photos = new List<string>();
        var supportsMotionDetection = true;
        var supportsPersonDetection = true;

        // Act
        _ = new Camera(name, model, description, photos,
            null, supportsMotionDetection, supportsPersonDetection);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void DeviceName_LongerThan50Chars_ShouldThrowException()
    {
        // Arrange
        var name = new string('a', 51);
        var model = "model";
        var description = "description";
        var photos = new List<string>();
        var companyOwner = new User("John", "Doe",
            "email@email.com", "password",
            new Role("CompanyOwner"));
        var company = new Company("name", companyOwner,
            "./logoAddress", 123456789);

        // Act
        _ = new Camera(name, model, description, photos,
            company, true, true);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void DeviceModel_LongerThan50Chars_ShouldThrowException()
    {
        // Arrange
        var name = "name";
        var model = new string('a', 51);
        var description = "description";
        var photos = new List<string>();
        var companyOwner = new User("John", "Doe",
            "email@email.com", "password",
            new Role("CompanyOwner"));
        var company = new Company("name", companyOwner,
            "./logoAddress", 123456789);

        // Act
        _ = new Camera(name, model, description, photos,
            company, true, true);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void DeviceDescription_LongerThan500Chars_ShouldThrowException()
    {
        // Arrange
        var name = "name";
        var model = "model";
        var description = new string('a', 500);
        var photos = new List<string>();
        var companyOwner = new User("John", "Doe",
            "email@email.com", "password",
            new Role("CompanyOwner"));
        var company = new Company("name", companyOwner,
            "./logoAddress", 123456789);

        // Act
        _ = new Camera(name, model, description, photos,
            company, true, true);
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
        var companyOwner = new User("John", "Doe",
            "email@email.com", "password",
            new Role("CompanyOwner"));
        var company = new Company("name", companyOwner,
            "./logoAddress", 123456789);
        var supportsMotionDetection = true;
        var supportsPersonDetection = true;

        // Act
        var camera = new Camera(name, model, description, photos,
            company, supportsMotionDetection, supportsPersonDetection);

        // Assert
        Assert.AreEqual(name, camera.Name);
        Assert.AreEqual(model, camera.Model);
        Assert.AreEqual(description, camera.Description);
        Assert.AreEqual(photos, camera.Photos);
        Assert.AreEqual(company, camera.Company);
        Assert.AreEqual(supportsMotionDetection, camera.SupportsMotionDetection);
        Assert.AreEqual(supportsPersonDetection, camera.SupportsPersonDetection);
    }
}
