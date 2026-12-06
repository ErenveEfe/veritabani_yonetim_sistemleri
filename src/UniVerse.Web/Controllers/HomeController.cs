using Microsoft.AspNetCore.Mvc;
using UniVerse.Web.Data;

namespace UniVerse.Web.Controllers;

public class HomeController : Controller
{
    private readonly DbConnectionFactory _db;
    private readonly QuestionRepository _questions;

    public HomeController(DbConnectionFactory db, QuestionRepository questions)
    {
        _db = db;
        _questions = questions;
    }

    public async Task<IActionResult> Index()
    {
        var health = await _db.CheckDatabaseHealthAsync();
        if (!health.IsReady)
        {
            return RedirectToAction(nameof(Setup));
        }
        return RedirectToAction("Index", "Questions");
    }

    [HttpGet]
    public async Task<IActionResult> Setup()
    {
        var health = await _db.CheckDatabaseHealthAsync();
        ViewBag.Health = health;
        ViewBag.ConnectionInfo = _db.GetMaskedConnectionInfo();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> InitializeDatabase()
    {
        var (success, message) = await _db.InitializeSchemaAndSeedAsync();
        TempData[success ? "Success" : "Error"] = message;
        return RedirectToAction(success ? "Index" : nameof(Setup));
    }

    [HttpGet]
    public async Task<IActionResult> Leaderboard()
    {
        var health = await _db.CheckDatabaseHealthAsync();
        if (!health.IsReady) return RedirectToAction(nameof(Setup));

        var items = await _questions.GetLeaderboardAsync();
        return View(items);
    }

    public IActionResult Error() => View();
}
