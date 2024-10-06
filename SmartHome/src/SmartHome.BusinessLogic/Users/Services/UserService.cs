using SmartHome.BusinessLogic.Sessions;
using SmartHome.BusinessLogic.Users.DTOs;
using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.BusinessLogic.Users.Repositories;
using SmartHome.BusinessLogic.Utility;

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

    public string LogInAsHomeOwner(string email, string password)
    {
        var user = _userRepository
            .GetUserBy(u => u.Email == email
                            && u.Password == password);

        if (user is null)
        {
            throw new UnauthorizedAccessException("Invalid email or password");
        }

        var token = Guid.NewGuid().ToString();
        var session = new Session(token, user);
        _sessionRepository.AddSession(session);

        return token;
    }

    #region Admin Methods

    public void CreateAnAdminAccount(string token, User user)
    {
        var hasPermission = LoggedUserHasPermission(token, Permit.CreateAdmin);
        if (!hasPermission)
        {
            throw new UnauthorizedAccessException("You do not have permission to register an admin user");
        }

        UserAlreadyExists(user);

        // ToDo: Use the role repository to get the admin role and assign it to the user (needs DTO instead of User)
        AddAdminPermissions(user);
        _userRepository.AddUser(user);
    }

    public void CreateACompanyOwnerAccount(string token, User user)
    {
        var hasPermission = LoggedUserHasPermission(token, Permit.CreateCompanyOwner);
        if (!hasPermission)
        {
            throw new UnauthorizedAccessException("You do not have permission to register a company owner");
        }

        UserAlreadyExists(user);
        user.IsIncomplete = true;

        // ToDo: Use the role repository to get the company owner role and assign it to the user (needs DTO instead of User)

        _userRepository.AddUser(user);
    }

    public PaginatedResult<UserListingDto> GetPaginatedAccounts(string token, int pageNumber, int pageSize,
        string? role = null,
        string? fullName = null)
    {
        var accounts = GetAllAccounts(token).AsQueryable();

        accounts = FilterByRole(role, accounts);

        accounts = FilterByFullName(fullName, accounts);

        var totalRecords = accounts.Count();

        var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

        var paginatedAccounts = accounts
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new UserListingDto(u))
            .ToList();

        return new PaginatedResult<UserListingDto>
        {
            Records = paginatedAccounts,
            TotalRecords = paginatedAccounts.Count,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalPages = totalPages
        };
    }

    #endregion

    #region auxiliary methods

    private bool LoggedUserHasPermission(string token, Guid permitId)
    {
        var session = _sessionRepository.GetSessionByToken(token);
        if (session is null)
        {
            throw new UnauthorizedAccessException("Invalid session or token.");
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

    private void UserAlreadyExists(User user)
    {
        if (_userRepository.Exists(u => u.Email == user.Email))
        {
            throw new ArgumentException("A user with this email already exists");
        }
    }

    private static void AddAdminPermissions(User user)
    {
        // ToDo: Delete this method and use a more dynamic way to add permissions
        user.Role.AddPermission(new Permit { Id = Permit.CreateAdmin, Name = "CreateAdmin" });
        user.Role.AddPermission(new Permit { Id = Permit.CreateCompanyOwner, Name = "CreateCompanyOwner" });
    }

    private List<User> GetAllAccounts(string token)
    {
        var hasPermission = LoggedUserHasPermission(token, Permit.ViewAllAccounts);
        if (!hasPermission)
        {
            throw new UnauthorizedAccessException("You do not have permission to view all accounts");
        }

        return _userRepository.GetAllUsers();
    }

    private static IQueryable<User> FilterByFullName(string? fullName, IQueryable<User> accounts)
    {
        if (!string.IsNullOrEmpty(fullName))
        {
            accounts = accounts
                .Where(u => u.FullName.Equals(fullName));
        }

        return accounts;
    }

    private static IQueryable<User> FilterByRole(string? role, IQueryable<User> accounts)
    {
        if (!string.IsNullOrEmpty(role))
        {
            accounts = accounts
                .Where(u => u.Role.ToString().Equals(role));
        }

        return accounts;
    }

    #endregion
}
