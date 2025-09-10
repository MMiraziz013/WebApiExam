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
                      from members order by id;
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
            var member = conn.QueryFirstOrDefault<Member>(sql, new { Id = id });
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
            var isDeleted = conn.Execute(sql, new {Id = id});
            return isDeleted == 1;
        }
    }

    public List<MemberDto> SearchMember(MemberSearchDto memberSearchDto)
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
                      where fullname like @FullName and email like @Email and phone like @Phone
                      order by id
                      """;
            string FullNamE = $"%{memberSearchDto.FullName}%";
            string emaiL = $"%{memberSearchDto.Email}%";
            string phonE = $"%{memberSearchDto.Phone}%";
            var list = conn.Query<MemberDto>(sql, new {FullName = FullNamE, Email = emaiL, Phone = phonE});
            return list.ToList();
        }
    }

    // 
    public PaginatedListDto<MemberDto> GetPaginated(PaginatedDto paginatedDto)
    {
        using (var conn = _context.GetConnection())
        {
            int offset = (paginatedDto.PageNumber - 1) * paginatedDto.PageLimit;

            // query for paginated members
            var sql = """
                          select
                              id as Id,
                              fullname as FullName,
                              phone as Phone,
                              email as Email,
                              joinedat as JoinedAt,
                              isactive as IsActive
                          from members
                          order by id
                          offset @Offset limit @Limit
                      """;

            var members = conn.Query<MemberDto>(sql, new { Offset = offset, Limit = paginatedDto.PageLimit }).ToList();
            int fromPage = offset + 1;
            int toPage = offset + paginatedDto.PageLimit;
            // query for total count
            var countSql = "select count(*) from members";
            var totalCount = conn.ExecuteScalar<int>(countSql);

            return new PaginatedListDto<MemberDto>
            {
                Items = members,
                TotalRecords = totalCount,
                // Records = $"{fromPage}-{toPage}",
                Pages = $"{paginatedDto.PageNumber} of {Math.Ceiling((double)totalCount / paginatedDto.PageLimit)}"
            };
        }
    }
}