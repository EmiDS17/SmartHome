using Microsoft.EntityFrameworkCore;

namespace SmartHome.BusinessLogic.Sessions;

public class SessionRepository : ISessionRepository
{
    private readonly DbContext _context;

    public SessionRepository(DbContext context)
    {
        _context = context;
    }

    public Session? GetSessionByToken(string token)
    {
        throw new NotImplementedException();
    }

    public void AddSession(Session session)
    {
        _context.Add(session);
        _context.SaveChanges();
    }
}
