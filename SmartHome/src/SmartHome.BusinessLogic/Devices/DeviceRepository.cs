using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.BusinessLogic.Utility.Exceptions;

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
        try
        {
            _context.Add(device);
            _context.SaveChanges();
        }
        catch (SqlException)
        {
            throw new DataAccessException("An error has occurred, please try again later.");
        }
        catch (DbUpdateException)
        {
            throw new DataAccessException("An error has occurred, please try again later.");
        }
    }

    public Device? GetById(Guid id)
    {
        try
        {
            return _context.Set<Device>().Find(id);
        }
        catch (SqlException)
        {
            throw new DataAccessException("An error has occurred, please try again later.");
        }
        catch (DbUpdateException)
        {
            throw new DataAccessException("An error has occurred, please try again later.");
        }
    }

    public List<Device> GetAll()
    {
        try
        {
            return _context.Set<Device>().ToList();
        }
        catch (SqlException)
        {
            throw new DataAccessException("An error has occurred, please try again later.");
        }
        catch (DbUpdateException)
        {
            throw new DataAccessException("An error has occurred, please try again later.");
        }
    }

    public DeviceType? GetDeviceTypeById(Guid id)
    {
        try
        {
            return _context.Set<DeviceType>().Find(id);
        }
        catch (SqlException)
        {
            throw new DataAccessException("An error has occurred, please try again later.");
        }
        catch (DbUpdateException)
        {
            throw new DataAccessException("An error has occurred, please try again later.");
        }
    }

    public List<DeviceType> GetDeviceTypes()
    {
        try
        {
            return _context.Set<DeviceType>().ToList();
        }
        catch (SqlException)
        {
            throw new DataAccessException("An error has occurred, please try again later.");
        }
        catch (DbUpdateException)
        {
            throw new DataAccessException("An error has occurred, please try again later.");
        }
    }
}
