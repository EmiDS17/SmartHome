using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Test.CompanyTests;

[TestClass]
public class CompanyTest
{
    private User _user = null!;
    private int _rut;

    [TestInitialize]
    public void TestInitialize()
    {
        _user = new User("John", "Doe",
            "email@email.com",
            "password",
            new Role("CompanyOwner"));
        _user.Role.AddPermission(new Permit { Id = Permit.CreateCompany, Name = "CreateCompany" });

        _rut = 123456789;
    }

    #region error cases

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [ExpectedException(typeof(ArgumentNullException))]
    public void CompanyNameNullOrEmpty_ShouldThrowException(string? name)
    {
        // Arrange
        var logoAddress = "./logoAddress";

        // Act
        _ = new Company(name, _user, logoAddress, _rut, "modeloValidador");
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [ExpectedException(typeof(ArgumentNullException))]
    public void CompanyLogoAddressNullOrEmpty_ShouldThrowException(string? logoAddress)
    {
        // Arrange
        var name = "name";

        // Act
        _ = new Company(name, _user, logoAddress, _rut, "modeloValidador");
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CompanyName_WithMoreThan50Characters_ShouldThrowException()
    {
        // Arrange
        var name = new string('a', 51);
        var logoAddress = "./logoAddress";

        // Act
        _ = new Company(name, _user, logoAddress, _rut, "modeloValidador");
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void LogoPath_WithMoreThan75Characters_ShouldThrowException()
    {
        // Arrange
        var name = "name";
        var logoAddress = new string('a', 76);

        // Act
        _ = new Company(name, _user, logoAddress, _rut, "modeloValidador");
    }

    #endregion

    [TestMethod]
    public void ValidCompanyArgs_ShouldCreateCompany()
    {
        // Arrange
        var name = "name";
        var logoPath = "./logoAddress";

        // Act
        var company = new Company(name, _user, logoPath, _rut, "modeloValidador");

        // Assert
        Assert.AreEqual(name, company.Name);
        Assert.AreEqual(logoPath, company.LogoPath);
        Assert.AreEqual(_rut, company.Rut);
    }
}
