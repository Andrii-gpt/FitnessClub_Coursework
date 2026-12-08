using FitnessClub.Mvc.Models;

namespace FitnessClub.Mvc.Repositories;

public interface IBookingRepository
{
    Task<List<Booking>> GetAllAsync();
    Task<Booking?> GetByIdAsync(int id);
    Task<int> CountForWorkoutAsync(int workoutId);
    Task<bool> ExistsAsync(int memberId, int workoutId);
    Task AddAsync(Booking booking);
    Task DeleteAsync(Booking booking);
}
