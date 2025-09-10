using Clean.Domain.Models;

namespace Clean.Application.Abstractions;

public interface IMemberContext
{
    bool AddMember(Member member);

    List<Member> GetMembers();

    Member GetMemberById(int id);

    bool UpdateMember(Member member);

    bool DeleteMember(int id);

    List<MemberDto> SearchMember(MemberSearchDto memberSearchDto);

    PaginatedListDto<MemberDto> GetPaginated(PaginatedDto paginatedDto);
}