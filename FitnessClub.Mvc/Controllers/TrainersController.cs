using FitnessClub.Mvc.Models;
using FitnessClub.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessClub.Mvc.Controllers;

public class TrainersController : Controller
{
    private readonly ITrainerService _service;

    public TrainersController(ITrainerService service) => _service = service;

    public async Task<IActionResult> Index() => View(await _service.GetAllAsync());

    public async Task<IActionResult> Details(int id)
    {
        var trainer = await _service.GetByIdAsync(id);
        return trainer is null ? NotFound() : View(trainer);
    }

    public IActionResult Create() => View(new Trainer());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("FullName,Specialization,ExperienceYears,Email")] Trainer trainer)
    {
        if (!ModelState.IsValid)
        {
            return View(trainer);
        }

        var result = await _service.CreateAsync(trainer);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(result.Field ?? string.Empty, result.Error!);
            return View(trainer);
        }

        TempData["Success"] = $"Тренера «{trainer.FullName}» додано";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var trainer = await _service.GetByIdAsync(id);
        return trainer is null ? NotFound() : View(trainer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,FullName,Specialization,ExperienceYears,Email")] Trainer trainer)
    {
        if (id != trainer.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(trainer);
        }

        var result = await _service.UpdateAsync(trainer);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(result.Field ?? string.Empty, result.Error!);
            return View(trainer);
        }

        TempData["Success"] = "Дані тренера збережено";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var trainer = await _service.GetByIdAsync(id);
        return trainer is null ? NotFound() : View(trainer);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _service.DeleteAsync(id);
        if (result.Succeeded)
        {
            TempData["Success"] = "Тренера видалено";
        }
        else
        {
            TempData["Error"] = result.Error;
        }

        return RedirectToAction(nameof(Index));
    }
}
