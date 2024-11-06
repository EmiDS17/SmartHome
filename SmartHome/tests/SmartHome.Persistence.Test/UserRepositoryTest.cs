using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ModeloValidador.Abstracciones;
using Moq;
using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.Persistence.Repositories;
using SmartHome.Persistence.Test.Utility;

namespace SmartHome.Persistence.Test;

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

        var modelValidator = new Mock<IModeloValidador>();

        var company = new Company("Dummy Company", user,
            "testPath", 1234, modelValidator.Object);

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

        var userAdded1 = users.First(u => u.Email == user1.Email);
        userAdded1.FirstName.Should().Be(user1.FirstName);
        userAdded1.LastName.Should().Be(user1.LastName);
        userAdded1.Email.Should().Be(user1.Email);
        userAdded1.Password.Should().Be(user1.Password);
        userAdded1.Role.Id.Should().Be(user1.Role.Id);

        var userAdded2 = users.First(u => u.Email == user2.Email);
        userAdded2.FirstName.Should().Be(user2.FirstName);
        userAdded2.LastName.Should().Be(user2.LastName);
        userAdded2.Email.Should().Be(user2.Email);
        userAdded2.Password.Should().Be(user2.Password);
        userAdded2.Role.Id.Should().Be(user2.Role.Id);
    }

    [TestMethod]
    public void GetById_WhenUserExists_ShouldReturnUser()
    {
        // Arrange
        var user = new User("Dummy", "Dummy",
            "email@email.com", "password",
            new Role("HomeOwner") { Id = Role.HomeOwner });

        using var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.Users.Add(user);
        otherContext.SaveChanges();

        // Act
        var userFromDb = _userRepository.GetById(user.Id);

        // Assert
        userFromDb.Should().NotBeNull();
        userFromDb.FirstName.Should().Be(user.FirstName);
        userFromDb.LastName.Should().Be(user.LastName);
        userFromDb.Email.Should().Be(user.Email);
        userFromDb.Password.Should().Be(user.Password);
        userFromDb.Role.Id.Should().Be(user.Role.Id);
    }

    [TestMethod]
    public void DeleteUser_WhenUserExists_ShouldDeleteUser()
    {
        // Arrange
        var user = new User("Dummy", "Dummy",
            "email@email.com", "password",
            new Role("Admin") { Id = Role.Admin });

        using var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.Users.Add(user);
        otherContext.SaveChanges();

        // Act
        _userRepository.DeleteUser(user);

        // Assert
        var userFromDb = otherContext.Users.FirstOrDefault(u => u.Id == user.Id);
        userFromDb.Should().BeNull();
    }

    [TestMethod]
    public void GetFilteredPaginatedUsers_WhenUsersExist_ShouldReturnFilteredUsers()
    {
        // Arrange
        var role1 = new Role("HomeOwner") { Id = Role.HomeOwner };
        var user1 = new User("Dummy", "Dummy",
            "dummy@email.com", "password",
            role1);

        var role2 = new Role("CompanyOwner") { Id = Role.CompanyOwner };
        var user2 = new User("Dummy2", "Dummy2",
            "dummy2@email.com", "password2",
            role2);

        var user3 = new User("Dummy3", "Dummy3",
            "dummy3@email.com", "password3",
            role1);

        using var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.Roles.Add(role1);
        otherContext.Roles.Add(role2);
        otherContext.Users.Add(user1);
        otherContext.Users.Add(user2);
        otherContext.Users.Add(user3);
        otherContext.SaveChanges();

        // Act
        var users = _userRepository.GetFilteredPaginatedUsers(1, 1,
            u => u.Role.Id == Role.HomeOwner && u.FullName.Contains("Dummy Dummy"));

        // Assert
        users.Should().HaveCount(1);
        var userAdded = users.First();
        userAdded.FirstName.Should().Be(user1.FirstName);
        userAdded.LastName.Should().Be(user1.LastName);
        userAdded.Email.Should().Be(user1.Email);
        userAdded.Password.Should().Be(user1.Password);
        userAdded.Role.Id.Should().Be(user1.Role.Id);
    }

    [TestMethod]
    public void GetFilteredUsersCount_WhenUsersExist_ShouldReturnFilteredUsersCount()
    {
        // Arrange
        var role1 = new Role("HomeOwner") { Id = Role.HomeOwner };
        var user1 = new User("Dummy", "Dummy",
            "dummy@email.com", "password",
            role1);

        var role2 = new Role("CompanyOwner") { Id = Role.CompanyOwner };
        var user2 = new User("Dummy2", "Dummy2",
            "dummy2@email.com", "password2",
            role2);

        var user3 = new User("Dummy3", "Dummy3",
            "dummy3@email.com", "password3",
            role1);

        using var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.Roles.Add(role1);
        otherContext.Roles.Add(role2);
        otherContext.Users.Add(user1);
        otherContext.Users.Add(user2);
        otherContext.Users.Add(user3);
        otherContext.SaveChanges();

        // Act
        var count = _userRepository.GetFilteredUsersCount(u => u.Role.Id == Role.HomeOwner);

        // Assert
        count.Should().Be(2);
    }
}
