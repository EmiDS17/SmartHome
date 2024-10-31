using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SmartHome.BusinessLogic.Devices;
using SmartHome.BusinessLogic.Devices.Entities;

namespace SmartHome.Persistence.Repositories;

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

    public List<Device> GetFilteredPaginatedDevices(int page, int pageSize, Expression<Func<Device, bool>> predicate)
    {
        return _context.Set<Device>()
            .Where(predicate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();
    }

    public int GetFilteredDevicesCount(Expression<Func<Device, bool>> predicate)
    {
        return _context.Set<Device>()
            .Count(predicate);
    }

    public DeviceType? GetDeviceTypeById(Guid id)
    {
        return _context.Set<DeviceType>().Find(id);
    }

    public List<DeviceType> GetDeviceTypes()
    {
        return _context.Set<DeviceType>().ToList();
    }
}
