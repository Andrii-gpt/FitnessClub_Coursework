using FitnessClub.Mvc.Models;

namespace FitnessClub.Mvc.Services;

public interface IWorkoutService
{
    Task<List<Workout>> GetAllAsync();
    Task<Workout?> GetByIdAsync(int id);
    Task<Result> CreateAsync(Workout workout);
    Task<Result> UpdateAsync(Workout workout);
    Task<Result> DeleteAsync(int id);
}
