using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.BusinessLogic.Users.Repositories;

namespace SmartHome.BusinessLogic.Users.Services;

public sealed class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public void RegisterAsHomeOwner(User user)
    {
        if (_userRepository.Exists(u => u.Email == user.Email))
        {
            throw new ArgumentException("A user with this email already exists");
        }
    }
}
