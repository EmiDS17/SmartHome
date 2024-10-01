using FluentAssertions;
using Moq;
using SmartHome.BusinessLogic.Companies;
using SmartHome.BusinessLogic.Sessions;
using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Test.CompanyTests;

[TestClass]
public class CompanyServiceTest
{
    private Mock<ICompanyRepository> _companyRepositoryMock = null!;
    private Mock<ISessionRepository> _sessionRepositoryMock = null!;
    private CompanyService _companyService = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _companyRepositoryMock = new Mock<ICompanyRepository>(MockBehavior.Strict);
        _sessionRepositoryMock = new Mock<ISessionRepository>(MockBehavior.Strict);
        _companyService = new CompanyService(_companyRepositoryMock.Object, _sessionRepositoryMock.Object);
    }

    #region error cases

    [TestMethod]
    public void GetPaginatedCompanies_WithoutPermission_ShouldThrowException()
    {
        // Arrange
        var token = "token";
        var pageNumber = 1;
        var pageSize = 10;
        var loggedUser = new User("John", "Doe",
            "email@email.com",
            "password",
            new Role("NonAdmin"));

        _sessionRepositoryMock
            .Setup(i => i.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        _companyRepositoryMock
            .Setup(i => i.GetAllCompanies())
            .Returns([]);

        // Act
        var act = () => _companyService.GetPaginatedCompanies(token, pageNumber, pageSize);

        // Assert
        act.Should().Throw<UnauthorizedAccessException>().WithMessage("You do not have permission to view companies");
    }

    #endregion
}
