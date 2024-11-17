using System.Security.Authentication;
using FluentAssertions;
using ModeloValidador.Abstracciones;
using Moq;
using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Devices;
using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.BusinessLogic.Homes;
using SmartHome.BusinessLogic.Homes.Entities;
using SmartHome.BusinessLogic.Sessions;
using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.BusinessLogic.Users.Repositories;
using SmartHome.BusinessLogic.Utility.Exceptions;

namespace SmartHome.BusinessLogic.Test.HomeTests;

[TestClass]
public class HomeServiceTest
{
    private Mock<IUserRepository> _userRepository = null!;
    private Mock<IHomeRepository> _homeRepository = null!;
    private Mock<IDeviceRepository> _deviceRepository = null!;
    private Mock<ISessionRepository> _sessionRepository = null!;
    private HomeService _homeService = null!;

    private Mock<IModeloValidador> _modelValidator = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _homeRepository = new Mock<IHomeRepository>(MockBehavior.Strict);
        _userRepository = new Mock<IUserRepository>(MockBehavior.Strict);
        _deviceRepository = new Mock<IDeviceRepository>(MockBehavior.Strict);
        _sessionRepository = new Mock<ISessionRepository>(MockBehavior.Strict);
        _homeService = new HomeService(_homeRepository.Object, _userRepository.Object,
            _deviceRepository.Object, _sessionRepository.Object);

        _modelValidator = new Mock<IModeloValidador>(MockBehavior.Strict);
    }

    #region Error

    #region Create

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Create_WhenAddressIsNullOrEmpty_ShouldThrowException(string street)
    {
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        var token = Guid.NewGuid().ToString();
        var args = new CreateHomeArgs(
            name: "Name",
            addressStreet: street,
            addressNumber: 1,
            latitude: "17.566",
            longitude: "14.675",
            numberOfResidents: 1);

        _sessionRepository.Setup(x => x.GetSessionByToken(token))
            .Returns(new Session(token, user));

        _homeService.Create(args, token);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Create_WhenAdressNumberIsLowerThan0_ShouldThrowException()
    {
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        var token = Guid.NewGuid().ToString();
        var args = new CreateHomeArgs(
            name: "Name",
            addressStreet: "street",
            addressNumber: -1,
            latitude: null!,
            longitude: "14.675",
            numberOfResidents: 1);
        _sessionRepository.Setup(x => x.GetSessionByToken(token))
            .Returns(new Session(token, user));
        _homeService.Create(args, token);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Create_WhenLatitudeIsNullOrEmpty_ShouldThrowException(string latitude)
    {
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        var token = Guid.NewGuid().ToString();
        var args = new CreateHomeArgs(
            name: "Name",
            addressStreet: "street",
            addressNumber: 1,
            latitude: latitude,
            longitude: "14.675",
            numberOfResidents: 1);
        _sessionRepository.Setup(x => x.GetSessionByToken(token))
            .Returns(new Session(token, user));
        _homeService.Create(args, token);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Create_WhenLongitudeIsNullOrEmpty_ShouldThrowException(string longitude)
    {
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        var token = Guid.NewGuid().ToString();
        var args = new CreateHomeArgs(
            name: "Name",
            addressStreet: "street",
            addressNumber: 1,
            latitude: "17.566",
            longitude: longitude,
            numberOfResidents: 1);
        _sessionRepository.Setup(x => x.GetSessionByToken(token))
            .Returns(new Session(token, user));
        _homeService.Create(args, token);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Create_WhenNumberOfResidentsIsEqualOrLowerThan0_ShouldThrowException()
    {
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        var token = Guid.NewGuid().ToString();
        var args = new CreateHomeArgs(
            name: "Name",
            addressStreet: "street",
            addressNumber: 1,
            latitude: "17.566",
            longitude: "16.245",
            numberOfResidents: 0);
        _sessionRepository.Setup(x => x.GetSessionByToken(token))
            .Returns(new Session(token, user));
        _homeService.Create(args, token);
    }

    [TestMethod]
    [ExpectedException(typeof(AuthenticationException))]
    public void Create_WhenUserGuidIsNullOrEmpty_ShouldThrowException()
    {
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        user.Role.AddPermission(new Permit("CreateHome") { Id = Permit.CreateHome });
        var token = Guid.NewGuid().ToString();
        var args = new CreateHomeArgs(
            name: "Name",
            addressStreet: "street",
            addressNumber: 1,
            latitude: "17.566",
            longitude: "16.245",
            numberOfResidents: 1);
        _sessionRepository.Setup(x => x.GetSessionByToken(token))
            .Returns(() => null);
        _homeService.Create(args, token);
    }

    [TestMethod]
    public void Create_WhenUserIsNotLogged_ShouldThrowException()
    {
        var token = Guid.NewGuid().ToString();
        var args = new CreateHomeArgs(
            name: "Name",
            addressStreet: "street",
            addressNumber: 1,
            latitude: "17.566",
            longitude: "16.245",
            numberOfResidents: 1);
        _sessionRepository.Setup(x => x.GetSessionByToken(token))
            .Returns(() => null!);
        var act = () => _homeService.Create(args, token);
        act.Should().Throw<AuthenticationException>("You are not logged in or your token have expired");
    }

    [TestMethod]
    public void CreateHome_WithInsufficientPermissions_ShouldThrowException()
    {
        // Arrange
        var loggedUser = new User("Carlos", "Silva", "email@email.com",
            "password", new Role("NotHomeOwner"));

        var token = Guid.NewGuid().ToString();
        var args = new CreateHomeArgs(
            name: "Name",
            addressStreet: "street",
            addressNumber: 1,
            latitude: "17.566",
            longitude: "16.245",
            numberOfResidents: 1);

        _sessionRepository.Setup(x => x.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        // Act
        var act = () => _homeService.Create(args, token);

        // Assert
        act.Should().Throw<PermissionDeniedException>("You do not have permission to create a home");
        _sessionRepository.VerifyAll();
    }

    [TestMethod]
    public void CreateHome_WhenNameIsNull_ShouldThrowException()
    {
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        user.Role.AddPermission(new Permit("CreateHome") { Id = Permit.CreateHome });

        var token = Guid.NewGuid().ToString();
        var args = new CreateHomeArgs(
            name: null!,
            addressStreet: "street",
            addressNumber: 1,
            latitude: "17.566",
            longitude: "14.675",
            numberOfResidents: 1);

        _sessionRepository.Setup(x => x.GetSessionByToken(token))
            .Returns(new Session(token, user));

        _homeRepository.Setup(x => x.Add(It.IsAny<Home>()));

        var act = () => _homeService.Create(args, token);

        act.Should().Throw<ArgumentNullException>();
    }

    [TestMethod]
    public void CreateHome_WhenNameIsEmpty_ShouldThrowException()
    {
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        user.Role.AddPermission(new Permit("CreateHome") { Id = Permit.CreateHome });

        var token = Guid.NewGuid().ToString();
        var args = new CreateHomeArgs(
            name: " ",
            addressStreet: "street",
            addressNumber: 1,
            latitude: "17.566",
            longitude: "14.675",
            numberOfResidents: 1);

        _sessionRepository.Setup(x => x.GetSessionByToken(token))
            .Returns(new Session(token, user));

        _homeRepository.Setup(x => x.Add(It.IsAny<Home>()));

        var act = () => _homeService.Create(args, token);

        act.Should().Throw<ArgumentException>();
    }

    #endregion

    #region Get

    [TestMethod]
    [DataRow(null)]
    [ExpectedException(typeof(ArgumentNullException))]
    public void GetById_WhenHomeGuidIsNull_ShouldThrowException(string homeGuid)
    {
        _homeService.GetById(homeGuid);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void GetById_WhenHomeGuidDoesentExist_ShouldThrowException()
    {
        _homeRepository.Setup(x => x.Exists(It.IsAny<Guid>()))
            .Returns(false);

        _homeService.GetById(Guid.NewGuid().ToString());
    }

    #endregion

    #region Delete

    [TestMethod]
    [DataRow(null)]
    [ExpectedException(typeof(ArgumentNullException))]
    public void DeleteById_WhenHomeGuidIsNull_ShouldThrowException(string homeGuid)
    {
        _homeRepository.Setup(x => x.Exists(It.IsAny<Guid>()))
            .Returns(false);

        _homeService.DeleteById(homeGuid);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void DeleteById_WhenHomeGuidDoesentExist_ShouldThrowException()
    {
        _homeRepository.Setup(x => x.Exists(It.IsAny<Guid>()))
            .Returns(false);

        _homeService.DeleteById(Guid.NewGuid().ToString());
    }

    #endregion

    #region AddMember

    [TestMethod]
    [DataRow(null)]
    [ExpectedException(typeof(ArgumentNullException))]
    public void AddMember_WhenHomeGuidIsNull_ShouldThrowException(string homeGuid)
    {
        var owner = new User("Carlos", "Silva", "email@a", "password", new Role("Home Owner"));
        owner.Role.AddPermission(new Permit("ManageMembers") { Id = Permit.ManageMembers });

        var token = Guid.NewGuid().ToString();

        _sessionRepository.Setup(x => x.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session(token, owner));

        _homeService.AddMember(homeGuid, token, Guid.NewGuid().ToString());
    }

    [TestMethod]
    [DataRow(null)]
    [ExpectedException(typeof(ArgumentNullException))]
    public void AddMember_WhenUserGuidIsNull_ShouldThrowException(string userGuid)
    {
        var owner = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        owner.Role.AddPermission(new Permit("ManageMembers") { Id = Permit.ManageMembers });

        var ownerGuid = owner.Id.ToString();
        var token = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.NewGuid(),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            1,
            [
                new(
                    Guid.Parse(ownerGuid),
                    Guid.NewGuid(),
                    [],
                    true)
            ]);

        _sessionRepository.Setup(x => x.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session(token, owner));
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(home);

        _homeRepository.Setup(x => x.Exists(It.IsAny<Guid>()))
            .Returns(true);

        _homeService.AddMember(home.Id.ToString(), token, userGuid);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void AddMember_WhenHomeGuidDoesntExist_ShouldThrowException()
    {
        var owner = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        owner.Role.AddPermission(new Permit("ManageMembers") { Id = Permit.ManageMembers });
        var token = Guid.NewGuid().ToString();

        _sessionRepository.Setup(x => x.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session(token, owner));
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(() => null!);

        _homeService.AddMember(Guid.NewGuid().ToString(), token, Guid.NewGuid().ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void AddMember_WhenUserGuidDoesntExist_ShouldThrowException()
    {
        var owner = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        owner.Role.AddPermission(new Permit("ManageMembers") { Id = Permit.ManageMembers });
        var ownerGuid = owner.Id.ToString();
        var token = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.NewGuid(),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            1,
            [
                new(
                    Guid.Parse(ownerGuid),
                    Guid.NewGuid(),
                    [],
                    true)
            ]);

        _sessionRepository.Setup(x => x.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session(token, owner));
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(home);
        _userRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(() => null!);

        _homeService.AddMember(home.Id.ToString(), token, Guid.NewGuid().ToString());
    }

    [TestMethod]
    public void AddMember_ThatIsAlreadyMember_ShouldThrowException()
    {
        var owner = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        owner.Role.AddPermission(new Permit("ManageMembers") { Id = Permit.ManageMembers });
        var ownerGuid = owner.Id.ToString();
        var token = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.NewGuid(),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            2,
            [
                new(
                    Guid.Parse(ownerGuid),
                    Guid.NewGuid(),
                    [],
                    true)
            ]);

        _sessionRepository.Setup(x => x.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session(token, owner));
        _homeRepository.Setup(x => x.Exists(It.IsAny<Guid>()))
            .Returns(true);
        _userRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(owner);
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>()))
            .Returns(home);
        _homeRepository.Setup(x => x.Update(It.IsAny<Home>()));

        var act = () => _homeService.AddMember(home.Id.ToString(), token, ownerGuid);

        act.Should().Throw<Exception>().WithMessage("User its already a member of this home");
    }

    [TestMethod]
    public void AddMember_WhenHouseIsFull_ShouldThrowException()
    {
        var owner = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        owner.Role.AddPermission(new Permit("ManageMembers") { Id = Permit.ManageMembers });
        var ownerGuid = owner.Id.ToString();
        var token = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.NewGuid(),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            1,
            [
                new(
                    Guid.Parse(ownerGuid),
                    Guid.NewGuid(),
                    [],
                    true)
            ]);

        _sessionRepository.Setup(x => x.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session(token, owner));
        _homeRepository.Setup(x => x.Exists(It.IsAny<Guid>()))
            .Returns(true);
        _userRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(owner);
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>()))
            .Returns(home);

        var act = () => _homeService.AddMember(home.Id.ToString(), token, Guid.NewGuid().ToString());

        act.Should().Throw<InvalidOperationException>().WithMessage("Home is full");
    }

    [TestMethod]
    public void AddMember_WhenUserIsNotLogged_ShouldThrowException()
    {
        var owner = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        var ownerGuid = owner.Id.ToString();
        var token = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.NewGuid(),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            1,
            [
                new(
                    Guid.Parse(ownerGuid),
                    Guid.NewGuid(),
                    [],
                    true)
            ]);

        _sessionRepository.Setup(x => x.GetSessionByToken(It.IsAny<string>()))
            .Returns(() => null!);
        _userRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(() => null!);
        _homeRepository.Setup(x => x.Exists(It.IsAny<Guid>()))
            .Returns(true);
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>()))
            .Returns(home);

        var act = () => _homeService.AddMember(home.Id.ToString(), token, Guid.NewGuid().ToString());

        act.Should().Throw<AuthenticationException>().WithMessage("You are not logged in or your token have expired");
    }

    [TestMethod]
    public void AddMember_WhenUserIsNotTheOwner_ShouldThrowException()
    {
        var owner = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        owner.Role.AddPermission(new Permit("ManageMembers") { Id = Permit.ManageMembers });
        var ownerGuid = owner.Id.ToString();
        var token = Guid.NewGuid().ToString();
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        var home = new Home(
            Guid.NewGuid(),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            2,
            [
                new(
                    Guid.Parse(ownerGuid),
                    Guid.NewGuid(),
                    [],
                    false)
            ]);

        _sessionRepository.Setup(x => x.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session(token, owner));
        _homeRepository.Setup(x => x.Exists(It.IsAny<Guid>()))
            .Returns(true);
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>()))
            .Returns(home);
        _userRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(user);
        var act = () => _homeService.AddMember(home.Id.ToString(), token, Guid.NewGuid().ToString());

        act.Should().Throw<PermissionDeniedException>().WithMessage("You must be the owner to do this");
    }

    [TestMethod]
    public void AddMember_WithInsufficientPermissions_ShouldThrowException()
    {
        // Arrange
        var loggedUser = new User("Carlos", "Silva", "email@a", "password", new Role("NotHomeOwner"));

        var token = Guid.NewGuid().ToString();
        var homeGuid = Guid.NewGuid().ToString();
        var userGuid = Guid.NewGuid().ToString();

        var home = new Home(
            Guid.NewGuid(),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            2,
            [
                new(
                    Guid.NewGuid(),
                    Guid.NewGuid(),
                    [],
                    true)
            ]);

        _sessionRepository.Setup(x => x.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        // Act
        var act = () => _homeService.AddMember(homeGuid, token, userGuid);

        // Assert
        act.Should().Throw<PermissionDeniedException>("You do not have permission to add members to homes");
        _sessionRepository.VerifyAll();
    }

    #endregion

    #region AddDevice

    [TestMethod]
    public void AddDevice_WhenUserIsNotAMember_ShouldThrowException()
    {
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        var notMember = new User("Manuel", "Silva", "email@b", "password", new Role("HomeOwner"));
        notMember.Role.AddPermission(new Permit("ManageDevices") { Id = Permit.ManageDevices });
        var userGuid = user.Id;
        var homeGuid = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.Parse(homeGuid),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            1,
            [
                new AssociatedHome(
                    userGuid,
                    Guid.Parse(homeGuid),
                    [
                        new HomePermit(Guid.Parse("3410b141-f8f2-494f-b596-ba4dc8e3de10"), "AddDevice")
                    ],
                    true)
            ]);

        var notMemberToken = Guid.NewGuid().ToString();

        var company = new Company("Company", new User("John", "Doe", "email@a", "password", new Role("CompanyOwner")),
            "path", 1000, _modelValidator.Object);

        var deviceType = new DeviceType("Camera") { Id = DeviceType.Camera };
        var model = new Modelo("C320");
        var device = new Camera("Camera", model, "Camera360", deviceType, [], company, true, true);

        var deviceGuid = Guid.NewGuid().ToString();

        _sessionRepository.Setup(x => x.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session(notMemberToken, notMember));
        _deviceRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(device);
        _homeRepository.Setup(x => x.Update(It.IsAny<Home>()));
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>()))
            .Returns(home);
        var act = () => _homeService.AddDevice(homeGuid, deviceGuid, notMemberToken);

        act.Should().Throw<PermissionDeniedException>().WithMessage("You are not a member of this home");
    }

    [TestMethod]
    public void AddDevice_WhenUserDoesNotHavePermission_ShouldThrowException()
    {
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        user.Role.AddPermission(new Permit("ManageDevices") { Id = Permit.ManageDevices });
        var userGuid = user.Id;
        var homeGuid = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.Parse(homeGuid),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            1,
            [
                new AssociatedHome(
                    userGuid,
                    Guid.Parse(homeGuid),
                    [
                    ],
                    true)
            ]);
        var userToken = Guid.NewGuid().ToString();

        var company = new Company("Company", new User("John", "Doe", "email@a", "password", new Role("CompanyOwner")),
            "path", 1000, _modelValidator.Object);

        var deviceType = new DeviceType("Camera") { Id = DeviceType.Camera };
        var model = new Modelo("C320");
        var device = new Camera("Camera", model, "Camera360", deviceType, [], company, true, true);

        var deviceGuid = Guid.NewGuid().ToString();

        _sessionRepository.Setup(x => x.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session(userToken, user));
        _deviceRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(device);
        _homeRepository.Setup(x => x.Update(It.IsAny<Home>()));
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>()))
            .Returns(home);
        var act = () => _homeService.AddDevice(homeGuid, deviceGuid, userToken);

        act.Should().Throw<PermissionDeniedException>().WithMessage("You Does Not Have Permission To Add Devices");
    }

    [TestMethod]
    public void AddDevice_WhenDeviceDoesNotExist_ShouldThrowException()
    {
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        user.Role.AddPermission(new Permit("ManageDevices") { Id = Permit.ManageDevices });
        var userGuid = user.Id;
        var homeGuid = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.Parse(homeGuid),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            1,
            [
                new AssociatedHome(
                    userGuid,
                    Guid.Parse(homeGuid),
                    [
                        new HomePermit(Guid.Parse("3410b141-f8f2-494f-b596-ba4dc8e3de10"), "AddDevices")
                    ],
                    true)
            ]);
        var userToken = Guid.NewGuid().ToString();

        var deviceGuid = Guid.NewGuid().ToString();

        _sessionRepository.Setup(x => x.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session(userToken, user));
        _deviceRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(() => null!);
        _homeRepository.Setup(x => x.Update(It.IsAny<Home>()));
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>()))
            .Returns(home);
        var act = () => _homeService.AddDevice(homeGuid, deviceGuid, userToken);

        act.Should().Throw<ArgumentException>().WithMessage("Device does not exist");
    }

    [TestMethod]
    public void AddDevice_WhenHomeDoesNotExist_ShouldThrowException()
    {
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        user.Role.AddPermission(new Permit("ManageDevices") { Id = Permit.ManageDevices });
        var homeGuid = Guid.NewGuid().ToString();
        var userToken = Guid.NewGuid().ToString();

        var company = new Company("Company", new User("John", "Doe", "email@a", "password", new Role("CompanyOwner")),
            "path", 1000, _modelValidator.Object);

        var deviceType = new DeviceType("Camera") { Id = DeviceType.Camera };
        var model = new Modelo("C320");
        var device = new Camera("Camera", model, "Camera360", deviceType, [], company, true, true);

        var deviceGuid = Guid.NewGuid().ToString();

        _sessionRepository.Setup(x => x.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session(userToken, user));
        _deviceRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(device);
        _homeRepository.Setup(x => x.Update(It.IsAny<Home>()));
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>()))
            .Returns(() => null!);
        var act = () => _homeService.AddDevice(homeGuid, deviceGuid, userToken);

        act.Should().Throw<ArgumentException>().WithMessage("The home does not exist");
    }

    [TestMethod]
    public void AddDevice_WhenUserIsNotLogged_ShouldThrowException()
    {
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        var userGuid = user.Id;
        var homeGuid = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.Parse(homeGuid),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            1,
            [
                new AssociatedHome(
                    userGuid,
                    Guid.Parse(homeGuid),
                    [
                        new HomePermit(Guid.Parse("3410b141-f8f2-494f-b596-ba4dc8e3de10"), "AddDevice")
                    ],
                    true)
            ]);
        var userToken = Guid.NewGuid().ToString();

        var company = new Company("Company", new User("John", "Doe", "email@a", "password", new Role("CompanyOwner")),
            "path", 1000, _modelValidator.Object);

        var deviceType = new DeviceType("Camera") { Id = DeviceType.Camera };
        var model = new Modelo("C320");
        var device = new Camera("Camera", model, "Camera360", deviceType, [], company, true, true);

        var deviceGuid = Guid.NewGuid().ToString();

        _sessionRepository.Setup(x => x.GetSessionByToken(It.IsAny<string>()))
            .Returns(() => null!);
        _deviceRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(device);
        _homeRepository.Setup(x => x.Update(It.IsAny<Home>()));
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>()))
            .Returns(home);
        var act = () => _homeService.AddDevice(homeGuid, deviceGuid, userToken);

        act.Should().Throw<AuthenticationException>()
            .WithMessage("You are not logged in or your token have expired");
    }

    [TestMethod]
    public void AddDevice_WithInsufficientPermissions_ShouldThrowException()
    {
        // Arrange
        var loggedUser = new User("Carlos", "Silva", "email@a", "password", new Role("NotHomeOwner"));

        var token = Guid.NewGuid().ToString();
        var homeGuid = Guid.NewGuid().ToString();
        var deviceGuid = Guid.NewGuid().ToString();

        var home = new Home(
            Guid.NewGuid(),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            1,
            [
                new AssociatedHome(
                    Guid.NewGuid(),
                    Guid.NewGuid(),
                    [],
                    true)
            ]);

        _sessionRepository.Setup(x => x.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        // Act
        var act = () => _homeService.AddDevice(homeGuid, deviceGuid, token);

        // Assert
        act.Should().Throw<PermissionDeniedException>("You do not have permission to add devices to homes");
        _sessionRepository.VerifyAll();
    }

    #endregion

    #region GetMembers

    [TestMethod]
    public void GetMembers_WhenHomeGuidIsInvalid_ShouldThrowException()
    {
        var token = Guid.NewGuid().ToString();
        var user1 = new User("name", "surname", "email@a", "password", new Role("HomeOwner"));
        user1.Role.AddPermission(new Permit("ManageMembers") { Id = Permit.ManageMembers });

        var homeGuid = Guid.NewGuid().ToString();

        _sessionRepository.Setup(x => x.GetSessionByToken(token))
            .Returns(new Session(token, user1));
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(() => null!);

        var act = () => _homeService.GetMembers(homeGuid, token);

        act.Should().Throw<ArgumentException>().WithMessage("The home does not exist");
    }

    [TestMethod]
    public void GetMembers_WhenUserIsNotLogged_ShouldThrowException()
    {
        var token = Guid.NewGuid().ToString();
        var homeGuid = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.Parse(homeGuid),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            1,
            [
                new(
                    Guid.NewGuid(),
                    Guid.Parse(homeGuid),
                    [],
                    true)
            ]);

        _homeRepository.Setup(x => x.Exists(It.IsAny<Guid>())).Returns(true);
        _sessionRepository.Setup(x => x.GetSessionByToken(token))
            .Returns(() => null!);
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(home);
        var act = () => _homeService.GetMembers(homeGuid, token);

        act.Should().Throw<AuthenticationException>()
            .WithMessage("You are not logged in or your token have expired");
    }

    [TestMethod]
    public void GetMembers_WhenUserIsNotAMember_ShouldThrowException()
    {
        var token = Guid.NewGuid().ToString();
        var user1 = new User("name", "surname", "email@a", "password", new Role("HomeOwner"));
        var user2 = new User("name2", "surname2", "email2@a", "password2", new Role("HomeOwner"));
        user2.Role.AddPermission(new Permit("ManageMembers") { Id = Permit.ManageMembers });

        var user1Guid = user1.Id;
        var homeGuid = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.Parse(homeGuid),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            3,
            [
                new(
                    user1Guid,
                    Guid.Parse(homeGuid),
                    [],
                    true)
            ]);

        _sessionRepository.Setup(x => x.GetSessionByToken(token))
            .Returns(new Session(token, user2));
        _homeRepository.Setup(x => x.Exists(It.IsAny<Guid>()))
            .Returns(true);
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>()))
            .Returns(home);
        _userRepository.Setup(x => x.GetById(user1Guid)).Returns(user1);

        var act = () => _homeService.GetMembers(homeGuid, token);

        act.Should().Throw<PermissionDeniedException>().WithMessage("You must be the owner to do this");
    }

    [TestMethod]
    public void GetMembers_WhenUserIsNotTheOwner_ShouldThrowException()
    {
        var token = Guid.NewGuid().ToString();
        var user1 = new User("name", "surname", "email@a", "password", new Role("HomeOwner"));
        var user2 = new User("name2", "surname2", "email2@a", "password2", new Role("HomeOwner"));
        user2.Role.AddPermission(new Permit("ManageMembers") { Id = Permit.ManageMembers });

        var user1Guid = user1.Id;
        var user2Guid = user2.Id;
        var homeGuid = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.Parse(homeGuid),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            3,
            [
                new(
                    user1Guid,
                    Guid.Parse(homeGuid),
                    [],
                    true),
                new(
                    user2Guid,
                    Guid.Parse(homeGuid),
                    [],
                    false)
            ]);

        _sessionRepository.Setup(x => x.GetSessionByToken(token))
            .Returns(new Session(token, user2));
        _homeRepository.Setup(x => x.Exists(It.IsAny<Guid>()))
            .Returns(true);
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>()))
            .Returns(home);
        _userRepository.Setup(x => x.GetById(user1Guid)).Returns(user1);
        _userRepository.Setup(x => x.GetById(user2Guid)).Returns(user2);

        var act = () => _homeService.GetMembers(homeGuid, token);

        act.Should().Throw<PermissionDeniedException>().WithMessage("You must be the owner to do this");
    }

    [TestMethod]
    public void GetMembers_WithInsufficientPermissions_ShouldThrowException()
    {
        // Arrange
        var loggedUser = new User("Carlos", "Silva", "email@a", "password", new Role("NotHomeOwner"));

        var token = Guid.NewGuid().ToString();
        var homeGuid = Guid.NewGuid().ToString();

        var home = new Home(
            Guid.NewGuid(),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            2,
            [
                new AssociatedHome(
                    Guid.NewGuid(),
                    Guid.NewGuid(),
                    [],
                    true)
            ]);

        _sessionRepository.Setup(x => x.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        // Act
        var act = () => _homeService.GetMembers(homeGuid, token);

        // Assert
        act.Should().Throw<PermissionDeniedException>("You do not have permission to view members of homes");
        _sessionRepository.VerifyAll();
    }

    #endregion

    #region GetDevices

    [TestMethod]
    public void GetDevices_WhenUserIsNotLogged_ShouldThrowException()
    {
        var token = Guid.NewGuid().ToString();
        var user1 = new User("name", "surname", "email@a", "password", new Role("HomeOwner"));
        var user1Guid = user1.Id;
        var homeGuid = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.Parse(homeGuid),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            1,
            [
                new(
                    user1Guid,
                    Guid.Parse(homeGuid),
                    [],
                    true),
            ]);

        _sessionRepository.Setup(x => x.GetSessionByToken(token))
            .Returns(() => null!);
        _homeRepository.Setup(x => x.Exists(It.IsAny<Guid>()))
            .Returns(true);
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>()))
            .Returns(home);

        var act = () => _homeService.GetDevices(homeGuid, token);

        act.Should().Throw<AuthenticationException>()
            .WithMessage("You are not logged in or your token have expired");
    }

    [TestMethod]
    public void GetDevices_WhenHomeGuidIsInvalid_ShouldThrowException()
    {
        var token = Guid.NewGuid().ToString();
        var user1 = new User("name", "surname", "email@a", "password", new Role("HomeOwner"));
        user1.Role.AddPermission(new Permit("ManageDevices") { Id = Permit.ManageDevices });

        var homeGuid = Guid.NewGuid().ToString();

        _sessionRepository.Setup(x => x.GetSessionByToken(token))
            .Returns(new Session(token, user1));
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(() => null!);

        var act = () => _homeService.GetDevices(homeGuid, token);

        act.Should().Throw<ArgumentException>().WithMessage("The home does not exist");
    }

    [TestMethod]
    public void GetDevices_WhenUserIsNotAMember_ShouldThrowException()
    {
        var token = Guid.NewGuid().ToString();
        var user1 = new User("name", "surname", "email@a", "password", new Role("HomeOwner"));
        var user2 = new User("name2", "surname2", "email2@a", "password2", new Role("HomeOwner"));
        user2.Role.AddPermission(new Permit("ManageDevices") { Id = Permit.ManageDevices });
        var user1Guid = user1.Id;
        var homeGuid = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.Parse(homeGuid),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            3,
            [
                new(
                    user1Guid,
                    Guid.Parse(homeGuid),
                    [],
                    true)
            ]);

        _sessionRepository.Setup(x => x.GetSessionByToken(token))
            .Returns(new Session(token, user2));
        _homeRepository.Setup(x => x.Exists(It.IsAny<Guid>()))
            .Returns(true);
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>()))
            .Returns(home);
        _userRepository.Setup(x => x.GetById(user1Guid)).Returns(user1);

        var act = () => _homeService.GetDevices(homeGuid, token);

        act.Should().Throw<PermissionDeniedException>().WithMessage("You are not a member of this home");
    }

    [TestMethod]
    public void GetDevices_WhenUserIsNotTheOwnerAndDontHavePermission_ShouldThrowException()
    {
        var token = Guid.NewGuid().ToString();
        var user1 = new User("name", "surname", "email@a", "password", new Role("HomeOwner"));
        var user2 = new User("name2", "surname2", "email2@a", "password2", new Role("HomeOwner"));
        user2.Role.AddPermission(new Permit("ManageDevices") { Id = Permit.ManageDevices });
        var user1Guid = user1.Id;
        var user2Guid = user2.Id;
        var homeGuid = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.Parse(homeGuid),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            3,
            [
                new(
                    user1Guid,
                    Guid.Parse(homeGuid),
                    [],
                    true),
                new(
                    user2Guid,
                    Guid.Parse(homeGuid),
                    [],
                    false)
            ]);

        _sessionRepository.Setup(x => x.GetSessionByToken(token))
            .Returns(new Session(token, user2));
        _homeRepository.Setup(x => x.Exists(It.IsAny<Guid>()))
            .Returns(true);
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>()))
            .Returns(home);
        _userRepository.Setup(x => x.GetById(user1Guid)).Returns(user1);
        _userRepository.Setup(x => x.GetById(user2Guid)).Returns(user2);

        var act = () => _homeService.GetDevices(homeGuid, token);

        act.Should().Throw<PermissionDeniedException>().WithMessage("You dont have permission to do this");
    }

    [TestMethod]
    public void GetDevices_WithInsufficientPermissions_ShouldThrowException()
    {
        // Arrange
        var loggedUser = new User("Carlos", "Silva", "email@a", "password", new Role("NotHomeOwner"));

        var token = Guid.NewGuid().ToString();
        var homeGuid = Guid.NewGuid().ToString();

        var home = new Home(
            Guid.NewGuid(),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            2,
            [
                new AssociatedHome(
                    Guid.NewGuid(),
                    Guid.NewGuid(),
                    [],
                    true)
            ]);

        _sessionRepository.Setup(x => x.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        // Act
        var act = () => _homeService.GetDevices(homeGuid, token);

        // Assert
        act.Should().Throw<PermissionDeniedException>("You do not have permission to view devices of homes");
        _sessionRepository.VerifyAll();
    }

    [TestMethod]
    public void Getdevices_WithInvalidRoomName_ShouldThrowException()
    {
        var token = Guid.NewGuid().ToString();
        var user1 = new User("name", "surname", "email@a", "password", new Role("HomeOwner"));
        user1.Role.AddPermission(new Permit("ManageDevices") { Id = Permit.ManageDevices });
        var user1Guid = user1.Id;
        var homeGuid = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.Parse(homeGuid),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            1,
            [
                new(
                    user1Guid,
                    Guid.Parse(homeGuid),
                    [],
                    true)
            ]);

        _sessionRepository.Setup(x => x.GetSessionByToken(token))
            .Returns(new Session(token, user1));
        _homeRepository.Setup(x => x.Exists(It.IsAny<Guid>()))
            .Returns(true);
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>()))
            .Returns(home);

        var act = () => _homeService.GetDevices(homeGuid, token, "InvalidRoomName");

        act.Should().Throw<ArgumentException>().WithMessage("The room does not exist");
    }

    #endregion

    #region SendNotification

    [TestMethod]
    public void ReceiveNotifications_WhenHomeGuidIsInvalid_ShouldThrowException()
    {
        var user1 = new User("name", "surname", "email@a", "password", new Role("HomeOwner"));
        user1.Role.AddPermission(new Permit("ConfigureNotifications") { Id = Permit.ConfigureNotifications });
        var user2 = new User("name2", "surname2", "email2@a", "password2", new Role("HomeOwner"));
        var token = Guid.NewGuid().ToString();
        var homeGuid = Guid.NewGuid().ToString();

        _sessionRepository.Setup(x => x.GetSessionByToken(token))
            .Returns(new Session(token, user1));
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(() => null!);

        var act = () => _homeService.ReceivesNotifications(homeGuid, token, user2.Id.ToString());

        act.Should().Throw<ArgumentException>().WithMessage("The home does not exist");
    }

    [TestMethod]
    public void ReceiveNotifications_WhenUserIsNotLogged_ShouldThrowException()
    {
        var user1 = new User("name", "surname", "email@a", "password", new Role("HomeOwner"));
        var user1Guid = user1.Id;
        var user2 = new User("name2", "surname2", "email2@a", "password2", new Role("HomeOwner"));
        var user2Guid = user2.Id;
        var token = Guid.NewGuid().ToString();
        var homeGuid = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.Parse(homeGuid),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            3,
            [
                new(
                    user1Guid,
                    Guid.Parse(homeGuid),
                    [],
                    true),
                new(
                    user2Guid,
                    Guid.Parse(homeGuid),
                    [],
                    false)
            ]);

        _sessionRepository.Setup(x => x.GetSessionByToken(token))
            .Returns(() => null!);
        _homeRepository.Setup(x => x.Exists(It.IsAny<Guid>()))
            .Returns(true);
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(home);

        var act = () => _homeService.ReceivesNotifications(homeGuid, token, user2Guid.ToString());

        act.Should().Throw<AuthenticationException>()
            .WithMessage("You are not logged in or your token have expired");
    }

    [TestMethod]
    public void ReceiveNotifications_WhenUserIsNotAMember_ShouldThrowException()
    {
        var user1 = new User("name", "surname", "email@a", "password", new Role("HomeOwner"));
        user1.Role.AddPermission(new Permit("ConfigureNotifications") { Id = Permit.ConfigureNotifications });
        var user1Guid = user1.Id;
        var token = Guid.NewGuid().ToString();
        var homeGuid = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.Parse(homeGuid),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            3,
            [
                new(
                    user1Guid,
                    Guid.Parse(homeGuid),
                    [],
                    true),
            ]);

        _sessionRepository.Setup(x => x.GetSessionByToken(token))
            .Returns(new Session(token, user1));
        _homeRepository.Setup(x => x.Exists(It.IsAny<Guid>()))
            .Returns(true);
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(home);
        _userRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(() => null!);

        var act = () => _homeService.ReceivesNotifications(homeGuid, token, Guid.NewGuid().ToString());

        act.Should().Throw<ArgumentException>()
            .WithMessage("The user is not registered");
    }

    [TestMethod]
    public void ReceiveNotifications_WhenUserIsNotTheOwner_ShouldThrowException()
    {
        var user1 = new User("name", "surname", "email@a", "password", new Role("HomeOwner"));
        var user1Guid = user1.Id;
        var user2 = new User("name2", "surname2", "email2@a", "password2", new Role("HomeOwner"));
        user2.Role.AddPermission(new Permit("ConfigureNotifications") { Id = Permit.ConfigureNotifications });
        var user2Guid = user2.Id;
        var token = Guid.NewGuid().ToString();
        var homeGuid = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.Parse(homeGuid),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            3,
            [
                new(
                    user1Guid,
                    Guid.Parse(homeGuid),
                    [],
                    true),
                new(
                    user2Guid,
                    Guid.Parse(homeGuid),
                    [],
                    false)
            ]);

        _sessionRepository.Setup(x => x.GetSessionByToken(token))
            .Returns(new Session(token, user2));
        _homeRepository.Setup(x => x.Exists(It.IsAny<Guid>()))
            .Returns(true);
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(home);

        var act = () => _homeService.ReceivesNotifications(homeGuid, token, user2Guid.ToString());

        act.Should().Throw<PermissionDeniedException>().WithMessage("You must be the owner to do this");
    }

    [TestMethod]
    public void ReceiveNotifications_WithInsufficientPermissions_ShouldThrowException()
    {
        // Arrange
        var loggedUser = new User("Carlos", "Silva", "email@a", "password", new Role("NotHomeOwner"));

        var token = Guid.NewGuid().ToString();
        var homeGuid = Guid.NewGuid().ToString();
        var userGuid = Guid.NewGuid().ToString();

        var home = new Home(
            Guid.NewGuid(),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            2,
            [
                new AssociatedHome(
                    Guid.NewGuid(),
                    Guid.NewGuid(),
                    [],
                    true)
            ]);

        _sessionRepository.Setup(x => x.GetSessionByToken(token))
            .Returns(new Session(token, loggedUser));

        // Act
        var act = () => _homeService.ReceivesNotifications(homeGuid, token, userGuid);

        // Assert
        act.Should()
            .Throw<PermissionDeniedException>("You do not have permission to configure notifications for homes");
        _sessionRepository.VerifyAll();
    }

    #endregion

    #region ChangeAlias

    [TestMethod]
    public void ChangeAlias_WhenUserIsNotAMember_ShouldThrowException()
    {
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        user.Role.AddPermission(new Permit("ManageDevices") { Id = Permit.ManageDevices });
        var userGuid = user.Id;
        var homeGuid = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.Parse(homeGuid),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            1,
            [
            ]);
        var userToken = Guid.NewGuid().ToString();

        var company = new Company("Company", new User("John", "Doe", "email@a", "password", new Role("CompanyOwner")),
            "path", 1000, _modelValidator.Object);

        var deviceType = new DeviceType("Camera") { Id = DeviceType.Camera };
        var device = new Camera("Camera", new Modelo("C320"), "Camera360", deviceType, [], company, true, true);

        var deviceGuid = Guid.NewGuid().ToString();

        home.AssociatedDevices.Add(new AssociatedDevice(device.Id, home.Id, "test"));

        _sessionRepository.Setup(x => x.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session(userToken, user));
        _deviceRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(device);
        _homeRepository.Setup(x => x.Update(It.IsAny<Home>()));
        _homeRepository.Setup(x => x.GetHomeByHardware(It.IsAny<Guid>()))
            .Returns(home);

        var newAlias = "Garden";
        var act = () => _homeService.ChangeAlias(home.AssociatedDevices[0].HardwareId.ToString(), userToken, newAlias);
        act.Should().Throw<PermissionDeniedException>();
    }

    [TestMethod]
    public void ChangeAlias_WhenUserDoesNotHavePermission_ShouldThrowException()
    {
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        user.Role.AddPermission(new Permit("ManageDevices") { Id = Permit.ManageDevices });
        var userGuid = user.Id;
        var homeGuid = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.Parse(homeGuid),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            1,
            [
                new AssociatedHome(
                    userGuid,
                    Guid.Parse(homeGuid),
                    [],
                    true)
            ]);
        var userToken = Guid.NewGuid().ToString();

        var company = new Company("Company", new User("John", "Doe", "email@a", "password", new Role("CompanyOwner")),
            "path", 1000, _modelValidator.Object);

        var deviceType = new DeviceType("Camera") { Id = DeviceType.Camera };
        var modelo = new Modelo("C320");
        var device = new Camera("Camera", modelo, "Camera360", deviceType, [], company, true, true);

        var deviceGuid = Guid.NewGuid().ToString();

        home.AssociatedDevices.Add(new AssociatedDevice(device.Id, home.Id, "test"));

        _sessionRepository.Setup(x => x.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session(userToken, user));
        _deviceRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(device);
        _homeRepository.Setup(x => x.Update(It.IsAny<Home>()));
        _homeRepository.Setup(x => x.GetHomeByHardware(It.IsAny<Guid>()))
            .Returns(home);

        var newAlias = "Garden";
        var act = () => _homeService.ChangeAlias(home.AssociatedDevices[0].HardwareId.ToString(), userToken, newAlias);
        act.Should().Throw<PermissionDeniedException>();
    }

    [TestMethod]
    public void ChangeAlias_WhenHardwareIdIsntAssociated_ShouldThrowException()
    {
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        user.Role.AddPermission(new Permit("ManageDevices") { Id = Permit.ManageDevices });
        var userGuid = user.Id;
        var homeGuid = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.Parse(homeGuid),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            1,
            [
                new AssociatedHome(
                    userGuid,
                    Guid.Parse(homeGuid),
                    [
                        new HomePermit(Guid.Parse("3410b141-f8f2-494f-b596-ba4dc8e3de10"), "AddDevices")
                    ],
                    true)
            ]);
        var userToken = Guid.NewGuid().ToString();

        var company = new Company("Company", new User("John", "Doe", "email@a", "password", new Role("CompanyOwner")),
            "path", 1000, _modelValidator.Object);

        var deviceType = new DeviceType("Camera") { Id = DeviceType.Camera };
        var device = new Camera("Camera", new Modelo("C320"), "Camera360", deviceType, [], company, true, true);

        _sessionRepository.Setup(x => x.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session(userToken, user));
        _deviceRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(device);
        _homeRepository.Setup(x => x.Update(It.IsAny<Home>()));
        _homeRepository.Setup(x => x.GetHomeByHardware(It.IsAny<Guid>()))
            .Returns(() => null);
        var alias = string.Empty;

        var act = () => _homeService.ChangeAlias(Guid.NewGuid().ToString(), userToken, alias);

        act.Should().Throw<ArgumentException>();
    }

    #endregion

    #region AddDeviceToRoom

    [TestMethod]
    public void AddDeviceToRoom_WhenUserIsNotLogged_ShouldThrowException()
    {
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        var userGuid = user.Id;
        var userToken = Guid.NewGuid().ToString();
        _sessionRepository.Setup(x => x.GetSessionByToken(It.IsAny<string>()))
            .Returns(() => null!);

        var act = () =>
            _homeService.AddDeviceToRoom(Guid.NewGuid().ToString(), "Living Room",
                Guid.NewGuid().ToString(), userToken);
        act.Should().Throw<AuthenticationException>();
    }

    [TestMethod]
    public void AddDeviceToRoom_WhenHomeGuidIsInvalid_ShouldThrowException()
    {
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        var userToken = Guid.NewGuid().ToString();

        _sessionRepository.Setup(x => x.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session(userToken, user));
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>()))
            .Returns(() => null!);

        var act = () =>
            _homeService.AddDeviceToRoom(Guid.NewGuid().ToString(), "Living Room",
                Guid.NewGuid().ToString(), userToken);
        act.Should().Throw<ArgumentException>();
    }

    [TestMethod]
    public void AddDeviceToRoom_WhenUserIsNotAMember_ShouldThrowException()
    {
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        var userGuid = user.Id;
        var userToken = Guid.NewGuid().ToString();
        var homeGuid = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.Parse(homeGuid),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            3,
            [
            ]);

        _sessionRepository.Setup(x => x.GetSessionByToken(userToken))
            .Returns(new Session(userToken, user));
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>()))
            .Returns(home);

        var act = () =>
            _homeService.AddDeviceToRoom(homeGuid, "Living Room",
                Guid.NewGuid().ToString(), userToken);
        act.Should().Throw<PermissionDeniedException>();
    }

    [TestMethod]
    public void AddDeviceToRoom_WhenUserDoesNotHavePermission_ShouldThrowException()
    {
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        var userGuid = user.Id;
        var userToken = Guid.NewGuid().ToString();
        var homeGuid = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.Parse(homeGuid),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            3,
            [
                new AssociatedHome(
                    userGuid,
                    Guid.Parse(homeGuid),
                    [],
                    false)
            ]);

        _sessionRepository.Setup(x => x.GetSessionByToken(userToken))
            .Returns(new Session(userToken, user));
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>()))
            .Returns(home);

        var act = () =>
            _homeService.AddDeviceToRoom(homeGuid, "Living Room",
                Guid.NewGuid().ToString(), userToken);
        act.Should().Throw<PermissionDeniedException>();
    }

    [TestMethod]
    public void AddDeviceToRoom_WhenDeviceGuidIsInvalid_ShouldThrowException()
    {
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        var userGuid = user.Id;
        var userToken = Guid.NewGuid().ToString();
        var homeGuid = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.Parse(homeGuid),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            3,
            [
                new AssociatedHome(
                    userGuid,
                    Guid.Parse(homeGuid),
                    [],
                    true)
            ]);

        _sessionRepository.Setup(x => x.GetSessionByToken(userToken))
            .Returns(new Session(userToken, user));
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>()))
            .Returns(home);

        var act = () =>
            _homeService.AddDeviceToRoom(homeGuid, "Living Room",
                Guid.NewGuid().ToString(), userToken);
        act.Should().Throw<ArgumentException>();
    }

    [TestMethod]
    public void AddDeviceToRoom_WhenDeviceIsAlreadyAssociatedToARoom_ShouldThrowException()
    {
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        var userGuid = user.Id;
        var userToken = Guid.NewGuid().ToString();
        var homeGuid = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.Parse(homeGuid),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            1,
            [
                new AssociatedHome(
                    userGuid,
                    Guid.Parse(homeGuid),
                    [],
                    true)
            ]);

        var company = new Company("Company", new User("John", "Doe", "email@a", "password", new Role("CompanyOwner")),
            "path", 1000, _modelValidator.Object);

        var deviceType = new DeviceType("Camera") { Id = DeviceType.Camera };
        var device = new Camera("Camera", new Modelo("C320"), "Camera360", deviceType, [], company, true, true);

        home.AssociatedDevices.Add(new AssociatedDevice(device.Id, home.Id, "test"));
        var hardwareId = home.AssociatedDevices[0].HardwareId;
        _sessionRepository.Setup(x => x.GetSessionByToken(userToken))
            .Returns(new Session(userToken, user));
        _homeRepository.Setup(x => x.Update(It.IsAny<Home>()));
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>()))
            .Returns(home);

        _homeService.AddDeviceToRoom(homeGuid, "Living Room", hardwareId.ToString(), userToken);
        var resp = () => _homeService.AddDeviceToRoom(homeGuid, "Living Room", hardwareId.ToString(), userToken);
        resp.Should().Throw<ArgumentException>();
    }

    #endregion

    #region GetUserHomes

    [TestMethod]
    public void GetUserHomes_WithInvalidSession_ShouldThrowException()
    {
        var token = Guid.NewGuid().ToString();
        _sessionRepository.Setup(x => x.GetSessionByToken(token)).Returns(() => null!);

        var act = () => _homeService.GetUserHomes(token);

        act.Should().Throw<AuthenticationException>().WithMessage("You are not logged in or your token have expired");
    }

    #endregion

    #endregion

    #region Success

    [TestMethod]
    public void Create_WhenArgumentsAreValid_ShouldReturnHome()
    {
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        user.Role.AddPermission(new Permit("CreateHome") { Id = Permit.CreateHome });
        var token = Guid.NewGuid().ToString();
        var args = new CreateHomeArgs(
            name: "Name",
            addressStreet: "street",
            addressNumber: 1,
            latitude: "17.566",
            longitude: "16.245",
            numberOfResidents: 1);
        _sessionRepository.Setup(x => x.GetSessionByToken(token)).Returns(new Session(token, user));

        _homeRepository.Setup(x => x.Add(It.IsAny<Home>()));

        var result = _homeService.Create(args, token);

        result.Should().NotBeNull();
        result.AddressStreet.Should().Be(args.AddressStreet);
        result.AddressNumber.Should().Be(args.AddressNumber);
        result.Latitude.Should().Be(args.Latitude);
        result.Longitude.Should().Be(args.Longitude);
        result.NumberOfResidents.Should().Be(args.NumberOfResidents);
    }

    [TestMethod]
    public void GetById_WhenHomeGuidIsValid_ShouldReturnHome()
    {
        var homeGuid = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.Parse(homeGuid),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            1,
            []);

        _homeRepository.Setup(x => x.Exists(It.IsAny<Guid>()))
            .Returns(true);
        _homeRepository.Setup(x => x.GetById(Guid.Parse(homeGuid)))
            .Returns(home);

        var result = _homeService.GetById(homeGuid);

        result.Should().NotBeNull();
        result.Id.Should().Be(home.Id.ToString());
        result.AddressStreet.Should().Be(home.AddressStreet);
        result.AddressNumber.Should().Be(home.AddressNumber);
        result.Latitude.Should().Be(home.Latitude);
        result.Longitude.Should().Be(home.Longitude);
        result.NumberOfResidents.Should().Be(home.NumberOfResidents);
    }

    [TestMethod]
    public void DeleteById_WhenHomeGuidIsValid_ShouldDeleteHome()
    {
        var homeGuid = Guid.NewGuid().ToString();

        _homeRepository.Setup(x => x.Exists(It.IsAny<Guid>()))
            .Returns(true);
        _homeRepository.Setup(x => x.Delete(It.IsAny<Guid>()));

        _homeService.DeleteById(homeGuid);
    }

    [TestMethod]
    public void AddMember_WhenHomeGuidAndUserGuidAreValid_ShouldAddMember()
    {
        var owner = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        owner.Role.AddPermission(new Permit("ManageMembers") { Id = Permit.ManageMembers });
        var ownerGuid = owner.Id.ToString();
        var token = Guid.NewGuid().ToString();
        var user = new User("Manuel", "Silva", "email@b", "password", new Role("HomeOwner"));
        var home = new Home(
            Guid.NewGuid(),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            2,
            [
                new(
                    Guid.Parse(ownerGuid),
                    Guid.NewGuid(),
                    [],
                    true)
            ]);
        _sessionRepository.Setup(x => x.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session(token, owner));

        _homeRepository.Setup(x => x.Exists(It.IsAny<Guid>()))
            .Returns(true);
        _userRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(user);
        _homeRepository.Setup(x => x.Update(It.IsAny<Home>()));
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>()))
            .Returns(home);

        _homeService.AddMember(home.Id.ToString(), token, Guid.NewGuid().ToString());
    }

    [TestMethod]
    public void AddDevice_WhenDeviceDataIsValid_ShouldAddDevice()
    {
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        user.Role.AddPermission(new Permit("ManageDevices") { Id = Permit.ManageDevices });
        var userGuid = user.Id;
        var homeGuid = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.Parse(homeGuid),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            1,
            [
                new AssociatedHome(
                    userGuid,
                    Guid.Parse(homeGuid),
                    [
                        new HomePermit(Guid.Parse("3410b141-f8f2-494f-b596-ba4dc8e3de10"), "AddDevices")
                    ],
                    true)
            ]);
        var userToken = Guid.NewGuid().ToString();

        var company = new Company("Company",
            new User("John", "Doe", "email@a", "password", new Role("CompanyOwner")),
            "path", 1000, _modelValidator.Object);

        var deviceType = new DeviceType("Camera") { Id = DeviceType.Camera };
        var model = new Modelo("C320");
        var device = new Camera("Camera", model, "Camera360", deviceType, [], company, true, true);

        var deviceGuid = Guid.NewGuid().ToString();

        _sessionRepository.Setup(x => x.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session(userToken, user));
        _deviceRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(device);
        _homeRepository.Setup(x => x.Update(It.IsAny<Home>()));
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>()))
            .Returns(home);

        _homeService.AddDevice(homeGuid, deviceGuid, userToken);
        _homeRepository.VerifyAll();
        _deviceRepository.VerifyAll();
        _userRepository.VerifyAll();
    }

    [TestMethod]
    public void GetMembers_WhenDataIsValid_ShouldReturnMembers()
    {
        var token = Guid.NewGuid().ToString();
        var user1 = new User("name", "surname", "email@a", "password", new Role("HomeOwner"));
        user1.Role.AddPermission(new Permit("ManageMembers") { Id = Permit.ManageMembers });

        var user2 = new User("name2", "surname2", "email2@a", "password2", new Role("HomeOwner"));
        var user1Guid = user1.Id;
        var user2Guid = user2.Id;
        var homeGuid = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.Parse(homeGuid),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            3,
            [
                new(
                    user1Guid,
                    Guid.Parse(homeGuid),
                    [],
                    true),
                new(
                    user2Guid,
                    Guid.Parse(homeGuid),
                    [],
                    false)
            ]);

        _sessionRepository.Setup(x => x.GetSessionByToken(token))
            .Returns(new Session(token, user1));
        _homeRepository.Setup(x => x.Exists(It.IsAny<Guid>()))
            .Returns(true);
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>()))
            .Returns(home);
        _userRepository.Setup(x => x.GetById(user1Guid)).Returns(user1);
        _userRepository.Setup(x => x.GetById(user2Guid)).Returns(user2);

        var result = _homeService.GetMembers(homeGuid, token);

        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result[0].Name.Should().Be(user1.FirstName);
        result[1].Name.Should().Be(user2.FirstName);
    }

    [TestMethod]
    public void GetDevices_WhenDataIsValid_ShouldReturnDevices()
    {
        var token = Guid.NewGuid().ToString();
        var user1 = new User("name", "surname", "email@a", "password", new Role("HomeOwner"));
        user1.Role.AddPermission(new Permit("ManageDevices") { Id = Permit.ManageDevices });

        var user1Guid = user1.Id;
        var homeGuid = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.Parse(homeGuid),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            1,
            [
                new(
                    user1Guid,
                    Guid.Parse(homeGuid),
                    [],
                    true),
            ]);

        var company = new Company("Company",
            new User("John", "Doe", "email@a", "password", new Role("CompanyOwner")),
            "path", 1000, _modelValidator.Object);

        var deviceType = new DeviceType("Camera") { Id = DeviceType.Camera };
        var model = new Modelo("C320");
        var device = new Camera("Camera", model, "Camera360", deviceType, ["photo1"], company, true, true);
        home.AssociatedDevices.Add(new AssociatedDevice(device.Id, home.Id, device.Name!));

        _sessionRepository.Setup(x => x.GetSessionByToken(token))
            .Returns(new Session(token, user1));
        _homeRepository.Setup(x => x.Exists(It.IsAny<Guid>()))
            .Returns(true);
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>()))
            .Returns(home);
        _deviceRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(device);

        var result = _homeService.GetDevices(homeGuid, token);

        result.Should().NotBeNull();
        result.Should().HaveCount(1);
        result[0].Name.Should().Be(device.Name);
    }

    [TestMethod]
    public void SendNotifications_WhenDataIsValid_ShouldSendNotifications()
    {
        var user1 = new User("name", "surname", "email@a", "password", new Role("HomeOwner"));
        user1.Role.AddPermission(new Permit("ConfigureNotifications") { Id = Permit.ConfigureNotifications });
        var user1Guid = user1.Id;
        var user2 = new User("name2", "surname2", "email2@a", "password2", new Role("HomeOwner"));
        var user2Guid = user2.Id;
        var token = Guid.NewGuid().ToString();
        var homeGuid = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.Parse(homeGuid),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            1,
            [
                new(user1Guid, Guid.Parse(homeGuid), [], true),
                new(user2Guid, Guid.Parse(homeGuid), [], false)
            ]);

        _sessionRepository.Setup(x => x.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session(token, user1));
        _homeRepository.Setup(x => x.Exists(It.IsAny<Guid>()))
            .Returns(true);
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>()))
            .Returns(home);
        _userRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(user2);

        _homeService.ReceivesNotifications(homeGuid, token, user2Guid.ToString());

        home.Members[1].Permits.Exists(x => x.Name == "ReceiveNotifications").Should().BeTrue();
    }

    [TestMethod]
    public void ChangeAlias_WhenAliasIsNullOrEmpty_ShouldUseDeviceName()
    {
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        user.Role.AddPermission(new Permit("ManageDevices") { Id = Permit.ManageDevices });
        var userGuid = user.Id;
        var homeGuid = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.Parse(homeGuid),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            1,
            [
                new AssociatedHome(
                    userGuid,
                    Guid.Parse(homeGuid),
                    [
                        new HomePermit(Guid.Parse("3410b141-f8f2-494f-b596-ba4dc8e3de10"), "AddDevices")
                    ],
                    true)
            ]);
        var userToken = Guid.NewGuid().ToString();

        var company = new Company("Company",
            new User("John", "Doe", "email@a", "password", new Role("CompanyOwner")),
            "path", 1000, _modelValidator.Object);

        var deviceType = new DeviceType("Camera") { Id = DeviceType.Camera };
        var device = new Camera("Camera", new Modelo("C320"), "Camera360", deviceType, [], company, true, true);

        var deviceGuid = Guid.NewGuid().ToString();

        home.AssociatedDevices.Add(new AssociatedDevice(device.Id, home.Id, "test"));

        _sessionRepository.Setup(x => x.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session(userToken, user));
        _deviceRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(device);
        _homeRepository.Setup(x => x.Update(It.IsAny<Home>()));
        _homeRepository.Setup(x => x.GetHomeByHardware(It.IsAny<Guid>()))
            .Returns(home);

        _homeService.ChangeAlias(home.AssociatedDevices[0].HardwareId.ToString(), userToken, string.Empty);
        _homeRepository.VerifyAll();
        _deviceRepository.VerifyAll();
        _userRepository.VerifyAll();
        home.AssociatedDevices[0].Alias.Should().Be(device.Name);
    }

    [TestMethod]
    public void ChangeAlias_WhenAliasIsFilled_ShouldUseAlias()
    {
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        user.Role.AddPermission(new Permit("ManageDevices") { Id = Permit.ManageDevices });
        var userGuid = user.Id;
        var homeGuid = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.Parse(homeGuid),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            1,
            [
                new AssociatedHome(
                    userGuid,
                    Guid.Parse(homeGuid),
                    [
                        new HomePermit(Guid.Parse("3410b141-f8f2-494f-b596-ba4dc8e3de10"), "AddDevices")
                    ],
                    true)
            ]);
        var userToken = Guid.NewGuid().ToString();

        var company = new Company("Company",
            new User("John", "Doe", "email@a", "password", new Role("CompanyOwner")),
            "path", 1000, _modelValidator.Object);

        var deviceType = new DeviceType("Camera") { Id = DeviceType.Camera };
        var device = new Camera("Camera", new Modelo("C320"), "Camera360", deviceType, [], company, true, true);

        var deviceGuid = Guid.NewGuid().ToString();

        home.AssociatedDevices.Add(new AssociatedDevice(device.Id, home.Id, "test"));

        _sessionRepository.Setup(x => x.GetSessionByToken(It.IsAny<string>()))
            .Returns(new Session(userToken, user));
        _deviceRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(device);
        _homeRepository.Setup(x => x.Update(It.IsAny<Home>()));
        _homeRepository.Setup(x => x.GetHomeByHardware(It.IsAny<Guid>()))
            .Returns(home);

        var newAlias = "Garden";
        _homeService.ChangeAlias(home.AssociatedDevices[0].HardwareId.ToString(), userToken, newAlias);
        _homeRepository.VerifyAll();
        _userRepository.VerifyAll();
        home.AssociatedDevices[0].Alias.Should().Be(newAlias);
    }

    [TestMethod]
    public void AddDeviceToRoom_WhenDataIsValid_ShouldAddDeviceToRoom()
    {
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        var userGuid = user.Id;
        var userToken = Guid.NewGuid().ToString();
        var homeGuid = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.Parse(homeGuid),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            1,
            [
                new AssociatedHome(
                    userGuid,
                    Guid.Parse(homeGuid),
                    [],
                    true)
            ]);

        var company = new Company("Company", new User("John", "Doe", "email@a", "password", new Role("CompanyOwner")),
            "path", 1000, _modelValidator.Object);

        var deviceType = new DeviceType("Camera") { Id = DeviceType.Camera };
        var device = new Camera("Camera", new Modelo("C320"), "Camera360", deviceType, [], company, true, true);

        home.AssociatedDevices.Add(new AssociatedDevice(device.Id, home.Id, "test"));
        var hardwareId = home.AssociatedDevices[0].HardwareId;
        _sessionRepository.Setup(x => x.GetSessionByToken(userToken))
            .Returns(new Session(userToken, user));
        _homeRepository.Setup(x => x.Update(It.IsAny<Home>()));
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>()))
            .Returns(home);

        _homeService.AddDeviceToRoom(homeGuid, "Living Room", hardwareId.ToString(), userToken);
        home.Rooms[0].Name.Should().Be("Living Room");
        home.Rooms[0].Devices.Should().HaveCount(1);
        _homeRepository.VerifyAll();
        _deviceRepository.VerifyAll();
        _userRepository.VerifyAll();
    }

    [TestMethod]
    public void GetDevices_ByRoomName_ShouldReturnDevices()
    {
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        var userGuid = user.Id;
        user.Role.AddPermission(new Permit("ManageDevices") { Id = Permit.ManageDevices });
        var userToken = Guid.NewGuid().ToString();
        var homeGuid = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.Parse(homeGuid),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            1,
            [
                new AssociatedHome(
                    userGuid,
                    Guid.Parse(homeGuid),
                    [],
                    true)
            ]);

        var company = new Company("Company", new User("John", "Doe", "email@a", "password", new Role("CompanyOwner")),
            "path", 1000, _modelValidator.Object);

        var deviceType = new DeviceType("Camera") { Id = DeviceType.Camera };
        var device = new Camera("Camera", new Modelo("C320"), "Camera360", deviceType, [], company, true, true);
        var camera = new AssociatedDevice(device.Id, home.Id, "nose");
        var other = new AssociatedDevice(device.Id, home.Id, "other");
        home.AssociatedDevices.Add(camera);
        home.AssociatedDevices.Add(other);
        home.Rooms.Add(new Room("Living Room", home.Id.ToString(), other));
        home.Rooms[0].Devices.Add(camera);
        _deviceRepository.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(device);
        _sessionRepository.Setup(x => x.GetSessionByToken(userToken))
            .Returns(new Session(userToken, user));
        _homeRepository.Setup(x => x.GetById(It.IsAny<Guid>()))
            .Returns(home);

        var result = _homeService.GetDevices(homeGuid, userToken, "Living Room");

        result.Should().NotBeNull();
        result.Should().HaveCount(2);
    }

    [TestMethod]
    public void GetUserHomes_WhenDataIsValid_ShouldReturnHomes()
    {
        var token = Guid.NewGuid().ToString();
        var user = new User("Carlos", "Silva", "email@a", "password", new Role("HomeOwner"));
        var userGuid = user.Id;
        var homeGuid = Guid.NewGuid().ToString();
        var home = new Home(
            Guid.Parse(homeGuid),
            "Name",
            "street",
            1,
            "17.566",
            "16.245",
            1,
            [
            ]);
        var associatedHome = new AssociatedHome(userGuid, Guid.Parse(homeGuid), [], true);
        user.AssociatedHomes.Add(associatedHome);
        home.Members.Add(associatedHome);

        _sessionRepository.Setup(x => x.GetSessionByToken(token))
            .Returns(new Session(token, user));
        _homeRepository.Setup(x => x.GetById(Guid.Parse(homeGuid))).Returns(home);

        var result = _homeService.GetUserHomes(token);

        result.Should().NotBeNull();
        result.Should().HaveCount(1);
        result[0].Id.Should().Be(home.Id.ToString());
        result[0].AddressStreet.Should().Be(home.AddressStreet);
        result[0].AddressNumber.Should().Be(home.AddressNumber);
        result[0].Latitude.Should().Be(home.Latitude);
        result[0].Longitude.Should().Be(home.Longitude);
        result[0].NumberOfResidents.Should().Be(home.NumberOfResidents);
    }

    #endregion
}
