using SmartHome.BusinessLogic.Homes.Entities;
using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Test.UserTests;

[TestClass]
public class UserTest
{
    #region error cases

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
        var role = new Role("role");

        // Act
        _ = new User(firstName, lastName, email, password, role);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [ExpectedException(typeof(ArgumentNullException))]
    public void LastNameNullOrEmpty_ShouldThrowException(string? lastName)
    {
        // Arrange
        var firstName = "firstname";
        var email = "email";
        var password = "password";
        var role = new Role("role");

        // Act
        _ = new User(firstName, lastName, email, password, role);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [ExpectedException(typeof(ArgumentNullException))]
    public void EmailNullOrEmpty_ShouldThrowException(string? email)
    {
        // Arrange
        var firstName = "firstname";
        var lastName = "lastname";
        var password = "password";
        var role = new Role("role");

        // Act
        _ = new User(firstName, lastName, email, password, role);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NonValidEmail_ShouldThrowException()
    {
        // Arrange
        var firstName = "firstname";
        var lastName = "lastname";
        var email = "email";
        var password = "password";
        var role = new Role("role");

        // Act
        _ = new User(firstName, lastName, email, password, role);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [ExpectedException(typeof(ArgumentNullException))]
    public void PasswordNullOrEmpty_ShouldThrowException(string? password)
    {
        // Arrange
        var firstName = "firstname";
        var lastName = "lastname";
        var email = "email@email.com";
        var role = new Role("role");

        // Act
        _ = new User(firstName, lastName, email, password, role);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void FirstName_LongerThan50Chars_ShouldThrowException()
    {
        // Arrange
        var firstName = new string('a', 51);
        var lastName = "lastname";
        var email = "email@email.com";
        var password = "password";
        var role = new Role("role");

        // Act
        _ = new User(firstName, lastName, email, password, role);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void LastName_LongerThan50Chars_ShouldThrowException()
    {
        // Arrange
        var firstName = "firstname";
        var lastName = new string('a', 51);
        var email = "email@email.com";
        var password = "password";
        var role = new Role("role");

        // Act
        _ = new User(firstName, lastName, email, password, role);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Email_LongerThan50Chars_ShouldThrowException()
    {
        // Arrange
        var firstName = "firstname";
        var lastName = "lastname";
        var email = new string('a', 51) + "@email.com";
        var password = "password";
        var role = new Role("role");

        // Act
        _ = new User(firstName, lastName, email, password, role);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Password_LongerThan50Chars_ShouldThrowException()
    {
        // Arrange
        var firstName = "firstname";
        var lastName = "lastname";
        var email = "email@email.com";
        var password = new string('a', 51);
        var role = new Role("role");

        // Act
        _ = new User(firstName, lastName, email, password, role);
    }

    #endregion

    [TestMethod]
    public void ValidUserArgs_ShouldCreateUser()
    {
        // Arrange
        var firstName = "firstname";
        var lastName = "lastname";
        var email = "email@email.com";
        var password = "password";
        var photo = "photo1";

        var role = new Role("role");

        // Act
        var user = new User(firstName, lastName, email, password, role);
        user.Photo = photo;

        // Assert
        Assert.AreEqual(firstName, user.FirstName);
        Assert.AreEqual(lastName, user.LastName);
        Assert.AreEqual(email, user.Email);
        Assert.AreEqual(password, user.Password);
        Assert.AreEqual(role, user.Role);
        Assert.AreEqual(photo, user.Photo);
    }
}
