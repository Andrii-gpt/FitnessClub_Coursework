using FitnessClub.Mvc.Models;
using FitnessClub.Mvc.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FitnessClub.Mvc.Controllers;

public class BookingsController : Controller
{
    private readonly IBookingService _bookings;
    private readonly IMemberService _members;
    private readonly IWorkoutService _workouts;
    private readonly IClock _clock;

    public BookingsController(IBookingService bookings, IMemberService members,
        IWorkoutService workouts, IClock clock)
    {
        _bookings = bookings;
        _members = members;
        _workouts = workouts;
        _clock = clock;
    }

    public async Task<IActionResult> Index() => View(await _bookings.GetAllAsync());

    public async Task<IActionResult> Create(int? workoutId)
    {
        await FillListsAsync();
        return View(new Booking { WorkoutId = workoutId ?? 0 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MemberId,WorkoutId")] Booking booking)
    {
        if (!ModelState.IsValid)
        {
            await FillListsAsync();
            return View(booking);
        }

        var result = await _bookings.BookAsync(booking.MemberId, booking.WorkoutId);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(result.Field ?? string.Empty, result.Error!);
            await FillListsAsync();
            return View(booking);
        }

        TempData["Success"] = "Клієнта записано на тренування";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Cancel(int id)
    {
        var booking = await _bookings.GetByIdAsync(id);
        return booking is null ? NotFound() : View(booking);
    }

    [HttpPost, ActionName("Cancel")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelConfirmed(int id)
    {
        var result = await _bookings.CancelAsync(id);
        if (result.Succeeded)
        {
            TempData["Success"] = "Запис скасовано";
        }
        else
        {
            TempData["Error"] = result.Error;
        }

        return RedirectToAction(nameof(Index));
    }

    // У списку лише тренування, які ще не завершилися.
    private async Task FillListsAsync()
    {
        var members = await _members.GetAllAsync();
        var workouts = (await _workouts.GetAllAsync())
            .Where(w => w.EndTime > _clock.Now)
            .Select(w => new
            {
                w.Id,
                Text = $"{w.Title} ({w.StartTime:dd.MM.yyyy HH:mm}), вільних місць: {w.FreePlaces}"
            });

        ViewBag.Members = new SelectList(members, nameof(Member.Id), nameof(Member.FullName));
        ViewBag.Workouts = new SelectList(workouts, "Id", "Text");
    }
}
