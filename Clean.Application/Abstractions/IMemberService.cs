using Clean.Domain.Models;

namespace Clean.Application.Abstractions;

public interface IMemberService
{

    bool Add(Member member);
    List<Member> GetAll();

    Member GetById(int id);

    bool Update(Member member);

    bool Delete(int id);
}