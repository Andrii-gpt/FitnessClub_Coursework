using FitnessClub.Mvc.Models;

namespace FitnessClub.Mvc.Services;

public interface ITrainerService
{
    Task<List<Trainer>> GetAllAsync();
    Task<Trainer?> GetByIdAsync(int id);
    Task<Result> CreateAsync(Trainer trainer);
    Task<Result> UpdateAsync(Trainer trainer);
    Task<Result> DeleteAsync(int id);
}
