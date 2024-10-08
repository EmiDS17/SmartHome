using Microsoft.EntityFrameworkCore;

namespace SmartHome.BusinessLogic.Homes.Entities;

public class HomeRepository : IHomeRepository
{
    private readonly DbContext _context;

    public HomeRepository(DbContext context)
    {
        _context = context;
    }

    public void Add(Home home)
    {
        throw new NotImplementedException();
    }

    public Home GetById(Guid homeGuid)
    {
        throw new NotImplementedException();
    }

    public bool Exists(Guid homeGuid)
    {
        throw new NotImplementedException();
    }

    public void Delete(Guid home)
    {
        throw new NotImplementedException();
    }

    public void Update(Home home)
    {
        throw new NotImplementedException();
    }
}
