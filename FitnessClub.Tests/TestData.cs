using FitnessClub.Mvc.Models;

namespace FitnessClub.Tests;

internal static class TestData
{
    // Фіксований «зараз» для всіх тестів: понеділок 15.12.2026 12:00.
    public static readonly DateTime Now = new(2026, 12, 15, 12, 0, 0);

    public static Workout Workout(int id = 1, int trainerId = 1, DateTime? start = null,
        int duration = 60, int capacity = 10) => new()
    {
        Id = id,
        Title = "Йога",
        TrainerId = trainerId,
        StartTime = start ?? Now.Date.AddDays(1).AddHours(10),
        DurationMinutes = duration,
        Capacity = capacity,
        Level = WorkoutLevel.Beginner
    };
}
