namespace SmartHome.BusinessLogic.Homes.Entities;

public class AddMemberArgs
{
    public bool Notifications { get; set; }
    public bool AddDevices { get; set; }
    public bool ListDevices { get; set; }

    public bool CreateRoom { get; set; }
}
