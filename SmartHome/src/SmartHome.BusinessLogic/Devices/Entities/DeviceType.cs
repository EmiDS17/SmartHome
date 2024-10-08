namespace SmartHome.BusinessLogic.Devices.Entities;

public record DeviceType
{
    #region seeded types

    public static readonly Guid Camera = Guid.Parse("c54f51e4-9960-44bf-8802-0c796d1ed8d8");
    public static readonly Guid Sensor = Guid.Parse("8ba9f38b-93d8-4abd-a9e6-021b4eab33e2");

    #endregion

    public Guid Id { get; init; } = Guid.NewGuid();
    private readonly string _type = null!;

    public DeviceType(string type)
    {
        Type = type;
    }

    public string Type
    {
        get => _type;
        init => _type = value ?? throw new ArgumentNullException(nameof(value));
    }
}
