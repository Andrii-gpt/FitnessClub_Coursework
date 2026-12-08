using FitnessClub.Mvc.Models;

namespace FitnessClub.Mvc.Repositories;

public interface ITrainerRepository
{
    Task<List<Trainer>> GetAllAsync();
    Task<Trainer?> GetByIdAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task AddAsync(Trainer trainer);
    Task UpdateAsync(Trainer trainer);
    Task DeleteAsync(Trainer trainer);
}
