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
    #endregion
}
