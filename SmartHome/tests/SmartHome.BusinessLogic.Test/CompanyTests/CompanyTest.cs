using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Test.CompanyTests;

[TestClass]
public class CompanyTest
{
    #region error cases

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [ExpectedException(typeof(ArgumentNullException))]
    public void CompanyNameNullOrEmpty_ShouldThrowException(string? name)
    {
        // Arrange
        var logoAddress = "./logoAddress";
        var rut = 123456789;
        var user = new User("John", "Doe",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));

        // Act
        _ = new Company(name, user, logoAddress, rut);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [ExpectedException(typeof(ArgumentNullException))]
    public void CompanyLogoAddressNullOrEmpty_ShouldThrowException(string? logoAddress)
    {
        // Arrange
        var name = "name";
        var rut = 123456789;
        var user = new User("John", "Doe",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));

        // Act
        _ = new Company(name, user, logoAddress, rut);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CompanyName_WithMoreThan50Characters_ShouldThrowException()
    {
        // Arrange
        var name = new string('a', 51);
        var logoAddress = "./logoAddress";
        var rut = 123456789;
        var user = new User("John", "Doe",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        user.Role.AddPermission(Permit.CreateCompany);

        // Act
        _ = new Company(name, user, logoAddress, rut);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void LogoPath_WithMoreThan75Characters_ShouldThrowException()
    {
        // Arrange
        var name = "name";
        var logoAddress = new string('a', 76);
        var rut = 123456789;
        var user = new User("John", "Doe",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        user.Role.AddPermission(Permit.CreateCompany);

        // Act
        _ = new Company(name, user, logoAddress, rut);
    }

    #endregion

    [TestMethod]
    public void ValidUserArgs_ShouldCreateCompany()
    {
        // Arrange
        var name = "name";
        var logoPath = "./logoAddress";
        var rut = 123456789;
        var user = new User("John", "Doe",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));

        // Act
        var company = new Company(name, user, logoPath, rut);

        // Assert
        Assert.AreEqual(name, company.Name);
        Assert.AreEqual(logoPath, company.LogoPath);
        Assert.AreEqual(rut, company.Rut);
    }
}
