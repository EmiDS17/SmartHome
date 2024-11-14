namespace SmartHome.BusinessLogic.Devices.Entities;

/// <summary>
/// Represents the possible states of a device or component.
/// </summary>
public enum DeviceState
{
    /// <summary>
    /// The device or component is turned on.
    /// </summary>
    On,

    /// <summary>
    /// The device or component is turned off.
    /// </summary>
    Off,

    /// <summary>
    /// The device or component is open.
    /// </summary>
    Open,

    /// <summary>
    /// The device or component is closed.
    /// </summary>
    Close,

    /// <summary>
    /// The device or component has no defined state.
    /// </summary>
    NoState
}
