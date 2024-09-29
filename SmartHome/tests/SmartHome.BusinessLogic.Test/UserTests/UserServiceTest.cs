using FluentAssertions;
using Moq;
using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.BusinessLogic.Users.Repositories;
using SmartHome.BusinessLogic.Users.Services;

namespace SmartHome.BusinessLogic.Test.UserTests;

[TestClass]
public class UserServiceTest
{
    [TestMethod]
    public void RegisterAsHomeOwner_WithDuplicatedUser_ShouldThrowException()
    {
        // Arrange
        var user = new User(
            "John",
            "Doe",
            "email@email.com",
            "password",
            new Role("HomeOwner", []));

        var userRepositoryMock = new Mock<IUserRepository>(MockBehavior.Strict);
        userRepositoryMock
            .Setup(i => i.Exists(u => u.Email == user.Email))
            .Returns(true);
        var userService = new UserService(userRepositoryMock.Object);

        // Act
        var act = () => userService.RegisterAsHomeOwner(user);

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("A user with this email already exists");
        userRepositoryMock.VerifyAll();
    }
}
