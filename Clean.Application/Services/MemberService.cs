using Clean.Application.Abstractions;
using Clean.Domain.Models;

namespace Clean.Application.Services;

public class MemberService : IMemberService
{
    private readonly IMemberContext _context;

    public MemberService(IMemberContext context)
    {
        _context = context;
    }


    public bool Add(Member member)
    {
        return _context.AddMember(member);
    }

    public List<Member> GetAll()
    {
        return _context.GetMembers();
    }

    public Member GetById(int id)
    {
        return _context.GetMemberById(id);
    }

    public bool Update(Member member)
    {
        return _context.UpdateMember(member);
    }

    public bool Delete(int id)
    {
        return _context.DeleteMember(id);
    }

    public List<MemberDto> SearchMember(MemberSearchDto memberSearchDto)
    {
        return _context.SearchMember(memberSearchDto);
    }

    public PaginatedListDto<MemberDto> GetMembersPaginated(PaginatedDto paginatedDto)
    {
        return _context.GetPaginated(paginatedDto);
    }
}