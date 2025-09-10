using Clean.Application.Abstractions;
using Clean.Domain.Models;
using Dapper;

namespace Clean.Infrastructure.Data;

public class TrainerContext : ITrainerContext
{
    private readonly IAppDbContext _context;

    public TrainerContext(IAppDbContext context)
    {
        _context = context;
    }
    public bool AddTrainer(Trainer trainer)
    {
        using (var conn = _context.GetConnection())
        {
            var sql = """
                      insert into trainers(fullname, specialization, rateperhour)
                      values (@FullName, @Specialization, @RatePerHour)
                      """;
            var isAdded = conn.Execute(sql, trainer);
            return isAdded == 1;
        }
    }

    public List<Trainer> GetTrainers()
    {
        using (var conn = _context.GetConnection())
        {
            var sql = """
                      select 
                      id as Id,
                      fullname as FullName,
                      specialization as Specialization,
                      rateperhour as RatePerHour
                      from trainers order by id;
                      """;
            var list = conn.Query<Trainer>(sql);
            return list.ToList();
        }
    }

    public Trainer GetTrainerById(int id)
    {
        using (var conn = _context.GetConnection())
        {
            var sql = """
                      select 
                      id as Id,
                      fullname as FullName,
                      specialization as Specialization,
                      rateperhour as RatePerHour
                      from trainers
                      where id = @Id
                      """;
            var trainer = conn.QueryFirstOrDefault<Trainer>(sql, new { Id = id });
            return trainer;
        }
    }

    public bool UpdateTrainer(Trainer trainer)
    {
        using (var conn = _context.GetConnection())
        {
            var sql = """
                      update trainers
                      set
                      fullname = @FullName,
                      specialization = @Specialization,
                      rateperhour = @RatePerHour
                      where id = @Id
                      """;
            var isUpdated = conn.Execute(sql, trainer);
            return isUpdated == 1;
        }
    }

    public bool DeleteTrainer(int id)
    {
        using (var conn = _context.GetConnection())
        {
            var sql = """
                      delete from trainers
                      where id = @Id
                      """;
            var isDeleted = conn.Execute(sql, new {Id = id});
            return isDeleted == 1;
        }
    }
}