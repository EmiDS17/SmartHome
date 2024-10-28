using SmartHome.BusinessLogic.Devices.Entities;

namespace SmartHome.BusinessLogic.Homes.Entities;

public class AssociatedHome
{
    public Guid UserId { get; init; }
    public Guid HomeId { get; init; }
    public virtual List<HomePermit?> Permits { get; set; } = null!;
    public bool IsOwner { get; init; }

    public virtual List<Notification> Notifications { get; set; } = [];

    public AssociatedHome()
    {
    }

    public AssociatedHome(Guid userId, Guid homeId, List<HomePermit?> permits, bool isOwner)
    {
        UserId = userId;
        HomeId = homeId;
        Permits = permits;
        IsOwner = isOwner;
    }
}
