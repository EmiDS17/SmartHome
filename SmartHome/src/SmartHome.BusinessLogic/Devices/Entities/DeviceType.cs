namespace SmartHome.BusinessLogic.Devices.Entities;

public record DeviceType
{
    #region seeded types

    public static readonly DeviceType Camera = new DeviceType("Camera");
    public static readonly DeviceType Sensor = new DeviceType("Sensor");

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
