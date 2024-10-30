using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.BusinessLogic.Users.Repositories;
using SmartHome.Persistence.Repositories;
using SmartHome.Persistence.Test.Utility;

namespace SmartHome.Persistence.Test;

[TestClass]
public class RoleRepositoryTest
{
    private readonly DbContext _context = DbContextBuilder.BuildTestDbContext();
    private RoleRepository _roleRepository = null!;

    [TestInitialize]
    public void Initialize()
    {
        _roleRepository = new RoleRepository(_context);
        _context.Database.EnsureCreated();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
    }

    [TestMethod]
    public void GetRoleById_WhenRoleExists_ShouldReturnRole()
    {
        // Arrange
        var role = new Role("HomeOwner") { Id = Role.HomeOwner };

        using var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.Roles.Add(role);
        otherContext.SaveChanges();

        // Act
        var result = _roleRepository.GetRoleById(role.Id);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(role.Id);
        result.Name.Should().Be(role.Name);
    }
}
