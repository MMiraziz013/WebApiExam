using Clean.Domain.Models;

namespace Clean.Application.Abstractions;

public interface ISessionService
{
    bool AddSession(Session session);
    
    List<Session> GetSessions();

    Session GetSessionById(int id);

    bool UpdateSession(Session session);

    bool DeleteSession(int id);
    
    List<Session> FilterSessions(Session session);
}