using FitnessClub.Mvc.Models;
using FitnessClub.Mvc.Repositories;

namespace FitnessClub.Mvc.Services;

public class BookingService : IBookingService
{
    private readonly IBookingRepository _bookings;
    private readonly IWorkoutRepository _workouts;
    private readonly IMemberRepository _members;
    private readonly IClock _clock;

    public BookingService(IBookingRepository bookings, IWorkoutRepository workouts,
        IMemberRepository members, IClock clock)
    {
        _bookings = bookings;
        _workouts = workouts;
        _members = members;
        _clock = clock;
    }

    public Task<List<Booking>> GetAllAsync() => _bookings.GetAllAsync();

    public Task<Booking?> GetByIdAsync(int id) => _bookings.GetByIdAsync(id);

    // Правила 1, 2 і 3: вільні місця, повторний запис, тренування вже почалося.
    public async Task<Result> BookAsync(int memberId, int workoutId)
    {
        if (await _members.GetByIdAsync(memberId) is null)
        {
            return Result.Fail(Messages.MemberNotFound, nameof(Booking.MemberId));
        }

        var workout = await _workouts.GetByIdAsync(workoutId);
        if (workout is null)
        {
            return Result.Fail(Messages.WorkoutNotFound, nameof(Booking.WorkoutId));
        }

        if (workout.StartTime <= _clock.Now)
        {
            return Result.Fail(Messages.WorkoutStarted, nameof(Booking.WorkoutId));
        }

        if (await _bookings.ExistsAsync(memberId, workoutId))
        {
            return Result.Fail(Messages.AlreadyBooked, nameof(Booking.WorkoutId));
        }

        if (await _bookings.CountForWorkoutAsync(workoutId) >= workout.Capacity)
        {
            return Result.Fail(Messages.WorkoutFull, nameof(Booking.WorkoutId));
        }

        await _bookings.AddAsync(new Booking
        {
            MemberId = memberId,
            WorkoutId = workoutId,
            BookedAt = _clock.Now
        });
        return Result.Ok();
    }

    // Правило 4: скасувати можна не пізніше ніж за 1 годину до початку.
    public async Task<Result> CancelAsync(int bookingId)
    {
        var booking = await _bookings.GetByIdAsync(bookingId);
        if (booking?.Workout is null)
        {
            return Result.Fail(Messages.BookingNotFound);
        }

        if (booking.Workout.StartTime - _clock.Now < BusinessRules.CancellationDeadline)
        {
            return Result.Fail(Messages.CancellationTooLate);
        }

        await _bookings.DeleteAsync(booking);
        return Result.Ok();
    }
}
