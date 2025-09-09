using Clean.Application.Abstractions;
using Clean.Domain.Models;

namespace Clean.Application.Services;

public class TrainerService : ITrainerService
{
    private readonly ITrainerContext _context;

    public TrainerService(ITrainerContext context)
    {
        _context = context;
    }

    public bool AddTrainer(Trainer trainer)
    {
        return _context.AddTrainer(trainer);
    }

    public List<Trainer> GetTrainers()
    {
        return _context.GetTrainers();
    }

    public Trainer GetTrainerById(int id)
    {
        return _context.GetTrainerById(id);
    }

    public bool UpdateTrainer(Trainer trainer)
    {
        return _context.UpdateTrainer(trainer);
    }

    public bool DeleteTrainer(int id)
    {
        return _context.DeleteTrainer(id);
    }
}