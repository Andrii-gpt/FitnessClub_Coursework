using FitnessClub.Mvc.Controllers;
using FitnessClub.Mvc.Models;
using FitnessClub.Mvc.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;

namespace FitnessClub.Tests.Controllers;

public class WorkoutsControllerTests
{
    private readonly Mock<IWorkoutService> _workouts = new();
    private readonly Mock<ITrainerService> _trainers = new();
    private readonly WorkoutsController _controller;

    public WorkoutsControllerTests()
    {
        _trainers.Setup(s => s.GetAllAsync()).ReturnsAsync(new List<Trainer> { new() { Id = 1, FullName = "Олена Коваль" } });
        _controller = new WorkoutsController(_workouts.Object, _trainers.Object)
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), Mock.Of<ITempDataProvider>())
        };
    }

    [Fact]
    public async Task Create_ValidModel_RedirectsToIndex()
    {
        // Arrange
        var workout = TestData.Workout();
        _workouts.Setup(s => s.CreateAsync(workout)).ReturnsAsync(Result.Ok());

        // Act
        var result = await _controller.Create(workout);

        // Assert
        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(WorkoutsController.Index), redirect.ActionName);
        Assert.NotNull(_controller.TempData["Success"]);
    }

    [Fact]
    public async Task Create_InvalidModelState_ReturnsViewAndDoesNotCallService()
    {
        // Arrange
        _controller.ModelState.AddModelError(nameof(Workout.Title), "Вкажіть назву тренування");
        var workout = TestData.Workout();

        // Act
        var result = await _controller.Create(workout);

        // Assert
        var view = Assert.IsType<ViewResult>(result);
        Assert.Same(workout, view.Model);
        _workouts.Verify(s => s.CreateAsync(It.IsAny<Workout>()), Times.Never);
    }

    [Fact]
    public async Task Create_ServiceRejects_AddsErrorToField()
    {
        var workout = TestData.Workout();
        _workouts.Setup(s => s.CreateAsync(workout))
            .ReturnsAsync(Result.Fail(Messages.TrainerBusy, nameof(Workout.StartTime)));

        var result = await _controller.Create(workout);

        Assert.IsType<ViewResult>(result);
        Assert.False(_controller.ModelState.IsValid);
        var error = Assert.Single(_controller.ModelState[nameof(Workout.StartTime)]!.Errors);
        Assert.Equal(Messages.TrainerBusy, error.ErrorMessage);
        Assert.NotNull(_controller.ViewBag.Trainers);
    }

    [Fact]
    public async Task Edit_IdMismatch_ReturnsBadRequest()
    {
        var result = await _controller.Edit(5, TestData.Workout(id: 6));

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task Details_UnknownId_ReturnsNotFound()
    {
        _workouts.Setup(s => s.GetByIdAsync(404)).ReturnsAsync((Workout?)null);

        var result = await _controller.Details(404);

        Assert.IsType<NotFoundResult>(result);
    }
}
