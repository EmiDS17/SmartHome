using FluentAssertions;
using Moq;
using SmartHome.BusinessLogic.Homes;
using SmartHome.BusinessLogic.Homes.Entities;
using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Test.HomeTests;

[TestClass]
public class HomeServiceTest
{
    private HomeService _homeService = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _homeService = new HomeService();
    }

    #region Error

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Create_WhenAdressIsNull_ShouldThrowException()
    {
        var args = new CreateHomeArgs(
            addressStreet: null!,
            addressNumber: 1,
            latitude: "17.566",
            longitude: "14.675",
            numberOfResidents: 1,
            members: new List<User>());

        _homeService.Create(args);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Create_WhenAdressNumberIsLowerThan0_ShouldThrowException()
    {
        var args = new CreateHomeArgs(
            addressStreet: "street",
            addressNumber: -1,
            latitude: null!,
            longitude: "14.675",
            numberOfResidents: 1,
            members: new List<User>());

        _homeService.Create(args);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Create_WhenLatitudeIsNull_ShouldThrowException()
    {
        var args = new CreateHomeArgs(
            addressStreet: "street",
            addressNumber: 1,
            latitude: null!,
            longitude: "14.675",
            numberOfResidents: 1,
            members: new List<User>());

        _homeService.Create(args);
    }

    #endregion
}
