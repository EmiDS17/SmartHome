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

    public void AddDevice(Device camera)
    {
        throw new NotImplementedException();
    }

    public Device GetById(Guid id)
    {
        throw new NotImplementedException();
    }

    public DeviceType GetDeviceType(Guid id)
    {
        throw new NotImplementedException();
    }
}
