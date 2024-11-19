using SmartHome.BusinessLogic.Devices.Entities;

namespace SmartHome.BusinessLogic.Homes.Entities;

public class AssociatedHome
{
    public Guid UserId { get; init; }
    public Guid HomeId { get; init; }
    public virtual List<HomePermitAssociation> Permits { get; set; } = [];
    public bool IsOwner { get; init; }

    public virtual List<Notification> Notifications { get; set; } = [];

    public AssociatedHome()
    {
    }

    public AssociatedHome(Guid userId, Guid homeId, bool isOwner)
    {
        UserId = userId;
        HomeId = homeId;
        IsOwner = isOwner;
        Permits = [];
    }

    public void AddPermit(List<HomePermit> permits)
    {
        Permits = Permits
            .Concat(
                permits
                    .Where(p => Permits.All(pa => pa.HomePermitId != p.Id))
                    .Select(p => new HomePermitAssociation(UserId, HomeId, p.Id)))
            .ToList();
    }
}
