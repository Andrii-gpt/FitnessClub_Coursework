using FitnessClub.Mvc.Models;
using FitnessClub.Mvc.Repositories;

namespace FitnessClub.Mvc.Services;

public class WorkoutService : IWorkoutService
{
    private readonly IWorkoutRepository _workouts;
    private readonly ITrainerRepository _trainers;
    private readonly IBookingRepository _bookings;
    private readonly IClock _clock;

    public WorkoutService(IWorkoutRepository workouts, ITrainerRepository trainers,
        IBookingRepository bookings, IClock clock)
    {
        _workouts = workouts;
        _trainers = trainers;
        _bookings = bookings;
        _clock = clock;
    }

    public Task<List<Workout>> GetAllAsync() => _workouts.GetAllAsync();

    public Task<Workout?> GetByIdAsync(int id) => _workouts.GetByIdAsync(id);

    public async Task<Result> CreateAsync(Workout workout)
    {
        var validation = await ValidateAsync(workout);
        if (!validation.Succeeded)
        {
            return validation;
        }

        await _workouts.AddAsync(workout);
        return Result.Ok();
    }

    public async Task<Result> UpdateAsync(Workout workout)
    {
        var validation = await ValidateAsync(workout);
        if (!validation.Succeeded)
        {
            return validation;
        }

        var booked = await _bookings.CountForWorkoutAsync(workout.Id);
        if (workout.Capacity < booked)
        {
            return Result.Fail($"{Messages.CapacityBelowBookings} ({booked})", nameof(Workout.Capacity));
        }

        await _workouts.UpdateAsync(workout);
        return Result.Ok();
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var workout = await _workouts.GetByIdAsync(id);
        if (workout is null)
        {
            return Result.Fail(Messages.WorkoutNotFound);
        }

        await _workouts.DeleteAsync(workout);
        return Result.Ok();
    }

    // Правила 5 і 6: час, тривалість, місткість і зайнятість тренера.
    private async Task<Result> ValidateAsync(Workout workout)
    {
        if (!await _trainers.ExistsAsync(workout.TrainerId))
        {
            return Result.Fail(Messages.TrainerNotFound, nameof(Workout.TrainerId));
        }

        if (workout.StartTime <= _clock.Now)
        {
            return Result.Fail(Messages.WorkoutInPast, nameof(Workout.StartTime));
        }

        if (workout.DurationMinutes < BusinessRules.MinDurationMinutes ||
            workout.DurationMinutes > BusinessRules.MaxDurationMinutes)
        {
            return Result.Fail(Messages.InvalidDuration, nameof(Workout.DurationMinutes));
        }

        if (workout.Capacity < BusinessRules.MinCapacity || workout.Capacity > BusinessRules.MaxCapacity)
        {
            return Result.Fail(Messages.InvalidCapacity, nameof(Workout.Capacity));
        }

        var dayStart = workout.StartTime.Date;
        if (workout.StartTime < dayStart + BusinessRules.OpeningTime ||
            workout.EndTime > dayStart + BusinessRules.ClosingTime)
        {
            return Result.Fail(Messages.OutsideWorkingHours, nameof(Workout.StartTime));
        }

        var trainerWorkouts = await _workouts.GetByTrainerAsync(workout.TrainerId);
        var overlaps = trainerWorkouts.Any(other =>
            other.Id != workout.Id &&
            workout.StartTime < other.EndTime &&
            other.StartTime < workout.EndTime);
        if (overlaps)
        {
            return Result.Fail(Messages.TrainerBusy, nameof(Workout.StartTime));
        }

        return Result.Ok();
    }
}
