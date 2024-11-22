using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.BusinessLogic.Users.Repositories;

namespace SmartHome.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly DbContext _context;

    public UserRepository(DbContext context)
    {
        _context = context;
    }

    public void AddUser(User user)
    {
        _context.Add(user);
        _context.SaveChanges();
    }

    public bool Exists(Expression<Func<User, bool>> predicate)
    {
        return _context.Set<User>().Any(predicate);
    }

    public User? GetUserBy(Expression<Func<User, bool>> predicate)
    {
        return _context.Set<User>().FirstOrDefault(predicate);
    }

    public void UpdateUser(User user)
    {
        _context.Update(user);
        _context.SaveChanges();
    }

    public List<User> GetAllUsers()
    {
        return _context.Set<User>()
            .Include(u => u.Role)
            .ToList();
    }

    public List<User> GetFilteredPaginatedUsers(int page, int pageSize, Expression<Func<User, bool>> predicate)
    {
        return _context.Set<User>()
            .Where(predicate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();
    }

    public int GetFilteredUsersCount(Expression<Func<User, bool>> predicate)
    {
        return _context.Set<User>()
            .Count(predicate);
    }

    public List<Notification> GetNotificationsForUser(Expression<Func<Notification, bool>> predicate)
    {
        return _context.Set<Notification>()
            .Where(predicate)
            .ToList();
    }

    public User? GetById(Guid id)
    {
        return _context.Set<User>()
            .Include(u => u.Role)
            .FirstOrDefault(u => u.Id == id);
    }

    public void DeleteUser(User user)
    {
        _context.Remove(user);
        _context.SaveChanges();
    }

    public void AddNotification(Notification notification)
    {
        _context.Add(notification);
        _context.SaveChanges();
    }
}
