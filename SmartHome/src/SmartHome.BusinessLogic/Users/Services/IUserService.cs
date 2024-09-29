using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Users.Services;

public interface IUserService
{
    public void RegisterAsHomeOwner(User user);
}
