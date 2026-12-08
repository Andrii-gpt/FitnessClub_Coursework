using FitnessClub.Mvc.Models;
using FitnessClub.Mvc.Repositories;
using FitnessClub.Mvc.Services;
using Moq;

namespace FitnessClub.Tests.Services;

public class BookingServiceTests
{
    private readonly Mock<IBookingRepository> _bookings = new();
    private readonly Mock<IWorkoutRepository> _workouts = new();
    private readonly Mock<IMemberRepository> _members = new();
    private readonly Mock<IClock> _clock = new();
    private readonly BookingService _service;

    public BookingServiceTests()
    {
        _clock.Setup(c => c.Now).Returns(TestData.Now);
        _members.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Member { Id = 1, FullName = "Анна Бондар" });
        _service = new BookingService(_bookings.Object, _workouts.Object, _members.Object, _clock.Object);
    }

    [Fact]
    public async Task BookAsync_FreePlace_CreatesBooking()
    {
        // Arrange
        _workouts.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(TestData.Workout(id: 5, capacity: 10));
        _bookings.Setup(r => r.CountForWorkoutAsync(5)).ReturnsAsync(3);

        // Act
        var result = await _service.BookAsync(1, 5);

        // Assert
        Assert.True(result.Succeeded);
        _bookings.Verify(r => r.AddAsync(It.Is<Booking>(b =>
            b.MemberId == 1 && b.WorkoutId == 5 && b.BookedAt == TestData.Now)), Times.Once);
    }

    [Theory]
    [InlineData(10, 10)]
    [InlineData(1, 1)]
    [InlineData(5, 6)]
    public async Task BookAsync_NoFreePlaces_Fails(int capacity, int booked)
    {
        // Arrange
        _workouts.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(TestData.Workout(id: 5, capacity: capacity));
        _bookings.Setup(r => r.CountForWorkoutAsync(5)).ReturnsAsync(booked);

        // Act
        var result = await _service.BookAsync(1, 5);

        // Assert
        Assert.False(result.Succeeded);
        Assert.Equal(Messages.WorkoutFull, result.Error);
        _bookings.Verify(r => r.AddAsync(It.IsAny<Booking>()), Times.Never);
    }

    [Fact]
    public async Task BookAsync_LastFreePlace_Succeeds()
    {
        _workouts.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(TestData.Workout(id: 5, capacity: 10));
        _bookings.Setup(r => r.CountForWorkoutAsync(5)).ReturnsAsync(9);

        var result = await _service.BookAsync(1, 5);

        Assert.True(result.Succeeded);
    }

    [Fact]
    public async Task BookAsync_AlreadyBooked_Fails()
    {
        _workouts.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(TestData.Workout(id: 5));
        _bookings.Setup(r => r.ExistsAsync(1, 5)).ReturnsAsync(true);

        var result = await _service.BookAsync(1, 5);

        Assert.False(result.Succeeded);
        Assert.Equal(Messages.AlreadyBooked, result.Error);
        _bookings.Verify(r => r.AddAsync(It.IsAny<Booking>()), Times.Never);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    [InlineData(-120)]
    public async Task BookAsync_WorkoutAlreadyStarted_Fails(int minutesFromNow)
    {
        var start = TestData.Now.AddMinutes(minutesFromNow);
        _workouts.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(TestData.Workout(id: 5, start: start));

        var result = await _service.BookAsync(1, 5);

        Assert.False(result.Succeeded);
        Assert.Equal(Messages.WorkoutStarted, result.Error);
    }

    [Fact]
    public async Task BookAsync_UnknownMember_Fails()
    {
        var result = await _service.BookAsync(99, 5);

        Assert.False(result.Succeeded);
        Assert.Equal(Messages.MemberNotFound, result.Error);
        Assert.Equal(nameof(Booking.MemberId), result.Field);
    }

    [Fact]
    public async Task BookAsync_UnknownWorkout_Fails()
    {
        var result = await _service.BookAsync(1, 99);

        Assert.False(result.Succeeded);
        Assert.Equal(Messages.WorkoutNotFound, result.Error);
    }

    [Theory]
    [InlineData(60)]
    [InlineData(61)]
    [InlineData(24 * 60)]
    public async Task CancelAsync_AtLeastOneHourBefore_DeletesBooking(int minutesBeforeStart)
    {
        // Arrange
        var booking = new Booking
        {
            Id = 7,
            Workout = TestData.Workout(start: TestData.Now.AddMinutes(minutesBeforeStart))
        };
        _bookings.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(booking);

        // Act
        var result = await _service.CancelAsync(7);

        // Assert
        Assert.True(result.Succeeded);
        _bookings.Verify(r => r.DeleteAsync(booking), Times.Once);
    }

    [Theory]
    [InlineData(59)]
    [InlineData(30)]
    [InlineData(0)]
    [InlineData(-15)]
    public async Task CancelAsync_LessThanOneHourBefore_Fails(int minutesBeforeStart)
    {
        var booking = new Booking
        {
            Id = 7,
            Workout = TestData.Workout(start: TestData.Now.AddMinutes(minutesBeforeStart))
        };
        _bookings.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(booking);

        var result = await _service.CancelAsync(7);

        Assert.False(result.Succeeded);
        Assert.Equal(Messages.CancellationTooLate, result.Error);
        _bookings.Verify(r => r.DeleteAsync(It.IsAny<Booking>()), Times.Never);
    }

    [Fact]
    public async Task CancelAsync_UnknownBooking_Fails()
    {
        var result = await _service.CancelAsync(404);

        Assert.False(result.Succeeded);
        Assert.Equal(Messages.BookingNotFound, result.Error);
    }
}
