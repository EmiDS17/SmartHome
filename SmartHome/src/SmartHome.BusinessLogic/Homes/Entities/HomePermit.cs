namespace SmartHome.BusinessLogic.Homes.Entities;

public class HomePermit
{
    #region seeded HomePermits

    public static readonly Guid ReceiveNotifications = Guid.Parse("3aed758a-a421-40a0-8d99-58b6abb385a5");
    public static readonly Guid AddDevices = Guid.Parse("3410b141-f8f2-494f-b596-ba4dc8e3de10");
    public static readonly Guid ListDevices = Guid.Parse("58be7da9-316c-4c05-97b4-c39b84b3d245");
    public static readonly Guid CreateRoom = Guid.Parse("6e2a6110-046a-405b-8a34-70c6542a29fe");

    #endregion

    public Guid Id { get; init; }
    public string Name { get; init; } = null!;

    public HomePermit()
    {
    }

    public HomePermit(Guid id, string name)
    {
        Id = id;
        Name = name;
    }
}
