using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Test.UserTests;

[TestClass]
public class UserTest
{
    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [ExpectedException(typeof(ArgumentNullException))]
    public void FirstNameNullOrEmpty_ShouldThrowException(string? firstName)
    {
        // Arrange
        var lastName = "lastname";
        var email = "email";
        var password = "password";
        var role = new Role("role", []);

        // Act
        var user = new User(firstName, lastName, email, password, role);
    }
}
