using Clean.Domain.Models;

namespace Clean.Application.Abstractions;

public interface ISessionContext
{
    bool AddSession(Session session);
    
    List<Session> GetSessions();

    Session GetSessionById(int id);

    bool UpdateSession(Session session);

    bool DeleteSession(int id);

    List<Session> GetFilteredSessions(Session session);
}