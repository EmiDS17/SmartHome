using SmartHome.BusinessLogic.Users.DTOs;
using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Users.Services;

public interface IUserService
{
    public void RegisterAsHomeOwner(CreateUserArgs userArgs);
}
