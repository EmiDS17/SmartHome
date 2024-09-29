using FluentAssertions;
using Moq;
using SmartHome.BusinessLogic.Homes;
using SmartHome.BusinessLogic.Homes.Entities;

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
    [DataRow(null)]
    [DataRow("")]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Create_WhenAdressIsNullOrEmpty_ShouldThrowException(string street)
    {
        var args = new CreateHomeArgs(
            addressStreet: street,
            addressNumber: 1,
            latitude: "17.566",
            longitude: "14.675",
            numberOfResidents: 1,
            members: new List<AssociatedHome>());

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
            members: new List<AssociatedHome>());

        _homeService.Create(args);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Create_WhenLatitudeIsNullOrEmpty_ShouldThrowException(string latitude)
    {
        var args = new CreateHomeArgs(
            addressStreet: "street",
            addressNumber: 1,
            latitude: latitude,
            longitude: "14.675",
            numberOfResidents: 1,
            members: new List<AssociatedHome>());

        _homeService.Create(args);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Create_WhenLongitudeIsNullOrEmpty_ShouldThrowException(string longitude)
    {
        var args = new CreateHomeArgs(
            addressStreet: "street",
            addressNumber: 1,
            latitude: "17.566",
            longitude: longitude,
            numberOfResidents: 1,
            members: new List<AssociatedHome>());

        _homeService.Create(args);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Create_WhenNumberOfResidentsIsEqualOrLowerThan0_ShouldThrowException()
    {
        var args = new CreateHomeArgs(
            addressStreet: "street",
            addressNumber: 1,
            latitude: "17.566",
            longitude: "16.245",
            numberOfResidents: 0,
            members: new List<AssociatedHome>());

        _homeService.Create(args);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Create_WhenMembersIsNull_ShouldThrowException()
    {
        var args = new CreateHomeArgs(
            addressStreet: "street",
            addressNumber: 1,
            latitude: "17.566",
            longitude: "16.245",
            numberOfResidents: 1,
            members: null!);

        _homeService.Create(args);
    }

    [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Create_WhenMembersIsEmpty_ShouldThrowException()
        {
            var args = new CreateHomeArgs(
                addressStreet: "street",
                addressNumber: 1,
                latitude: "17.566",
                longitude: "16.245",
                numberOfResidents: 1,
                members: new List<AssociatedHome>());

            _homeService.Create(args);
        }

        #endregion
    }
