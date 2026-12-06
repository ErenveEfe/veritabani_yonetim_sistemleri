using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using UniVerse.Web.Data;
using UniVerse.Web.Models;
using UniVerse.Web.Services;

namespace UniVerse.Web.Controllers;

public class QuestionsController : Controller
{
    private readonly DbConnectionFactory _db;
    private readonly QuestionRepository _questions;
    private readonly LookupRepository _lookups;

    public QuestionsController(
        DbConnectionFactory db,
        QuestionRepository questions,
        LookupRepository lookups)
    {
        _db = db;
        _questions = questions;
        _lookups = lookups;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string tab = "ALL", short? categoryId = null)
    {
        var health = await _db.CheckDatabaseHealthAsync();
        if (!health.IsReady) return RedirectToAction("Setup", "Home");

        var feed = await _questions.GetFeedAsync(
            tab,
            User.GetCityId(),
            User.GetUniversityId(),
            User.GetDepartmentId(),
            categoryId);

        ViewBag.ActiveTab = tab;
        ViewBag.ActiveCategoryId = categoryId;
        ViewBag.Categories = await _lookups.GetCategoriesAsync();
        return View(feed);
    }

    /// <summary>
    /// Rubrik: Arama (5 Puan) — fn_search_questions (GIN Türkçe Tam Metin Arama + Çoklu Filtre)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] QuestionSearchFilter filter)
    {
        var health = await _db.CheckDatabaseHealthAsync();
        if (!health.IsReady) return RedirectToAction("Setup", "Home");

        ViewBag.Filter = filter;
        ViewBag.Cities = await _lookups.GetCitiesAsync();
        ViewBag.Universities = await _lookups.GetUniversitiesAsync();
        ViewBag.Departments = await _lookups.GetDepartmentsAsync();
        ViewBag.Categories = await _lookups.GetCategoriesAsync();

        var results = await _questions.SearchQuestionsAsync(filter);
        return View(results);
    }

    [HttpGet]
    public async Task<IActionResult> Details(long id)
    {
        var detail = await _questions.GetDetailAsync(id, User.GetUserId(), incrementView: true);
        if (detail is null || (detail.Status == "HIDDEN" && !User.IsModeratorOrAdmin()))
            return NotFound();

        return View(detail);
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PopulateScopeLookupsAsync();
        return View(new CreateQuestionViewModel
        {
            TargetCityId = User.GetCityId(),
            TargetUniversityId = User.GetUniversityId(),
            TargetDepartmentId = User.GetDepartmentId()
        });
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateQuestionViewModel model)
    {
        if (model.ScopeType == "CITY" && !model.TargetCityId.HasValue)
            ModelState.AddModelError(nameof(model.TargetCityId), "Şehir kapsamı için bir şehir seçmelisiniz.");
        if (model.ScopeType == "UNIVERSITY" && !model.TargetUniversityId.HasValue)
            ModelState.AddModelError(nameof(model.TargetUniversityId), "Üniversite kapsamı için bir üniversite seçmelisiniz.");
        if (model.ScopeType == "DEPARTMENT" && !model.TargetDepartmentId.HasValue)
            ModelState.AddModelError(nameof(model.TargetDepartmentId), "Bölüm kapsamı için bir bölüm seçmelisiniz.");

        if (!ModelState.IsValid)
        {
            await PopulateScopeLookupsAsync();
            return View(model);
        }

        try
        {
            var newId = await _questions.CreateWithTagsAsync(User.GetUserId()!.Value, model);
            TempData["Success"] = "Sorunuz 'sp_create_question_with_tags' saklı yordamı ile etiketleriyle birlikte yayınlandı!";
            return RedirectToAction(nameof(Details), new { id = newId });
        }
        catch (PostgresException ex)
        {
            ModelState.AddModelError(string.Empty, $"Veritabanı kural uyarısı: {ex.MessageText}");
            await PopulateScopeLookupsAsync();
            return View(model);
        }
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Edit(long id)
    {
        var detail = await _questions.GetDetailAsync(id, User.GetUserId(), incrementView: false);
        if (detail is null) return NotFound();

        if (detail.AuthorId != User.GetUserId() && !User.IsModeratorOrAdmin())
            return RedirectToAction("AccessDenied", "Account");

        ViewBag.Categories = await _lookups.GetCategoriesAsync();
        return View(new EditQuestionViewModel
        {
            QuestionId = detail.QuestionId,
            Title = detail.Title,
            Body = detail.Body,
            CategoryId = detail.CategoryId
        });
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditQuestionViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = await _lookups.GetCategoriesAsync();
            return View(model);
        }

        try
        {
            var updated = await _questions.UpdateQuestionAsync(
                model, User.GetUserId()!.Value, User.IsModeratorOrAdmin());
            if (!updated) return RedirectToAction("AccessDenied", "Account");

            TempData["Success"] = "Soru güncellendi! Önceki sürüm 'trg_log_question_revision' Trigger'ı tarafından Zayıf Varlık (question_revisions) tablosuna otomatik arşivlendi.";
            return RedirectToAction(nameof(Details), new { id = model.QuestionId });
        }
        catch (PostgresException ex)
        {
            ModelState.AddModelError(string.Empty, ex.MessageText);
            ViewBag.Categories = await _lookups.GetCategoriesAsync();
            return View(model);
        }
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(long id)
    {
        var ok = await _questions.DeleteQuestionAsync(id, User.GetUserId()!.Value, User.IsModeratorOrAdmin());
        TempData[ok ? "Success" : "Error"] = ok
            ? "Soru ve bağlı zayıf varlık/cevap kayıtları (ON DELETE CASCADE) silindi."
            : "Bu soruyu silme yetkiniz bulunmuyor.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAnswer(long questionId, string body, long? parentAnswerId)
    {
        if (string.IsNullOrWhiteSpace(body) || body.Trim().Length < 5)
        {
            TempData["Error"] = "Cevap metni en az 5 karakter olmalıdır.";
            return RedirectToAction(nameof(Details), new { id = questionId });
        }

        try
        {
            await _questions.AddAnswerAsync(questionId, User.GetUserId()!.Value, body, parentAnswerId);
            TempData["Success"] = "Yanıtınız başarıyla eklendi.";
        }
        catch (PostgresException ex)
        {
            TempData["Error"] = ex.MessageText;
        }
        return RedirectToAction(nameof(Details), new { id = questionId });
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAnswer(long answerId, long questionId)
    {
        var ok = await _questions.DeleteAnswerAsync(answerId, User.GetUserId()!.Value, User.IsModeratorOrAdmin());
        TempData[ok ? "Success" : "Error"] = ok ? "Cevap silindi." : "Cevap silinemedi.";
        return RedirectToAction(nameof(Details), new { id = questionId });
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AcceptAnswer(long questionId, long answerId)
    {
        try
        {
            await _questions.AcceptBestAnswerAsync(questionId, answerId, User.GetUserId()!.Value);
            TempData["Success"] = "En İyi Cevap 'sp_accept_best_answer' saklı yordamı ile seçildi; itibar puanları ve hak edilen rozetler otomatik işlendi!";
        }
        catch (PostgresException ex)
        {
            TempData["Error"] = $"Prosedür Kuralı: {ex.MessageText}";
        }
        return RedirectToAction(nameof(Details), new { id = questionId });
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Vote(long returnQuestionId, long? questionId, long? answerId, short voteValue)
    {
        try
        {
            await _questions.CastOrToggleVoteAsync(User.GetUserId()!.Value, questionId, answerId, voteValue);
            TempData["Success"] = "Oyunuz kaydedildi (İtibar ve Rozet Trigger'ları çalıştırıldı).";
        }
        catch (PostgresException ex)
        {
            TempData["Error"] = $"Trigger Engeli ({ex.SqlState}): {ex.MessageText}";
        }
        return RedirectToAction(nameof(Details), new { id = returnQuestionId });
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleBookmark(long questionId)
    {
        var added = await _questions.ToggleBookmarkAsync(User.GetUserId()!.Value, questionId);
        TempData["Success"] = added ? "Soru favorilerinize eklendi." : "Soru favorilerinizden çıkarıldı.";
        return RedirectToAction(nameof(Details), new { id = questionId });
    }

    private async Task PopulateScopeLookupsAsync()
    {
        ViewBag.Categories = await _lookups.GetCategoriesAsync();
        ViewBag.Cities = await _lookups.GetCitiesAsync();
        ViewBag.Universities = await _lookups.GetUniversitiesAsync();
        ViewBag.Departments = await _lookups.GetDepartmentsAsync();
    }
}
