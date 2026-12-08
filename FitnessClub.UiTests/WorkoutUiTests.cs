namespace FitnessClub.UiTests;

public class WorkoutUiTests : UiTestBase
{
    private static DateTime Day(int daysAhead, int hour) => DateTime.Today.AddDays(daysAhead).AddHours(hour);

    [Fact]
    public void CreateWorkout_ValidData_AppearsInSchedule()
    {
        // Arrange
        var trainer = $"Тренер {Unique()}";
        CreateTrainer(trainer);
        var title = $"Функціональне {Unique()}";

        // Act
        CreateWorkout(title, trainer, Day(3, 10), duration: 45, capacity: 12);

        // Assert
        Assert.Contains(title, AlertText("alert-success"));
        var row = RowContaining("workouts-table", title);
        Assert.Contains(trainer, row.Text);
        Assert.Contains(Day(3, 10).ToString("dd.MM.yyyy HH:mm"), row.Text);
    }

    [Fact]
    public void CreateWorkout_StartInPast_ShowsError()
    {
        var trainer = $"Тренер {Unique()}";
        CreateTrainer(trainer);

        CreateWorkout($"Минуле {Unique()}", trainer, Day(-1, 10));

        Assert.Equal("Початок тренування має бути в майбутньому", FieldError("StartTime"));
    }

    [Fact]
    public void CreateWorkout_OutsideWorkingHours_ShowsError()
    {
        var trainer = $"Тренер {Unique()}";
        CreateTrainer(trainer);

        CreateWorkout($"Нічне {Unique()}", trainer, Day(2, 21), duration: 90);

        Assert.Equal("Тренування має проходити з 07:00 до 22:00", FieldError("StartTime"));
    }

    [Fact]
    public void CreateWorkout_TrainerAlreadyBusy_ShowsError()
    {
        // Arrange: у тренера вже є тренування з 10:00 до 11:00
        var trainer = $"Тренер {Unique()}";
        CreateTrainer(trainer);
        CreateWorkout($"Перше {Unique()}", trainer, Day(4, 10));

        // Act: друге тренування з 10:30 перетинається з першим
        CreateWorkout($"Друге {Unique()}", trainer, Day(4, 10).AddMinutes(30));

        // Assert
        Assert.Equal("Тренер уже веде інше тренування в цей час", FieldError("StartTime"));
    }

    [Fact]
    public void CreateWorkout_InvalidDurationAndCapacity_ShowsErrors()
    {
        var trainer = $"Тренер {Unique()}";
        CreateTrainer(trainer);

        CreateWorkout($"Довге {Unique()}", trainer, Day(2, 10), duration: 200, capacity: 0);

        Assert.Equal("Тривалість має бути від 30 до 180 хвилин", FieldError("DurationMinutes"));
        Assert.Equal("Місткість має бути від 1 до 30 осіб", FieldError("Capacity"));
    }
}
