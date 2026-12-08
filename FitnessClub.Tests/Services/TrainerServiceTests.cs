using FitnessClub.Mvc.Models;
using FitnessClub.Mvc.Repositories;
using FitnessClub.Mvc.Services;
using Moq;

namespace FitnessClub.Tests.Services;

public class TrainerServiceTests
{
    private readonly Mock<ITrainerRepository> _trainers = new();
    private readonly Mock<IClock> _clock = new();
    private readonly TrainerService _service;

    public TrainerServiceTests()
    {
        _clock.Setup(c => c.Now).Returns(TestData.Now);
        _service = new TrainerService(_trainers.Object, _clock.Object);
    }

    [Fact]
    public async Task DeleteAsync_TrainerWithFutureWorkout_Fails()
    {
        // Arrange
        var trainer = new Trainer
        {
            Id = 1,
            Workouts = { TestData.Workout(start: TestData.Now.AddDays(2)) }
        };
        _trainers.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(trainer);

        // Act
        var result = await _service.DeleteAsync(1);

        // Assert
        Assert.False(result.Succeeded);
        Assert.Equal(Messages.TrainerHasFutureWorkouts, result.Error);
        _trainers.Verify(r => r.DeleteAsync(It.IsAny<Trainer>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_TrainerWithOnlyPastWorkouts_Deletes()
    {
        var trainer = new Trainer
        {
            Id = 1,
            Workouts = { TestData.Workout(start: TestData.Now.AddDays(-3)) }
        };
        _trainers.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(trainer);

        var result = await _service.DeleteAsync(1);

        Assert.True(result.Succeeded);
        _trainers.Verify(r => r.DeleteAsync(trainer), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_TrainerWithoutWorkouts_Deletes()
    {
        var trainer = new Trainer { Id = 1 };
        _trainers.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(trainer);

        var result = await _service.DeleteAsync(1);

        Assert.True(result.Succeeded);
        _trainers.Verify(r => r.DeleteAsync(trainer), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_UnknownTrainer_Fails()
    {
        var result = await _service.DeleteAsync(404);

        Assert.False(result.Succeeded);
        Assert.Equal(Messages.TrainerNotFound, result.Error);
    }

    [Fact]
    public async Task CreateAsync_TrimsNameAndSaves()
    {
        var trainer = new Trainer { FullName = "  Олена Коваль  ", Specialization = "Йога", Email = "o@fit.ua" };

        var result = await _service.CreateAsync(trainer);

        Assert.True(result.Succeeded);
        _trainers.Verify(r => r.AddAsync(It.Is<Trainer>(t => t.FullName == "Олена Коваль")), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_UnknownTrainer_Fails()
    {
        _trainers.Setup(r => r.ExistsAsync(5)).ReturnsAsync(false);

        var result = await _service.UpdateAsync(new Trainer { Id = 5, FullName = "Ігор" });

        Assert.False(result.Succeeded);
        _trainers.Verify(r => r.UpdateAsync(It.IsAny<Trainer>()), Times.Never);
    }
}
