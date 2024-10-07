using Microsoft.EntityFrameworkCore;
using SmartHome.BusinessLogic.Devices.Entities;

namespace SmartHome.BusinessLogic.Devices;

public class DeviceRepository : IDeviceRepository
{
    private readonly DbContext _context;

    public DeviceRepository(DbContext context)
    {
        _context = context;
    }

    public void AddDevice(Device device)
    {
        _context.Add(device);
        _context.SaveChanges();
    }

    public Device? GetById(Guid id)
    {
        return _context.Set<Device>().Find(id);
    }

    public List<Device> GetAll()
    {
        return _context.Set<Device>().ToList();
    }

    public DeviceType? GetDeviceTypeById(Guid id)
    {
        return _context.Set<DeviceType>().Find(id);
    }

    public List<DeviceType> GetAllDeviceTypes()
    {
        return _context.Set<DeviceType>().ToList();
    }
}
