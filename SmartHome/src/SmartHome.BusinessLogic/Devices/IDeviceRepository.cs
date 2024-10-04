using SmartHome.BusinessLogic.Devices.Entities;

namespace SmartHome.BusinessLogic.Devices;

public interface IDeviceRepository
{
    public void AddDevice(Camera camera);
    public Device GetById(Guid id);
}
