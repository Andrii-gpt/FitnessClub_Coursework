using FitnessClub.Mvc.Data;
using FitnessClub.Mvc.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessClub.Mvc.Repositories;

public class WorkoutRepository : IWorkoutRepository
{
    private readonly FitnessDbContext _db;

    public WorkoutRepository(FitnessDbContext db) => _db = db;

    public Task<List<Workout>> GetAllAsync() =>
        _db.Workouts.Include(w => w.Trainer).Include(w => w.Bookings)
            .OrderBy(w => w.StartTime).ToListAsync();

    public Task<Workout?> GetByIdAsync(int id) =>
        _db.Workouts.Include(w => w.Trainer)
            .Include(w => w.Bookings).ThenInclude(b => b.Member)
            .FirstOrDefaultAsync(w => w.Id == id);

    public Task<List<Workout>> GetByTrainerAsync(int trainerId) =>
        _db.Workouts.AsNoTracking().Where(w => w.TrainerId == trainerId).ToListAsync();

    public async Task AddAsync(Workout workout)
    {
        _db.Workouts.Add(workout);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Workout workout)
    {
        _db.Workouts.Update(workout);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Workout workout)
    {
        _db.Workouts.Remove(workout);
        await _db.SaveChangesAsync();
    }
}
