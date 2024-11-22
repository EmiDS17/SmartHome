using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using SmartHome.BusinessLogic.Sessions.Entities;
using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.Persistence.Repositories;
using SmartHome.Persistence.Test.Utility;

namespace SmartHome.Persistence.Test;

[TestClass]
public class SessionRepositoryTest
{
    private readonly DbContext _context = DbContextBuilder.BuildTestDbContext();
    private SessionRepository _sessionRepository = null!;

    [TestInitialize]
    public void Initialize()
    {
        _sessionRepository = new SessionRepository(_context);
        _context.Database.EnsureCreated();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
    }

    [TestMethod]
    public void AddSession_WhenInfoIsProvided_ShouldAddSessionToDatabase()
    {
        // Arrange
        var token = Guid.NewGuid().ToString();
        var user = new User("Dummy", "Dummy",
            "email@dummy.com", "password",
            new Role("HomeOwner") { Id = Role.HomeOwner });

        var session = new Session(token, user);

        // Act
        _sessionRepository.AddSession(session);

        // Assert
        using var otherContext = DbContextBuilder.BuildTestDbContext();
        var dbSession = otherContext.Sessions
            .Include(s => s.User)
            .ToList().Find(s => s.Token == token);

        dbSession.Should().NotBeNull();
        dbSession.Token.Should().Be(token);
        dbSession.User.FullName.Should().Be(user.FullName);
        dbSession.User.Email.Should().Be(user.Email);
        dbSession.User.Password.Should().Be(user.Password);
        dbSession.User.Id.Should().Be(user.Id);
    }

    [TestMethod]
    public void GetSessionByToken_WhenSessionExists_ShouldReturnSession()
    {
        // Arrange
        var token = Guid.NewGuid().ToString();
        var user = new User("Dummy", "Dummy",
            "email@dummy.com", "password",
            new Role("HomeOwner") { Id = Role.HomeOwner });

        var session = new Session(token, user);

        using var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.Sessions.Add(session);
        otherContext.SaveChanges();

        // Act
        var dbSession = _sessionRepository.GetSessionByToken(token);

        // Assert
        dbSession.Should().NotBeNull();
        dbSession.Token.Should().Be(token);
        dbSession.User.FullName.Should().Be(user.FullName);
        dbSession.User.Email.Should().Be(user.Email);
        dbSession.User.Password.Should().Be(user.Password);
        dbSession.User.Id.Should().Be(user.Id);
        dbSession.User.Role.Id.Should().Be(user.Role.Id);
    }
}
