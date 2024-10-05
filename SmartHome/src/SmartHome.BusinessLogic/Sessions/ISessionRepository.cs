namespace SmartHome.BusinessLogic.Sessions;

public interface ISessionRepository
{
    public Session? GetSessionByToken(string token);
}
