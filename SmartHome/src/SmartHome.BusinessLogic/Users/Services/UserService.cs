using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.BusinessLogic.Users.Repositories;

namespace SmartHome.BusinessLogic.Users.Services;

public class UserService(IUserRepository userRepository) : IUserService
{
    public void RegisterAsHomeOwner(User user)
    {
        userRepository.AddUser(user);
    }
}
