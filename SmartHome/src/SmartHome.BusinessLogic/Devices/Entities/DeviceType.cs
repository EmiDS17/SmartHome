namespace SmartHome.BusinessLogic.Devices.Entities;

public class DeviceType
{
    #region seeded types

    public static DeviceType Camera = new DeviceType("Camera");

    #endregion

    public Guid Id { get; } = Guid.NewGuid();
    private readonly string _type = null!;

    private DeviceType(string type)
    {
        Type = type;
    }

    public string Type
    {
        get => _type;
        init => _type = value ?? throw new ArgumentNullException(nameof(value));
    }
}
