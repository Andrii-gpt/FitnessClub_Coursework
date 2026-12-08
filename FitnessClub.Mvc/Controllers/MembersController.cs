using FitnessClub.Mvc.Models;
using FitnessClub.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessClub.Mvc.Controllers;

public class MembersController : Controller
{
    private readonly IMemberService _service;

    public MembersController(IMemberService service) => _service = service;

    public async Task<IActionResult> Index() => View(await _service.GetAllAsync());

    public async Task<IActionResult> Details(int id)
    {
        var member = await _service.GetByIdAsync(id);
        return member is null ? NotFound() : View(member);
    }

    public IActionResult Create() => View(new Member());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("FullName,Email,Phone")] Member member)
    {
        if (!ModelState.IsValid)
        {
            return View(member);
        }

        var result = await _service.CreateAsync(member);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(result.Field ?? string.Empty, result.Error!);
            return View(member);
        }

        TempData["Success"] = $"Клієнта «{member.FullName}» додано";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var member = await _service.GetByIdAsync(id);
        return member is null ? NotFound() : View(member);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,FullName,Email,Phone")] Member member)
    {
        if (id != member.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(member);
        }

        var result = await _service.UpdateAsync(member);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(result.Field ?? string.Empty, result.Error!);
            return View(member);
        }

        TempData["Success"] = "Дані клієнта збережено";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var member = await _service.GetByIdAsync(id);
        return member is null ? NotFound() : View(member);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _service.DeleteAsync(id);
        if (result.Succeeded)
        {
            TempData["Success"] = "Клієнта видалено";
        }
        else
        {
            TempData["Error"] = result.Error;
        }

        return RedirectToAction(nameof(Index));
    }
}
