using SmartHome.BusinessLogic.Companies.Entities;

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

        // Act
        _ = new Company(name, logoAddress, rut);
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

        // Act
        _ = new Company(name, logoAddress, rut);
    }

    #endregion

    [TestMethod]
    public void ValidUserArgs_ShouldCreateCompany()
    {
        // Arrange
        var name = "name";
        var logoPath = "./logoAddress";
        var rut = 123456789;

        // Act
        var company = new Company(name, logoPath, rut);

        // Assert
        Assert.AreEqual(name, company.Name);
        Assert.AreEqual(logoPath, company.LogoPath);
        Assert.AreEqual(rut, company.Rut);
    }
}
