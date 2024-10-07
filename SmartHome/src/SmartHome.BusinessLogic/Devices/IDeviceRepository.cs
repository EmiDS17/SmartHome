using SmartHome.BusinessLogic.Devices.Entities;

namespace SmartHome.BusinessLogic.Devices;

public interface IDeviceRepository
{
    public Device GetById(Guid id);
    public void AddDevice(Device camera);

    public List<Device> GetAll();

    public List<DeviceType> GetDeviceTypes();
}
