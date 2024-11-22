namespace SmartHome.BusinessLogic.Users.DTOs;

public record NotificationFilterParams
{
    public string? DeviceType { get; set; }
    public string? CreationTime { get; set; }
    public bool? IsRead { get; set; }

    public NotificationFilterParams()
    {
    }

    public NotificationFilterParams(string? deviceType = null, string? creationTime = null, bool? isRead = null)
    {
        DeviceType = deviceType;
        CreationTime = creationTime;
        IsRead = isRead;
    }
}
