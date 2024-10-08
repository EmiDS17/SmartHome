using SmartHome.BusinessLogic.Homes.Entities;
using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Test.UserTests;

[TestClass]
public class PermitTest
{
    [TestMethod]
    public void ValidUserArgs_ShouldCreateUser()
    {
        // Arrange
        var name = "name";

        // Act
        var permit = new Permit(name);

        // Assert
        Assert.AreEqual(name, permit.Name);
        Assert.AreEqual(name, permit.ToString());
    }
}
