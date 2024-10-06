using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Users.Repositories;

public interface IRoleRepository
{
    public Role GetRoleById(Guid id);
}
