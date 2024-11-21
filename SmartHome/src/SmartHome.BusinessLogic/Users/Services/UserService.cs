using System.Security.Authentication;
using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.BusinessLogic.Sessions.DTOs;
using SmartHome.BusinessLogic.Sessions.Entities;
using SmartHome.BusinessLogic.Sessions.Repositories;
using SmartHome.BusinessLogic.Users.DTOs;
using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.BusinessLogic.Users.Repositories;
using SmartHome.BusinessLogic.Utility;
using SmartHome.BusinessLogic.Utility.Exceptions;

namespace SmartHome.BusinessLogic.Users.Services;

public sealed class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ISessionRepository _sessionRepository;
    private readonly IRoleRepository _roleRepository;

    public UserService(IUserRepository userRepository, ISessionRepository sessionRepository,
        IRoleRepository roleRepository)
    {
        _userRepository = userRepository;
        _sessionRepository = sessionRepository;
        _roleRepository = roleRepository;
    }

    public void RegisterAsHomeOwner(CreateUserArgs userArgs)
    {
        UserAlreadyExists(userArgs);

        var role = _roleRepository.GetRoleById(Role.HomeOwner);
        var user = new User(userArgs, role);

        _userRepository.AddUser(user);
    }

    public LoginResponse LogInAsHomeOwner(string email, string password)
    {
        var user = _userRepository
            .GetUserBy(u => u.Email == email
                            && u.Password == password);

        if (user is null)
        {
            throw new AuthenticationException("Invalid email or password");
        }

        var token = Guid.NewGuid().ToString();
        var roleName = user.Role.Name!;

        var session = new Session(token, user);
        _sessionRepository.AddSession(session);

        return new LoginResponse(token, roleName);
    }

    #region Admin Methods

    public void CreateAdminAccount(string token, CreateAdminOrCompOwnerArgs userArgs)
    {
        var hasPermission = LoggedUserHasPermission(token, Permit.CreateAdmin);
        if (!hasPermission)
        {
            throw new PermissionDeniedException("You do not have permission to register an admin user");
        }

        UserAlreadyExists(userArgs);

        var roleId = userArgs.ActAsHomeOwner ? Role.AdminAndHomeOwner : Role.Admin;
        var role = _roleRepository.GetRoleById(roleId);
        var newUser = new User(userArgs, role);
        _userRepository.AddUser(newUser);
    }

    public void DeleteAdminAccount(string token, string email)
    {
        var hasPermission = LoggedUserHasPermission(token, Permit.DeleteAdmin);
        if (!hasPermission)
        {
            throw new PermissionDeniedException("You do not have permission to delete an admin account");
        }

        var user = _userRepository.GetUserBy(u => u.Email == email);
        if (user is null)
        {
            throw new ArgumentException("User not found");
        }

        var session = _sessionRepository.GetSessionByToken(token);
        if (session!.User.Id == user.Id)
        {
            throw new ArgumentException("You cannot delete your own account");
        }

        if (user.RoleId == Role.AdminAndHomeOwner)
        {
            throw new ArgumentException("Admins with HomeOwner features cannot be deleted");
        }

        if (user.RoleId != Role.Admin)
        {
            throw new ArgumentException("This user is not an admin");
        }

        _userRepository.DeleteUser(user);
    }

    public void CreateCompanyOwnerAccount(string token, CreateAdminOrCompOwnerArgs userArgs)
    {
        var hasPermission = LoggedUserHasPermission(token, Permit.CreateCompanyOwner);
        if (!hasPermission)
        {
            throw new PermissionDeniedException("You do not have permission to register a company owner");
        }

        UserAlreadyExists(userArgs);

        var roleId = userArgs.ActAsHomeOwner ? Role.CompanyAndHomeOwner : Role.CompanyOwner;
        var role = _roleRepository.GetRoleById(roleId);
        var newUser = new User(userArgs, role) { IsIncomplete = true };

        _userRepository.AddUser(newUser);
    }

    public PaginatedResult<UserListingDto> GetPaginatedAccounts(string token, PaginatedAccountsArgs args)
    {
        var hasPermission = LoggedUserHasPermission(token, Permit.ViewAllAccounts);
        if (!hasPermission)
        {
            throw new PermissionDeniedException("You do not have permission to view all accounts");
        }

        var totalRecords = GetTotalRecords(args);

        var filteredPaginatedUsers = GetFilteredPaginatedUsers(args);

        var parsedAccounts = filteredPaginatedUsers
            .Select(u => new UserListingDto(u)).ToList();

        var totalPages = (int)Math.Ceiling((double)totalRecords / args.PageSize);

        return new PaginatedResult<UserListingDto>
        {
            Records = parsedAccounts,
            TotalRecords = totalRecords,
            PageNumber = args.PageNumber,
            PageSize = args.PageSize,
            TotalPages = totalPages
        };
    }

    public List<NotificationDTO> GetNotifications(string token, NotificationFilterParams filterParams)
    {
        var session = _sessionRepository.GetSessionByToken(token);
        if (session is null)
        {
            throw new AuthenticationException("Invalid session or token.");
        }

        var user = session.User;

        var notifications = GetFilteredNotifications(filterParams);

        return notifications.Select(n => new NotificationDTO(n)).ToList();
    }

    public void MarkNotificationAsRead(string token, string notificationId)
    {
        var session = _sessionRepository.GetSessionByToken(token);
        if (session is null)
        {
            throw new AuthenticationException("Invalid session or token.");
        }

        var user = session.User;

        var notification = user.Notifications.FirstOrDefault(n => n.Id == Guid.Parse(notificationId));
        if (notification is null)
        {
            throw new ArgumentException("Notification not found");
        }

        notification.IsRead = true;
        _userRepository.UpdateUser(user);
    }

    #endregion

    #region auxiliary methods

    private int GetTotalRecords(PaginatedAccountsArgs args)
    {
        return _userRepository.GetFilteredUsersCount(u => (args.Role == null || u.Role.Name!.Contains(args.Role))
                                                          && (args.FullName == null ||
                                                              u.FullName.Contains(args.FullName)));
    }

    private List<User> GetFilteredPaginatedUsers(PaginatedAccountsArgs args)
    {
        return _userRepository.GetFilteredPaginatedUsers(args.PageNumber, args.PageSize,
            u => (args.Role == null || u.Role.Name!.Contains(args.Role))
                 && (args.FullName == null || u.FullName.Contains(args.FullName)));
    }

    private List<Notification> GetFilteredNotifications(NotificationFilterParams args)
    {
        return _userRepository.GetNotificationsForUser(n => (args.IsRead == null || n.IsRead == args.IsRead)
                                                            && (args.CreationTime == null ||
                                                                n.CreateAt.ToString().Contains(args.CreationTime))
                                                            && (args.DeviceType == null ||
                                                                n.Device.DeviceType.Equals(args.DeviceType)));
    }

    private bool LoggedUserHasPermission(string token, Guid permitId)
    {
        var session = _sessionRepository.GetSessionByToken(token);
        if (session is null)
        {
            throw new AuthenticationException("Invalid session or token.");
        }

        var loggedUser = session.User;
        return loggedUser.Role.HasPermission(permitId);
    }

    private void UserAlreadyExists(CreateUserArgs userArgs)
    {
        if (_userRepository.Exists(u => u.Email == userArgs.Email))
        {
            throw new ArgumentException("A user with this email already exists");
        }
    }

    #endregion
}
