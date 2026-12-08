using FitnessClub.Mvc.Controllers;
using FitnessClub.Mvc.Models;
using FitnessClub.Mvc.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;

namespace FitnessClub.Tests.Controllers;

public class BookingsControllerTests
{
    private readonly Mock<IBookingService> _bookings = new();
    private readonly Mock<IMemberService> _members = new();
    private readonly Mock<IWorkoutService> _workouts = new();
    private readonly Mock<IClock> _clock = new();
    private readonly BookingsController _controller;

    public BookingsControllerTests()
    {
        _clock.Setup(c => c.Now).Returns(TestData.Now);
        _members.Setup(s => s.GetAllAsync()).ReturnsAsync(new List<Member>());
        _workouts.Setup(s => s.GetAllAsync()).ReturnsAsync(new List<Workout>
        {
            TestData.Workout(id: 1, start: TestData.Now.AddDays(1)),
            TestData.Workout(id: 2, start: TestData.Now.AddMinutes(-30), duration: 60),
            TestData.Workout(id: 3, start: TestData.Now.AddDays(-1))
        });
        _controller = new BookingsController(_bookings.Object, _members.Object, _workouts.Object, _clock.Object)
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), Mock.Of<ITempDataProvider>())
        };
    }

    [Fact]
    public async Task Create_Success_RedirectsToIndex()
    {
        // Arrange
        _bookings.Setup(s => s.BookAsync(1, 2)).ReturnsAsync(Result.Ok());

        // Act
        var result = await _controller.Create(new Booking { MemberId = 1, WorkoutId = 2 });

        // Assert
        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(BookingsController.Index), redirect.ActionName);
        _bookings.Verify(s => s.BookAsync(1, 2), Times.Once);
    }

    [Fact]
    public async Task Create_WorkoutFull_ReturnsViewWithError()
    {
        _bookings.Setup(s => s.BookAsync(1, 2))
            .ReturnsAsync(Result.Fail(Messages.WorkoutFull, nameof(Booking.WorkoutId)));

        var result = await _controller.Create(new Booking { MemberId = 1, WorkoutId = 2 });

        Assert.IsType<ViewResult>(result);
        var error = Assert.Single(_controller.ModelState[nameof(Booking.WorkoutId)]!.Errors);
        Assert.Equal(Messages.WorkoutFull, error.ErrorMessage);
    }

    [Fact]
    public async Task Create_Get_ListsOnlyWorkoutsThatHaveNotEnded()
    {
        // Act
        var result = await _controller.Create(workoutId: 1);

        // Assert: тренування 3 вже завершилося, тому його немає у списку
        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal(1, Assert.IsType<Booking>(view.Model).WorkoutId);
        SelectList items = Assert.IsAssignableFrom<SelectList>(_controller.ViewBag.Workouts);
        Assert.Equal(new[] { "1", "2" }, items.Select(i => i.Value).ToArray());
    }

    [Fact]
    public async Task Cancel_TooLate_PutsErrorToTempData()
    {
        _bookings.Setup(s => s.CancelAsync(7)).ReturnsAsync(Result.Fail(Messages.CancellationTooLate));

        var result = await _controller.CancelConfirmed(7);

        Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(Messages.CancellationTooLate, _controller.TempData["Error"]);
    }
}
