using SmartHome.BusinessLogic.Sessions;
using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.BusinessLogic.Users.Repositories;

namespace SmartHome.BusinessLogic.Users.Services;

public sealed class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ISessionRepository _sessionRepository;

    public UserService(IUserRepository userRepository, ISessionRepository sessionRepository)
    {
        _userRepository = userRepository;
        _sessionRepository = sessionRepository;
    }

    public void RegisterAsHomeOwner(User user)
    {
        if (_userRepository.Exists(u => u.Email == user.Email))
        {
            throw new ArgumentException("A user with this email already exists");
        }

        _userRepository.AddUser(user);
    }

    public void CreateAnAdminAccount(string token, User user)
    {
        if (_userRepository.Exists(u => u.Email == user.Email))
        {
            throw new ArgumentException("A user with this email already exists");
        }

        var loggedUser = _sessionRepository.GetSessionByToken(token).User;
        var hasPermission = loggedUser.Role.HasPermission(Permit.CreateAdmin);
        if (!hasPermission)
        {
            throw new UnauthorizedAccessException("You do not have permission to register an admin user");
        }

        user.Role.AddPermission(Permit.CreateAdmin);
        _userRepository.AddUser(user);
    }

    public void CreateACompanyOwnerAccount(string token, User user)
    {
        if (_userRepository.Exists(u => u.Email == user.Email))
        {
            throw new ArgumentException("A user with this email already exists");
        }

        var loggedUser = _sessionRepository.GetSessionByToken(token).User;
        var hasPermission = loggedUser.Role.HasPermission(Permit.CreateCompanyOwner);
        if (!hasPermission)
        {
            throw new UnauthorizedAccessException("You do not have permission to register a company owner");
        }
    }
}
