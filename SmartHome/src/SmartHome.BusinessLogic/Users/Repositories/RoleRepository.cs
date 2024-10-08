using Microsoft.EntityFrameworkCore;
using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Users.Repositories;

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
