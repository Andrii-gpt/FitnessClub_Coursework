using FitnessClub.Mvc.Data;
using FitnessClub.Mvc.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessClub.Mvc.Repositories;

public class TrainerRepository : ITrainerRepository
{
    private readonly FitnessDbContext _db;

    public TrainerRepository(FitnessDbContext db) => _db = db;

    public Task<List<Trainer>> GetAllAsync() =>
        _db.Trainers.Include(t => t.Workouts).OrderBy(t => t.FullName).ToListAsync();

    public Task<Trainer?> GetByIdAsync(int id) =>
        _db.Trainers.Include(t => t.Workouts).FirstOrDefaultAsync(t => t.Id == id);

    public Task<bool> ExistsAsync(int id) => _db.Trainers.AnyAsync(t => t.Id == id);

    public async Task AddAsync(Trainer trainer)
    {
        _db.Trainers.Add(trainer);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Trainer trainer)
    {
        _db.Trainers.Update(trainer);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Trainer trainer)
    {
        _db.Trainers.Remove(trainer);
        await _db.SaveChangesAsync();
    }
}
