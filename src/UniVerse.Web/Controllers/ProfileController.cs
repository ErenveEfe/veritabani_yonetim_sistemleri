using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniVerse.Web.Data;
using UniVerse.Web.Models;
using UniVerse.Web.Services;

namespace UniVerse.Web.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly UserRepository _users;
    private readonly LookupRepository _lookups;

    public ProfileController(UserRepository users, LookupRepository lookups)
    {
        _users = users;
        _lookups = lookups;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Index(long? id)
    {
        var targetId = id ?? User.GetUserId();
        if (!targetId.HasValue)
            return RedirectToAction("Login", "Account");

        var vm = await _users.GetProfilePageAsync(targetId.Value, User.GetUserId());
        if (vm is null) return NotFound();

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> Edit()
    {
        var userId = User.GetUserId()!.Value;
        var vm = await _users.GetEditProfileAsync(userId);
        if (vm is null) return NotFound();

        ViewBag.Departments = await _lookups.GetDepartmentsAsync();
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditProfileViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Departments = await _lookups.GetDepartmentsAsync();
            return View(model);
        }

        await _users.UpdateProfileAsync(User.GetUserId()!.Value, model);
        TempData["Success"] = "1:1 öğrenci yaşam ve barınma profiliniz güncellendi.";
        return RedirectToAction(nameof(Index));
    }
}
