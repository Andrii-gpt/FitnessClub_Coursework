using FitnessClub.Mvc.Data;
using FitnessClub.Mvc.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessClub.Mvc.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly FitnessDbContext _db;

    public BookingRepository(FitnessDbContext db) => _db = db;

    public Task<List<Booking>> GetAllAsync() =>
        _db.Bookings.Include(b => b.Member).Include(b => b.Workout).ThenInclude(w => w!.Trainer)
            .OrderBy(b => b.Workout!.StartTime).ToListAsync();

    public Task<Booking?> GetByIdAsync(int id) =>
        _db.Bookings.Include(b => b.Member).Include(b => b.Workout)
            .FirstOrDefaultAsync(b => b.Id == id);

    public Task<int> CountForWorkoutAsync(int workoutId) =>
        _db.Bookings.CountAsync(b => b.WorkoutId == workoutId);

    public Task<bool> ExistsAsync(int memberId, int workoutId) =>
        _db.Bookings.AnyAsync(b => b.MemberId == memberId && b.WorkoutId == workoutId);

    public async Task AddAsync(Booking booking)
    {
        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Booking booking)
    {
        _db.Bookings.Remove(booking);
        await _db.SaveChangesAsync();
    }
}
