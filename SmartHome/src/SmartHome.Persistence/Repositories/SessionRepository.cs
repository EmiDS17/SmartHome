using Microsoft.EntityFrameworkCore;
using SmartHome.BusinessLogic.Sessions.Entities;
using SmartHome.BusinessLogic.Sessions.Repositories;

namespace SmartHome.Persistence.Repositories;

public class SessionRepository : ISessionRepository
{
    private readonly DbContext _context;

    public SessionRepository(DbContext context)
    {
        _context = context;
    }

    public Session? GetSessionByToken(string token)
    {
        return _context.Set<Session>()
            .Include(s => s.User)
            .Include(u => u.User.Role)
            .FirstOrDefault(s => s.Token == token);
    }

    public void AddSession(Session session)
    {
        _context.Add(session);
        _context.SaveChanges();
    }
}
