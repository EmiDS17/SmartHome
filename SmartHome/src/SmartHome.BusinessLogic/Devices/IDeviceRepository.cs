using SmartHome.BusinessLogic.Devices.Entities;

namespace SmartHome.BusinessLogic.Devices;

public interface IDeviceRepository
{
    public void AddDevice(Device device);
    public Device? GetById(Guid id);
    public DeviceType? GetDeviceType(Guid id);
}
