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
}
