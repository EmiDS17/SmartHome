using SmartHome.BusinessLogic.Devices.Entities;

namespace SmartHome.BusinessLogic.Devices;

public interface IDeviceRepository
{
    public void AddDevice(Device device);
    public Device? GetById(Guid id);
    public List<Device> GetAll();
    public List<Device> GetFilteredPaginatedDevices(int page, int pageSize, Func<Device, bool> predicate);
    public int GetFilteredDevicesCount(Func<Device, bool> predicate);
    public DeviceType? GetDeviceTypeById(Guid id);
    public List<DeviceType> GetDeviceTypes();
}
