using Clean.Application.Abstractions;
using Clean.Domain.Models;

namespace Clean.Application.Services;

public class SessionService : ISessionService
{
    private readonly ISessionContext _context;

    public SessionService(ISessionContext context)
    {
        _context = context;
    }

    public bool AddSession(Session session)
    {
        return _context.AddSession(session);
    }

    public List<Session> GetSessions()
    {
        return _context.GetSessions();
    }

    public Session GetSessionById(int id)
    {
        return _context.GetSessionById(id);
    }

    public bool UpdateSession(Session session)
    {
        return _context.UpdateSession(session);
    }

    public bool DeleteSession(int id)
    {
        return _context.DeleteSession(id);
    }

    public List<Session> FilterSessions(Session session)
    {
        return _context.GetFilteredSessions(session);
    }
}