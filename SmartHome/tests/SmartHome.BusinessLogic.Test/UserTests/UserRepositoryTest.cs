using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Test.Utility;
using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.BusinessLogic.Users.Repositories;

namespace SmartHome.BusinessLogic.Test.UserTests;

[TestClass]
public class UserRepositoryTest
{
    private readonly DbContext _context = DbContextBuilder.BuildTestDbContext();
    private UserRepository _userRepository = null!;

    [TestInitialize]
    public void Initialize()
    {
        _userRepository = new UserRepository(_context);
        _context.Database.EnsureCreated();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
    }

    [TestMethod]
    public void AddUser_WhenInfoIsProvided_ShouldAddUserToDatabase()
    {
        // Arrange
        var user = new User("Dummy", "Dummy",
            "email@email.com", "password",
            new Role("HomeOwner") { Id = Role.HomeOwner });

        // Act
        _userRepository.AddUser(user);

        // Assert
        using var otherContext = DbContextBuilder.BuildTestDbContext();
        var users = otherContext.Users
            .Include(u => u.Role)
            .ToList();

        users.Should().HaveCount(1);
        var addedUser = users.First();
        addedUser.FirstName.Should().Be(user.FirstName);
        addedUser.LastName.Should().Be(user.LastName);
        addedUser.Email.Should().Be(user.Email);
        addedUser.Password.Should().Be(user.Password);
        addedUser.Role.Id.Should().Be(user.Role.Id);
    }

    [TestMethod]
    public void Exists_WhenUserExists_ShouldReturnTrue()
    {
        // Arrange
        var user = new User("Dummy", "Dummy",
            "email@email.com", "password",
            new Role("HomeOwner") { Id = Role.HomeOwner });

        var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.Users.Add(user);
        otherContext.SaveChanges();

        // Act
        var exists = _userRepository.Exists(u => u.Email == user.Email);

        // Assert
        exists.Should().BeTrue();
    }

    [TestMethod]
    public void Exists_WhenUserDoesNotExist_ShouldReturnFalse()
    {
        // Act
        var exists = _userRepository.Exists(u => u.Email == "nonexistent@email.com");

        // Assert
        exists.Should().BeFalse();
    }

    [TestMethod]
    public void GetUserBy_WhenUserExists_ShouldReturnUser()
    {
        // Arrange
        var user = new User("Dummy", "Dummy",
            "email@email.com", "password",
            new Role("HomeOwner") { Id = Role.HomeOwner });

        _userRepository.AddUser(user);

        // Act
        var userFromDb = _userRepository.GetUserBy(u => u.Email == user.Email);

        // Assert
        userFromDb.Should().NotBeNull();
        userFromDb.FirstName.Should().Be(user.FirstName);
        userFromDb.LastName.Should().Be(user.LastName);
        userFromDb.Email.Should().Be(user.Email);
        userFromDb.Password.Should().Be(user.Password);
    }

    [TestMethod]
    public void UpdateUser_WhenUserExists_ShouldUpdateUser()
    {
        // Arrange
        var user = new User("Dummy", "Dummy",
            "email@email.com", "password",
            new Role("HomeOwner") { Id = Role.HomeOwner });
        var company = new Company("Dummy Company", user, "testPath", 1234);

        using var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.Users.Add(user);
        otherContext.Companies.Add(company);
        otherContext.SaveChanges();

        user.OwnedCompany = company;
        user.IsIncomplete = false;

        // Act
        _userRepository.UpdateUser(user);

        // Assert
        var updatedUser = otherContext.Users
            .Include(u => u.OwnedCompany)
            .First();

        updatedUser.OwnedCompany.Should().NotBeNull();
        updatedUser.OwnedCompany.Name.Should().Be(company.Name);
        updatedUser.OwnedCompany.LogoPath.Should().Be(company.LogoPath);
        updatedUser.OwnedCompany.Rut.Should().Be(company.Rut);
        updatedUser.IsIncomplete.Should().BeFalse();
    }

    [TestMethod]
    public void GetAllUsers_WhenUsersExist_ShouldReturnAllUsers()
    {
        // Arrange
        var role1 = new Role("HomeOwner") { Id = Role.HomeOwner };
        var user1 = new User("Dummy", "Dummy",
            "email@email.com", "password",
            role1);

        var role2 = new Role("CompanyOwner") { Id = Role.CompanyOwner };
        var user2 = new User("Dummy2", "Dummy2",
            "email2@email.com", "password2",
            role2);

        using var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.Roles.Add(role1);
        otherContext.Roles.Add(role2);
        otherContext.Users.Add(user1);
        otherContext.Users.Add(user2);
        otherContext.SaveChanges();

        // Act
        var users = _userRepository.GetAllUsers();

        // Assert
        users.Should().HaveCount(2);
        users[0].FirstName.Should().Be(user2.FirstName);
        users[0].LastName.Should().Be(user2.LastName);
        users[0].Email.Should().Be(user2.Email);
        users[0].Password.Should().Be(user2.Password);
        users[0].Role.Id.Should().Be(user2.Role.Id);

        users[1].FirstName.Should().Be(user1.FirstName);
        users[1].LastName.Should().Be(user1.LastName);
        users[1].Email.Should().Be(user1.Email);
        users[1].Password.Should().Be(user1.Password);
        users[1].Role.Id.Should().Be(user1.Role.Id);
    }
}
