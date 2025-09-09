using System.Text;
using Clean.Application.Abstractions;
using Clean.Domain.Models;
using Dapper;

namespace Clean.Infrastructure.Data;

public class SessionContext : ISessionContext
{
    private readonly IAppDbContext _context;

    public SessionContext(IAppDbContext context)
    {
        _context = context;
    }


    public bool AddSession(Session session)
    {
        throw new NotImplementedException();
    }

    public List<Session> GetSessions()
    {
        throw new NotImplementedException();
    }
    

    public Session GetSessionById(int id)
    {
        throw new NotImplementedException();
    }

    public bool UpdateSession(Session session)
    {
        throw new NotImplementedException();
    }

    public bool DeleteSession(int id)
    {
        throw new NotImplementedException();
    }

    public List<Session> GetFilteredSessions(Session session)
    {
        using (var conn = _context.GetConnection())
        {
            var sql = new StringBuilder();
            sql.Append("select ");
            var filter = new StringBuilder();
            filter.Append("from sessions where ");
            if (session.Id != 0)
            {
                sql.Append("id as Id");
            }

            if (session.Duration != 0)
            {
                // if (sql.Length > 7)
                // {
                //     sql.Append(", durationmin as Duration");
                // }
                // else
                // {
                //     sql.Append("durationmin as Duration");
                // }

                if (filter.Length > 20)
                {
                    filter.Append("and durationmin = @Duration");
                }
                else
                {
                    filter.Append("durationmin = @Duration");
                }
            }

            if (session.TrainerId != 0)
            {
                // if (sql.Length > 7)
                // {
                //     sql.Append(", trainerid as TrainerId");
                // }
                // else
                // {
                //     sql.Append("trainerid as TrainerId");
                // }
                
                if (filter.Length > 20)
                {
                    filter.Append("and trainerid = @TrainerId");
                }
                else
                {
                    filter.Append("trainerid = @TrainerId");
                }
            }

            if (session.StartAt.ToString() != null)
            {
                // if (sql.Length > 7)
                // {
                //     sql.Append(", startat as StartAt");
                // }
                // else
                // {
                //     sql.Append("startat as StartAt");
                // }
                //
                if (filter.Length > 20)
                {
                    filter.Append("and startat = @StartAt");
                }
                else
                {
                    filter.Append("startat = @StartAt");
                }
            }

            if (session.Price != 0)
            {
                // if (sql.Length > 7)
                // {
                //     sql.Append(", price as Price");
                // }
                // else
                // {
                //     sql.Append("price as Price");
                // }
                
                if (filter.Length > 20)
                {
                    filter.Append("and price = @Price");
                }
                else
                {
                    filter.Append("price = @Price");
                }
            }

            if (sql.Length == 7)
            {
                sql.Append(
                    """
                    s.id as Id, 
                    s.memberid as MemberId, 
                    s.trainerid as TrainerId, 
                    s.startat as StartAt, 
                    s.durationmin as Duration, 
                    s.price as Price from sessions s
                    
                    """);
            }

            if (filter.Length == 20)
            {
                filter.Append("memberid in (select memberid from members where isactive = true)");
                sql.Append(" ");
                sql.Append(filter);
                var list = conn.Query<Session>(sql.ToString(), session);
                return list.ToList();
            }
            else
            {
                filter.Append(" and memberid in (select memberid from members where isactive = true)");
                sql.Append(" ");
                sql.Append(filter);
                var list1 = conn.Query<Session>(sql.ToString(), session);
                return list1.ToList();
            }
        }
    }
}