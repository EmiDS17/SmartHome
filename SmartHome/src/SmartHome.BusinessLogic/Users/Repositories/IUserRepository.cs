using System.Linq.Expressions;
using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Users.Repositories;

public interface IUserRepository
{
    public void AddUser(User user);
    public bool Exists(Expression<Func<User, bool>> predicate);
    public User? GetUserBy(Expression<Func<User, bool>> predicate);
    void UpdateUser(User user);
    public List<User> GetAllUsers();
    public List<User> GetFilteredPaginatedUsers(int page, int pageSize, Expression<Func<User, bool>> predicate);
    public int GetFilteredUsersCount(Expression<Func<User, bool>> predicate);
    public User? GetById(Guid id);
    public void DeleteUser(User user);

    public void AddNotification(Notification notification);

    public List<Notification> GetNotificationsForUser(Expression<Func<Notification, bool>> predicate);
}
