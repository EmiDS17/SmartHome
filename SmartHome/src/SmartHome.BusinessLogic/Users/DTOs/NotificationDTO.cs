using SmartHome.BusinessLogic.Devices.Entities;

namespace SmartHome.BusinessLogic.Users.DTOs;

public record NotificationDTO
{
    public string Id { get; init; } = null!;
    public string HomeName { get; init; } = null!;

    public string DeviceAlias { get; init; } = null!;

    public string NotificationType { get; init; } = null!;

    public bool IsRead { get; set; } = false;

    public NotificationDTO(Notification notification)
    {
        Id = notification.Id.ToString();
        HomeName = notification.Home.Name;
        NotificationType = nameof(notification.NotificationType);
        DeviceAlias = notification.Device.Alias;
        IsRead = notification.IsRead;
    }
}
