using SmartHome.BusinessLogic.Sessions.Entities;

namespace SmartHome.BusinessLogic.Sessions.Repositories;

public interface ISessionRepository
{
    public Session? GetSessionByToken(string token);
    public void AddSession(Session session);
}
