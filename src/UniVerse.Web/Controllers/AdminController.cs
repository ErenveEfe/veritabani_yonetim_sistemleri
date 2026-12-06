using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using UniVerse.Web.Data;
using UniVerse.Web.Models;
using UniVerse.Web.Services;

namespace UniVerse.Web.Controllers;

[Authorize(Roles = "ADMIN")]
public class AdminController : Controller
{
    private readonly LookupRepository _lookups;
    private readonly UserRepository _users;

    public AdminController(LookupRepository lookups, UserRepository users)
    {
        _lookups = lookups;
        _users = users;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var vm = new AdminDashboardViewModel
        {
            Cities = await _lookups.GetCitiesAsync(),
            Universities = await _lookups.GetUniversitiesAsync(),
            Departments = await _lookups.GetDepartmentsAsync(),
            Categories = await _lookups.GetCategoriesAsync(),
            Users = await _users.GetAllUsersForAdminAsync(),
            Badges = await _lookups.GetAllBadgesAsync()
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddUniversity(short cityId, string universityName, string universityType, string emailDomain, short? foundedYear)
    {
        try
        {
            await _lookups.AddUniversityAsync(cityId, universityName, universityType, emailDomain, foundedYear);
            TempData["Success"] = $"'{universityName}' üniversitesi başarıyla eklendi.";
        }
        catch (PostgresException ex)
        {
            TempData["Error"] = $"Üniversite eklenemedi: {ex.MessageText}";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateUniversity(int universityId, string universityName, string universityType, string emailDomain)
    {
        try
        {
            await _lookups.UpdateUniversityAsync(universityId, universityName, universityType, emailDomain);
            TempData["Success"] = "Üniversite bilgileri güncellendi.";
        }
        catch (PostgresException ex)
        {
            TempData["Error"] = $"Güncelleme hatası: {ex.MessageText}";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteUniversity(int universityId)
    {
        try
        {
            await _lookups.DeleteUniversityAsync(universityId);
            TempData["Success"] = "Üniversite kaydı silindi.";
        }
        catch (PostgresException ex) when (ex.SqlState == "23503")
        {
            TempData["Error"] = "Referans Bütünlüğü Koruması (ON DELETE RESTRICT): Bu üniversiteye bağlı bölümler veya sorular bulunduğu için silinemez.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddDepartment(int universityId, string facultyName, string departmentName, string degreeLevel)
    {
        try
        {
            await _lookups.AddDepartmentAsync(universityId, facultyName, departmentName, degreeLevel);
            TempData["Success"] = $"'{departmentName}' bölümü başarıyla eklendi.";
        }
        catch (PostgresException ex)
        {
            TempData["Error"] = $"Bölüm eklenemedi: {ex.MessageText}";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDepartment(int departmentId)
    {
        try
        {
            await _lookups.DeleteDepartmentAsync(departmentId);
            TempData["Success"] = "Bölüm silindi.";
        }
        catch (PostgresException ex) when (ex.SqlState == "23503")
        {
            TempData["Error"] = "Referans Bütünlüğü Koruması (ON DELETE RESTRICT): Bu bölüme kayıtlı öğrenciler bulunduğu için silinemez.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddCategory(short? parentCategoryId, string categoryName, string slug, string? description, short displayOrder)
    {
        try
        {
            await _lookups.AddCategoryAsync(parentCategoryId, categoryName, slug, description, displayOrder);
            TempData["Success"] = $"'{categoryName}' kategorisi eklendi.";
        }
        catch (PostgresException ex)
        {
            TempData["Error"] = $"Kategori eklenemedi: {ex.MessageText}";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateCategory(short categoryId, string categoryName, string? description, short displayOrder)
    {
        try
        {
            await _lookups.UpdateCategoryAsync(categoryId, categoryName, description, displayOrder);
            TempData["Success"] = "Kategori güncellendi.";
        }
        catch (PostgresException ex)
        {
            TempData["Error"] = $"Kategori güncellenemedi: {ex.MessageText}";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(short categoryId)
    {
        try
        {
            await _lookups.DeleteCategoryAsync(categoryId);
            TempData["Success"] = "Kategori silindi.";
        }
        catch (PostgresException ex) when (ex.SqlState == "23503")
        {
            TempData["Error"] = "Referans Bütünlüğü Koruması (ON DELETE RESTRICT): Bu kategoride yayınlanmış sorular bulunduğu için silinemez.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateUserRoleStatus(long userId, string roleCode, string accountStatus)
    {
        if (userId == User.GetUserId() && (roleCode != "ADMIN" || accountStatus != "ACTIVE"))
        {
            TempData["Error"] = "Güvenlik kuralı: Kendi yönetici yetkinizi veya aktif durumunuzu kaldıramazsınız.";
            return RedirectToAction(nameof(Index));
        }

        await _users.UpdateUserRoleAndStatusAsync(userId, roleCode, accountStatus);
        TempData["Success"] = "Kullanıcı rol ve hesap durumu güncellendi.";
        return RedirectToAction(nameof(Index));
    }
}
