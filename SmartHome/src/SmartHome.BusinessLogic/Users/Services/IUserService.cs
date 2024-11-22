using SmartHome.BusinessLogic.Sessions.DTOs;
using SmartHome.BusinessLogic.Users.DTOs;
using SmartHome.BusinessLogic.Utility;

namespace SmartHome.BusinessLogic.Users.Services;

public interface IUserService
{
    public void RegisterAsHomeOwner(CreateUserArgs userArgs);
    public LoginResponse LogInAsHomeOwner(string email, string password);
    public void CreateAdminAccount(string token, CreateAdminOrCompOwnerArgs userArgs);
    public void DeleteAdminAccount(string token, string email);
    public void CreateCompanyOwnerAccount(string token, CreateAdminOrCompOwnerArgs userArgs);
    public List<NotificationDTO> GetNotifications(string token, NotificationFilterParams filterParams);
    public PaginatedResult<UserListingDto> GetPaginatedAccounts(string token, PaginatedAccountsArgs args);

    public void MarkNotificationAsRead(string token, string notificationId);
}
