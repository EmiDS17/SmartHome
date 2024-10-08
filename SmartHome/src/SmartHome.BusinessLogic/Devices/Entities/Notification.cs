using SmartHome.BusinessLogic.Homes.Entities;

namespace SmartHome.BusinessLogic.Devices.Entities;

public record Notification
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public virtual Home Home { get; init; } = null!;

    public virtual AssociatedDevice? Device { get; init; } = null!;

    public string Message { get; init; } = null!;

    public bool IsRead { get; set; } = false;

    public DateTime CreateAt { get; init; } = DateTime.Now;

    public Notification() { }

    public Notification(Home home, string message, AssociatedDevice? device = null)
    {
        Home = home;
        Message = message;
        Device = device;
    }
}
