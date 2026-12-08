using FitnessClub.Mvc.Models;
using FitnessClub.Mvc.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FitnessClub.Mvc.Controllers;

public class WorkoutsController : Controller
{
    private readonly IWorkoutService _workouts;
    private readonly ITrainerService _trainers;

    public WorkoutsController(IWorkoutService workouts, ITrainerService trainers)
    {
        _workouts = workouts;
        _trainers = trainers;
    }

    public async Task<IActionResult> Index() => View(await _workouts.GetAllAsync());

    public async Task<IActionResult> Details(int id)
    {
        var workout = await _workouts.GetByIdAsync(id);
        return workout is null ? NotFound() : View(workout);
    }

    public async Task<IActionResult> Create()
    {
        await FillTrainersAsync();
        var start = DateTime.Today.AddDays(1).AddHours(10);
        return View(new Workout { StartTime = start, DurationMinutes = 60, Capacity = 10 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Title,StartTime,DurationMinutes,Capacity,Level,TrainerId")] Workout workout)
    {
        if (!ModelState.IsValid)
        {
            await FillTrainersAsync();
            return View(workout);
        }

        var result = await _workouts.CreateAsync(workout);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(result.Field ?? string.Empty, result.Error!);
            await FillTrainersAsync();
            return View(workout);
        }

        TempData["Success"] = $"Тренування «{workout.Title}» створено";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var workout = await _workouts.GetByIdAsync(id);
        if (workout is null)
        {
            return NotFound();
        }

        await FillTrainersAsync();
        return View(workout);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,StartTime,DurationMinutes,Capacity,Level,TrainerId")] Workout workout)
    {
        if (id != workout.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            await FillTrainersAsync();
            return View(workout);
        }

        var result = await _workouts.UpdateAsync(workout);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(result.Field ?? string.Empty, result.Error!);
            await FillTrainersAsync();
            return View(workout);
        }

        TempData["Success"] = "Тренування збережено";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var workout = await _workouts.GetByIdAsync(id);
        return workout is null ? NotFound() : View(workout);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _workouts.DeleteAsync(id);
        if (result.Succeeded)
        {
            TempData["Success"] = "Тренування видалено";
        }
        else
        {
            TempData["Error"] = result.Error;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task FillTrainersAsync()
    {
        var trainers = await _trainers.GetAllAsync();
        ViewBag.Trainers = new SelectList(trainers, nameof(Trainer.Id), nameof(Trainer.FullName));
    }
}
