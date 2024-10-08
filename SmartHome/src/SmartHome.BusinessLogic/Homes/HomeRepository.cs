using Microsoft.EntityFrameworkCore;
using SmartHome.BusinessLogic.Homes.Entities;

namespace SmartHome.BusinessLogic.Homes;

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

    Home? IHomeRepository.GetById(Guid homeGuid)
    {
        return GetById(homeGuid);
    }

    public Home? GetById(Guid homeGuid)
    {
        return _context.Set<Home>()
            .Include(h => h.Members)
            .Include(h => h.AssociatedDevices)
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

    void IHomeRepository.Update(Home home)
    {
        Update(home);
    }

    public void Update(Home home)
    {
        _context.Update(home);

        _context.SaveChanges();
    }
}
