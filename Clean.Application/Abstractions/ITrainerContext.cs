using Clean.Domain.Models;

namespace Clean.Application.Abstractions;

public interface ITrainerContext
{
    bool AddTrainer(Trainer trainer);

    List<Trainer> GetTrainers();

    Trainer GetTrainerById(int id);

    bool UpdateTrainer(Trainer trainer);

    bool DeleteTrainer(int id);
}