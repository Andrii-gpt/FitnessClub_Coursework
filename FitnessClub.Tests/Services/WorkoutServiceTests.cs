using FitnessClub.Mvc.Models;
using FitnessClub.Mvc.Repositories;
using FitnessClub.Mvc.Services;
using Moq;

namespace FitnessClub.Tests.Services;

public class WorkoutServiceTests
{
    private readonly Mock<IWorkoutRepository> _workouts = new();
    private readonly Mock<ITrainerRepository> _trainers = new();
    private readonly Mock<IBookingRepository> _bookings = new();
    private readonly Mock<IClock> _clock = new();
    private readonly WorkoutService _service;
    private readonly DateTime _tomorrow = TestData.Now.Date.AddDays(1);

    public WorkoutServiceTests()
    {
        _clock.Setup(c => c.Now).Returns(TestData.Now);
        _trainers.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);
        _workouts.Setup(r => r.GetByTrainerAsync(1)).ReturnsAsync(new List<Workout>());
        _service = new WorkoutService(_workouts.Object, _trainers.Object, _bookings.Object, _clock.Object);
    }

    [Fact]
    public async Task CreateAsync_ValidWorkout_SavesIt()
    {
        // Arrange
        var workout = TestData.Workout(start: _tomorrow.AddHours(10));

        // Act
        var result = await _service.CreateAsync(workout);

        // Assert
        Assert.True(result.Succeeded);
        _workouts.Verify(r => r.AddAsync(workout), Times.Once);
    }

    [Theory]
    [InlineData(29)]
    [InlineData(181)]
    [InlineData(0)]
    public async Task CreateAsync_DurationOutOfRange_Fails(int duration)
    {
        var workout = TestData.Workout(start: _tomorrow.AddHours(10), duration: duration);

        var result = await _service.CreateAsync(workout);

        Assert.False(result.Succeeded);
        Assert.Equal(Messages.InvalidDuration, result.Error);
        Assert.Equal(nameof(Workout.DurationMinutes), result.Field);
        _workouts.Verify(r => r.AddAsync(It.IsAny<Workout>()), Times.Never);
    }

    [Theory]
    [InlineData(30)]
    [InlineData(180)]
    public async Task CreateAsync_DurationOnBoundary_Succeeds(int duration)
    {
        var workout = TestData.Workout(start: _tomorrow.AddHours(10), duration: duration);

        var result = await _service.CreateAsync(workout);

        Assert.True(result.Succeeded);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(31)]
    [InlineData(-1)]
    public async Task CreateAsync_CapacityOutOfRange_Fails(int capacity)
    {
        var workout = TestData.Workout(start: _tomorrow.AddHours(10), capacity: capacity);

        var result = await _service.CreateAsync(workout);

        Assert.False(result.Succeeded);
        Assert.Equal(Messages.InvalidCapacity, result.Error);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(30)]
    public async Task CreateAsync_CapacityOnBoundary_Succeeds(int capacity)
    {
        var workout = TestData.Workout(start: _tomorrow.AddHours(10), capacity: capacity);

        var result = await _service.CreateAsync(workout);

        Assert.True(result.Succeeded);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-30)]
    [InlineData(-24 * 60)]
    public async Task CreateAsync_StartNotInFuture_Fails(int minutesFromNow)
    {
        var workout = TestData.Workout(start: TestData.Now.AddMinutes(minutesFromNow));

        var result = await _service.CreateAsync(workout);

        Assert.False(result.Succeeded);
        Assert.Equal(Messages.WorkoutInPast, result.Error);
        Assert.Equal(nameof(Workout.StartTime), result.Field);
    }

    [Theory]
    [InlineData(6, 59, 60)]   // початок до 07:00
    [InlineData(21, 30, 60)]  // закінчення о 22:30
    [InlineData(22, 0, 30)]   // початок о 22:00
    [InlineData(23, 30, 60)]  // закінчення наступного дня
    public async Task CreateAsync_OutsideWorkingHours_Fails(int hour, int minute, int duration)
    {
        var workout = TestData.Workout(start: _tomorrow.AddHours(hour).AddMinutes(minute), duration: duration);

        var result = await _service.CreateAsync(workout);

        Assert.False(result.Succeeded);
        Assert.Equal(Messages.OutsideWorkingHours, result.Error);
    }

    [Theory]
    [InlineData(7, 0, 60)]    // початок рівно о 07:00
    [InlineData(21, 0, 60)]   // закінчення рівно о 22:00
    public async Task CreateAsync_OnWorkingHoursBoundary_Succeeds(int hour, int minute, int duration)
    {
        var workout = TestData.Workout(start: _tomorrow.AddHours(hour).AddMinutes(minute), duration: duration);

        var result = await _service.CreateAsync(workout);

        Assert.True(result.Succeeded);
    }

    [Theory]
    [InlineData(10, 0, 60)]   // той самий час
    [InlineData(10, 30, 60)]  // починається всередині
    [InlineData(9, 30, 60)]   // закінчується всередині
    [InlineData(9, 0, 180)]   // повністю охоплює
    public async Task CreateAsync_TrainerBusy_Fails(int hour, int minute, int duration)
    {
        // Arrange: у тренера вже є тренування з 10:00 до 11:00
        _workouts.Setup(r => r.GetByTrainerAsync(1)).ReturnsAsync(new List<Workout>
        {
            TestData.Workout(id: 2, start: _tomorrow.AddHours(10), duration: 60)
        });
        var workout = TestData.Workout(id: 0, start: _tomorrow.AddHours(hour).AddMinutes(minute), duration: duration);

        // Act
        var result = await _service.CreateAsync(workout);

        // Assert
        Assert.False(result.Succeeded);
        Assert.Equal(Messages.TrainerBusy, result.Error);
        _workouts.Verify(r => r.AddAsync(It.IsAny<Workout>()), Times.Never);
    }

    [Theory]
    [InlineData(11, 0)]  // одразу після
    [InlineData(9, 0)]   // одразу перед, з 9:00 до 10:00
    public async Task CreateAsync_AdjacentToTrainerWorkout_Succeeds(int hour, int minute)
    {
        _workouts.Setup(r => r.GetByTrainerAsync(1)).ReturnsAsync(new List<Workout>
        {
            TestData.Workout(id: 2, start: _tomorrow.AddHours(10), duration: 60)
        });
        var workout = TestData.Workout(id: 0, start: _tomorrow.AddHours(hour).AddMinutes(minute), duration: 60);

        var result = await _service.CreateAsync(workout);

        Assert.True(result.Succeeded);
    }

    [Fact]
    public async Task CreateAsync_UnknownTrainer_Fails()
    {
        var workout = TestData.Workout(trainerId: 42, start: _tomorrow.AddHours(10));

        var result = await _service.CreateAsync(workout);

        Assert.False(result.Succeeded);
        Assert.Equal(Messages.TrainerNotFound, result.Error);
        Assert.Equal(nameof(Workout.TrainerId), result.Field);
    }

    [Fact]
    public async Task UpdateAsync_SameWorkoutIsNotCountedAsOverlap()
    {
        // Arrange: редагуємо тренування 3, яке вже є в розкладі тренера
        _workouts.Setup(r => r.GetByTrainerAsync(1)).ReturnsAsync(new List<Workout>
        {
            TestData.Workout(id: 3, start: _tomorrow.AddHours(10), duration: 60)
        });
        var edited = TestData.Workout(id: 3, start: _tomorrow.AddHours(10).AddMinutes(15), duration: 60);

        // Act
        var result = await _service.UpdateAsync(edited);

        // Assert
        Assert.True(result.Succeeded);
        _workouts.Verify(r => r.UpdateAsync(edited), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_CapacityBelowBookings_Fails()
    {
        _bookings.Setup(r => r.CountForWorkoutAsync(3)).ReturnsAsync(5);
        var edited = TestData.Workout(id: 3, start: _tomorrow.AddHours(10), capacity: 4);

        var result = await _service.UpdateAsync(edited);

        Assert.False(result.Succeeded);
        Assert.StartsWith(Messages.CapacityBelowBookings, result.Error);
        Assert.Equal(nameof(Workout.Capacity), result.Field);
        _workouts.Verify(r => r.UpdateAsync(It.IsAny<Workout>()), Times.Never);
    }
}
