using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Test.UserTests;

[TestClass]
public class UserTest
{
    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    public void FirstNameNullOrEmpty_ShouldThrowException(string firstName)
    {
        // Arrange
        var lastName = "lastname";
        var email = "email";
        var password = "password";
        var role = new Role("role", []);

        // Act
        var exception = Assert.ThrowsException<ArgumentNullException>(() =>
        {
            _ = new User(firstName, lastName, email, password, role);
        });

        // Assert
        Assert.AreEqual("First name cannot be null or empty", exception.Message);
    }
}
