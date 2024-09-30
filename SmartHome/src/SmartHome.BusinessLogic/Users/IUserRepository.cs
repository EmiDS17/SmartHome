using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Users;

public interface IUserRepository
{
    void Add(User user);
    User GetById(Guid userGuid);
    bool Exists(Guid userGuid);
    void Delete(Guid userGuid);
    void Update(User userGuid);
}
