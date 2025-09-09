using Clean.Application.Abstractions;
using Clean.Domain.Models;
using Dapper;

namespace Clean.Infrastructure.Data;

public class MemberContext : IMemberContext
{
    private readonly IAppDbContext _context;

    public MemberContext(IAppDbContext context)
    {
        _context = context;
    }
    
    public bool AddMember(Member member)
    {
        using (var conn = _context.GetConnection())
        {
            var sql = """
                      insert into members(fullname, phone, email)
                      values (@FullName, @Phone, @Email)
                      """;
            var isAdded = conn.Execute(sql, member);
            return isAdded == 1;
        }
    }

    public List<Member> GetMembers()
    {
        using (var conn = _context.GetConnection())
        {
            var sql = """
                      select 
                      id as Id,
                      fullname as FullName,
                      phone as Phone,
                      email as Email, 
                      joinedat as JoinedAt,
                      isactive as IsActive
                      from members;
                      """;
            var list = conn.Query<Member>(sql);
            return list.ToList();
        }
    }

    public Member GetMemberById(int id)
    {
        using (var conn = _context.GetConnection())
        {
            var sql = """
                      select 
                      id as Id,
                      fullname as FullName,
                      phone as Phone,
                      email as Email, 
                      joinedat as JoinedAt,
                      isactive as IsActive
                      from members
                      where id = @Id
                      """;
            var member = conn.QueryFirstOrDefault(sql, new { Id = id });
            return member;
        }
    }

    public bool UpdateMember(Member member)
    {
        using (var conn = _context.GetConnection())
        {
            var sql = """
                      update members
                      set 
                          fullname = @FullName,
                          phone = @Phone,
                          email = @Email,
                          joinedat = @JoinedAt,
                          isactive = @IsActive
                      where id = @Id
                      """;
            var isUpdated = conn.Execute(sql, member);
            return isUpdated == 1;
        }
    }

    public bool DeleteMember(int id)
    {
        using (var conn = _context.GetConnection())
        {
            var sql = """
                      delete from members
                      where id = @Id
                      """;
            var isDeleted = conn.Execute(sql);
            return isDeleted == 1;
        }
    }
}