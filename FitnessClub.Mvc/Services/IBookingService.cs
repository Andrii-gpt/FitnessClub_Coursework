using FitnessClub.Mvc.Models;

namespace FitnessClub.Mvc.Services;

public interface IBookingService
{
    Task<List<Booking>> GetAllAsync();
    Task<Booking?> GetByIdAsync(int id);
    Task<Result> BookAsync(int memberId, int workoutId);
    Task<Result> CancelAsync(int bookingId);
}
