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

    #endregion
}
