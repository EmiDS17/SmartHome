namespace SmartHome.BusinessLogic.Homes.Entities;

public class AddMemberArgs
{
    public bool Notifications { get; set; }
    public bool AddDevices { get; set; }
    public bool ListDevices { get; set; }

    public AddMemberArgs()
    {
    }

    public AddMemberArgs(bool notifications, bool addDevices, bool listDevices)
    {
        Notifications = notifications;
        AddDevices = addDevices;
        ListDevices = listDevices;
    }
}
