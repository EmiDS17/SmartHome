using Microsoft.EntityFrameworkCore;
using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.BusinessLogic.Users.Repositories;

namespace SmartHome.Persistence.Repositories;

public class RoleRepository : IRoleRepository
{
    private readonly DbContext _context;

    public RoleRepository(DbContext context)
    {
        _context = context;
    }

    public Role GetRoleById(Guid id)
    {
        return _context.Set<Role>().FirstOrDefault(r => r.Id == id)!;
    }
}
