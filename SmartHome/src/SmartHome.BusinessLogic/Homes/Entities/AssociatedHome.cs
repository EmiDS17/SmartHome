using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Homes.Entities;

public class AssociatedHome
{
    public User User { get; init; } = null!;
    public Home Home { get; init; } = null!;
    public List<HomePermit> Permits { get; set; } = null!;
    public bool IsOwner { get; init; }

    public AssociatedHome(User user, Home home, List<HomePermit> permits, bool isOwner)
    {
        User = user;
        Home = home;
        Permits = permits;
        IsOwner = isOwner;
    }
}
