using SmartHome.BusinessLogic.Devices.Entities;

namespace SmartHome.BusinessLogic.Users.DTOs;

public record NotificationDTO
{
    public string HomeName { get; init; } = null!;

    public string DeviceAlias { get; init; } = null!;

    public string NotificationType { get; init; } = null!;

    public NotificationDTO(Notification notification)
    {
        HomeName = notification.Home.Name;
        NotificationType = notification.NotificationType.ToString();
        DeviceAlias = notification.Device.Alias;
    }
}
