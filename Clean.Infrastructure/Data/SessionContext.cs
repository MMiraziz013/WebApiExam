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
        using (var conn = _context.GetConnection())
        {
            var sql =
                """
                select 
                    id as Id,
                    memberid as MemberId, 
                    trainerid as TrainerId, 
                    startat as StartAt, 
                    durationmin as Duration, 
                    price as Price 
                from sessions order by id
                """;
            var list = conn.Query<Session>(sql);
            return list.ToList();
        }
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

    public List<Session> GetFilteredSessions(Session filter)
    {
        using (var conn = _context.GetConnection())
        {
            var sql = new StringBuilder(@"
            select 
                s.id as Id,
                s.memberid as MemberId,
                s.trainerid as TrainerId,
                s.startat as StartAt,
                s.durationmin as Duration,
                s.price as Price
            from sessions s
            where 1=1
              and s.memberid in (select m.id from members m where m.isactive = true)
        ");

            var parameters = new DynamicParameters();

            if (filter.Id != 0)
            {
                sql.Append(" and s.id = @Id");
                parameters.Add("@Id", filter.Id);
            }

            if (filter.Duration != 0)
            {
                sql.Append(" and s.durationmin = @Duration");
                parameters.Add("@Duration", filter.Duration);
            }
    
            if (filter.TrainerId != 0)
            {
                sql.Append(" and s.trainerid = @TrainerId");
                parameters.Add("@TrainerId", filter.TrainerId);
            }

            if (filter.StartAt.HasValue)
            {
                sql.Append(" and s.startat = @StartAt");
                parameters.Add("@StartAt", filter.StartAt.Value);
            }

            if (filter.Price != 0)
            {
                sql.Append(" and s.price = @Price");
                parameters.Add("@Price", filter.Price);
            }

            var list = conn.Query<Session>(sql.ToString(), parameters);
            return list.ToList();
        }
    }
}