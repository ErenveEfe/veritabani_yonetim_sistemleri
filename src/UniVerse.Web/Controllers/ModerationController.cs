using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using UniVerse.Web.Data;
using UniVerse.Web.Services;

namespace UniVerse.Web.Controllers;

[Authorize]
public class ModerationController : Controller
{
    private readonly ModerationRepository _moderation;

    public ModerationController(ModerationRepository moderation) => _moderation = moderation;

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateReport(
        long returnQuestionId,
        long? targetQuestionId,
        long? targetAnswerId,
        string reasonCategory,
        string description)
    {
        if (string.IsNullOrWhiteSpace(description) || description.Trim().Length < 5)
        {
            TempData["Error"] = "Şikayet açıklaması en az 5 karakter olmalıdır.";
            return RedirectToAction("Details", "Questions", new { id = returnQuestionId });
        }

        try
        {
            await _moderation.CreateReportAsync(
                User.GetUserId()!.Value, targetQuestionId, targetAnswerId, reasonCategory, description);
            TempData["Success"] = "Şikayetiniz moderatör inceleme kuyruğuna iletildi.";
        }
        catch (PostgresException ex)
        {
            TempData["Error"] = ex.MessageText;
        }
        return RedirectToAction("Details", "Questions", new { id = returnQuestionId });
    }

    [Authorize(Roles = "MODERATOR,ADMIN")]
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var pending = await _moderation.GetPendingQueueAsync();
        ViewBag.Resolved = await _moderation.GetRecentResolvedReportsAsync();
        return View(pending);
    }

    [Authorize(Roles = "MODERATOR,ADMIN")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Resolve(
        long reportId,
        string decision,
        string resolutionNote,
        int penaltyPoints = 10)
    {
        try
        {
            await _moderation.ResolveReportAsync(
                reportId,
                User.GetUserId()!.Value,
                decision,
                string.IsNullOrWhiteSpace(resolutionNote) ? "Moderatör incelemesi tamamlandı." : resolutionNote,
                penaltyPoints);

            TempData["Success"] = decision == "APPROVED"
                ? "Şikayet onaylandı ('sp_resolve_moderation_report'): İçerik gizlendi, Zayıf Varlık (user_warnings) siciline uyarı eklendi ve ceza puanı işlendi."
                : "Şikayet incelenerek reddedildi.";
        }
        catch (PostgresException ex)
        {
            TempData["Error"] = $"Moderasyon Prosedür Hatası: {ex.MessageText}";
        }
        return RedirectToAction(nameof(Index));
    }
}
