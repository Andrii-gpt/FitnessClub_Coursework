using FitnessClub.Mvc.Controllers;
using FitnessClub.Mvc.Models;
using FitnessClub.Mvc.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;

namespace FitnessClub.Tests.Controllers;

public class TrainersControllerTests
{
    private readonly Mock<ITrainerService> _service = new();
    private readonly TrainersController _controller;

    public TrainersControllerTests()
    {
        _controller = new TrainersController(_service.Object)
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), Mock.Of<ITempDataProvider>())
        };
    }

    [Fact]
    public async Task Index_ReturnsViewWithTrainers()
    {
        var trainers = new List<Trainer> { new() { Id = 1, FullName = "Олена Коваль" } };
        _service.Setup(s => s.GetAllAsync()).ReturnsAsync(trainers);

        var result = await _controller.Index();

        var view = Assert.IsType<ViewResult>(result);
        Assert.Same(trainers, view.Model);
    }

    [Fact]
    public async Task DeleteConfirmed_TrainerHasFutureWorkouts_ShowsError()
    {
        _service.Setup(s => s.DeleteAsync(1)).ReturnsAsync(Result.Fail(Messages.TrainerHasFutureWorkouts));

        var result = await _controller.DeleteConfirmed(1);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(TrainersController.Index), redirect.ActionName);
        Assert.Equal(Messages.TrainerHasFutureWorkouts, _controller.TempData["Error"]);
    }

    [Fact]
    public async Task Create_InvalidModel_ReturnsSameView()
    {
        _controller.ModelState.AddModelError(nameof(Trainer.FullName), "Вкажіть ПІБ тренера");
        var trainer = new Trainer();

        var result = await _controller.Create(trainer);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Same(trainer, view.Model);
        _service.Verify(s => s.CreateAsync(It.IsAny<Trainer>()), Times.Never);
    }
}
