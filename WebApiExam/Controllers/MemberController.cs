using Clean.Application.Abstractions;
using Clean.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;

namespace WebApiExam.Controllers;

[ApiController]
[Route("[controller]")]
public class MemberController : Controller
{
    private readonly IMemberService _memberService;

    public MemberController(IMemberService memberService)
    {
        _memberService = memberService;
    }

    [HttpPost(Name = "AddMember")]
    public IActionResult AddMember(Member member)
    {
        return Ok(_memberService.Add(member));
    }
    

    // GET
    [HttpGet(Name = "GetMembers")]
    public IActionResult GetMembers()
    {
        return Ok(_memberService.GetAll());
    }
    
    // GET
    [HttpGet("{id}")]
    public IActionResult GetMember(int id)
    {
         return Ok(_memberService.GetById(id));
    }
    
    [HttpPut( Name = "UpdateMember")]
    public IActionResult UpdateMember(Member member)
    {
        return Ok(_memberService.Update(member));
    }

    [HttpDelete(Name = "Delete")]
    public IActionResult DeleteMember(int id)
    {
        return Ok(_memberService.Delete(id));
    }

    
    // TODO: Check the function of search method
    // GET: api/Member/search
    [HttpGet("search")]
    public IActionResult SearchMember([FromQuery] MemberSearchDto memberSearchDto)
    {
        return Ok(_memberService.SearchMember(memberSearchDto));
    }

    [HttpGet("paginated")]
    public IActionResult GetAllPaginated([FromQuery] PaginatedDto paginatedListDto)
    {
        return Ok(_memberService.GetMembersPaginated(paginatedListDto));
    }
}
