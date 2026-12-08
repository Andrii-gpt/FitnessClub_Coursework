using FitnessClub.Mvc.Models;
using FitnessClub.Mvc.Repositories;

namespace FitnessClub.Mvc.Services;

public class TrainerService : ITrainerService
{
    private readonly ITrainerRepository _trainers;
    private readonly IClock _clock;

    public TrainerService(ITrainerRepository trainers, IClock clock)
    {
        _trainers = trainers;
        _clock = clock;
    }

    public Task<List<Trainer>> GetAllAsync() => _trainers.GetAllAsync();

    public Task<Trainer?> GetByIdAsync(int id) => _trainers.GetByIdAsync(id);

    public async Task<Result> CreateAsync(Trainer trainer)
    {
        trainer.FullName = trainer.FullName.Trim();
        await _trainers.AddAsync(trainer);
        return Result.Ok();
    }

    public async Task<Result> UpdateAsync(Trainer trainer)
    {
        if (!await _trainers.ExistsAsync(trainer.Id))
        {
            return Result.Fail(Messages.TrainerNotFound);
        }

        trainer.FullName = trainer.FullName.Trim();
        await _trainers.UpdateAsync(trainer);
        return Result.Ok();
    }

    // Правило 7: не можна видалити тренера, у якого є майбутні тренування.
    public async Task<Result> DeleteAsync(int id)
    {
        var trainer = await _trainers.GetByIdAsync(id);
        if (trainer is null)
        {
            return Result.Fail(Messages.TrainerNotFound);
        }

        if (trainer.Workouts.Any(w => w.StartTime > _clock.Now))
        {
            return Result.Fail(Messages.TrainerHasFutureWorkouts);
        }

        await _trainers.DeleteAsync(trainer);
        return Result.Ok();
    }
}
