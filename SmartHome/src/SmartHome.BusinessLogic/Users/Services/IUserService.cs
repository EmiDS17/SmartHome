using SmartHome.BusinessLogic.Users.DTOs;

namespace SmartHome.BusinessLogic.Users.Services;

public interface IUserService
{
    public void RegisterAsHomeOwner(CreateUserArgs userArgs);
}
