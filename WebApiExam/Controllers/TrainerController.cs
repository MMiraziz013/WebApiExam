using Clean.Application.Abstractions;
using Clean.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace WebApiExam.Controllers;

[ApiController]
[Route("[controller]")]
public class TrainerController : Controller
{
    private readonly ITrainerService _trainerService;

    public TrainerController(ITrainerService trainerService)
    {
        _trainerService = trainerService;
    }

    [HttpPost(Name = "AddTrainer")]
    public IActionResult AddTrainer(Trainer trainer)
    {
        return Ok(_trainerService.AddTrainer(trainer));
    }
    
    // GET
    [HttpGet(Name = "GetTrainers")]
    public IActionResult GetTrainers()
    {
        return Ok(_trainerService.GetTrainers());
    }

    [HttpGet("{id}")]
    public IActionResult GetTrainerById(int id)
    {
        return Ok(_trainerService.GetTrainerById(id));
    }

    [HttpPut(Name = "UpdateTrainers")]
    public IActionResult UpdateTrainers(Trainer trainer)
    {
        return Ok(_trainerService.UpdateTrainer(trainer));
    }

    [HttpDelete(Name = "DeleteTrainers")]
    public IActionResult DeleteTrainers(int id)
    {
        return Ok(_trainerService.DeleteTrainer(id));
    }
}