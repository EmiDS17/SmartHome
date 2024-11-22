using Microsoft.EntityFrameworkCore;
using SmartHome.BusinessLogic.Homes.Entities;
using SmartHome.BusinessLogic.Homes.Repositories;

namespace SmartHome.Persistence.Repositories;

public class HomeRepository : IHomeRepository
{
    private readonly DbContext _context;

    public HomeRepository(DbContext context)
    {
        _context = context;
    }

    public void Add(Home home)
    {
        _context.Add(home);

        _context.SaveChanges();
    }

    public void AddAssociatedDevice(AssociatedDevice associatedDevice)
    {
        _context.Add(associatedDevice);

        _context.SaveChanges();
    }

    public Home? GetById(Guid homeGuid)
    {
        return _context.Set<Home>()
            .FirstOrDefault(h => h.Id == homeGuid);
    }

    public bool Exists(Guid homeGuid)
    {
        return _context.Set<Home>()
            .Any(h => h.Id == homeGuid);
    }

    public void Delete(Guid homeGuid)
    {
        var home = _context.Set<Home>().FirstOrDefault(h => h.Id == homeGuid);
        _context.Remove(home!);
        _context.SaveChanges();
    }

    public void Update(Home home)
    {
        _context.Update(home);

        _context.SaveChanges();
    }

    public HomePermit? GetHomePermitById(Guid permitGuid)
    {
        var permit = _context.Set<HomePermit>().FirstOrDefault(hp => hp.Id == permitGuid);
        return permit;
    }

    public Home? GetHomeByHardware(Guid hardwareId)
    {
        var home = _context
            .Set<Home>()
            .FirstOrDefault(h => h.AssociatedDevices.Any(d => d.HardwareId == hardwareId));
        return home;
    }

    public void UpdateAssociatedDevice(AssociatedDevice associatedDevice)
    {
        _context.Update(associatedDevice);

        _context.SaveChanges();
    }
}
