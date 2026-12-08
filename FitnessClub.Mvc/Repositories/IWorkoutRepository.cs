using FitnessClub.Mvc.Models;

namespace FitnessClub.Mvc.Repositories;

public interface IWorkoutRepository
{
    Task<List<Workout>> GetAllAsync();
    Task<Workout?> GetByIdAsync(int id);
    Task<List<Workout>> GetByTrainerAsync(int trainerId);
    Task AddAsync(Workout workout);
    Task UpdateAsync(Workout workout);
    Task DeleteAsync(Workout workout);
}
