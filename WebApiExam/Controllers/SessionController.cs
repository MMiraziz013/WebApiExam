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

    [HttpPost(Name = "GetFilteredSessions")]
    public IActionResult GetFilteredSessions(Session session)
    {
        return Ok(_sessionService.FilterSessions(session));
    }

}