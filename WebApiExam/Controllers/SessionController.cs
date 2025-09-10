using Clean.Application.Abstractions;
using Clean.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace WebApiExam.Controllers;

[ApiController]
[Route("[controller]")]
public class SessionController : Controller
{
    private readonly ISessionService _sessionService;

    public SessionController(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpGet(Name = "GetSessions")]
    public IActionResult GetSessions()
    {
        return Ok(_sessionService.GetSessions());
    }

    [HttpPost(Name = "GetFilteredSessions")]
    public IActionResult GetFilteredSessions([FromBody] Session session)
    {
        return Ok(_sessionService.FilterSessions(session));
    }

}