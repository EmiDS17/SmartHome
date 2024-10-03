using SmartHome.BusinessLogic.Devices.Entities;

namespace SmartHome.BusinessLogic.Devices;

public interface IDeviceRepository
{
    public void AddCamera(Camera camera);
    public Device GetById(Guid id);
}
