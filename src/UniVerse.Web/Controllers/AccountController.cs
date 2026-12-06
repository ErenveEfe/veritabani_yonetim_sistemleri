using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using UniVerse.Web.Data;
using UniVerse.Web.Models;
using UniVerse.Web.Services;

namespace UniVerse.Web.Controllers;

public class AccountController : Controller
{
    private readonly UserRepository _users;
    private readonly LookupRepository _lookups;
    private readonly PasswordPolicyService _passwords;

    public AccountController(
        UserRepository users,
        LookupRepository lookups,
        PasswordPolicyService passwords)
    {
        _users = users;
        _lookups = lookups;
        _passwords = passwords;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Questions");

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await _users.FindByUsernameOrEmailAsync(model.UsernameOrEmail);
        if (user is null || !_passwords.VerifyPassword(model.Password, user.PasswordHash))
        {
            ModelState.AddModelError(string.Empty, "Kullanıcı adı/e-posta veya parola hatalı.");
            return View(model);
        }

        if (user.AccountStatus != "ACTIVE")
        {
            ModelState.AddModelError(string.Empty,
                $"Hesabınız şu anda '{user.AccountStatus}' durumundadır. Topluluk kuralları ihlali veya moderasyon kısıtı nedeniyle giriş yapılamaz.");
            return View(model);
        }

        await _users.TouchLastLoginAsync(user.UserId);
        var principal = ClaimsPrincipalExtensions.ToClaimsPrincipal(
            user, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        TempData["Success"] = $"Hoş geldin, {user.Username}! ({user.RoleName})";
        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            return Redirect(model.ReturnUrl);

        return RedirectToAction("Index", "Questions");
    }

    [HttpGet]
    public async Task<IActionResult> Register()
    {
        ViewBag.Departments = await _lookups.GetDepartmentsAsync();
        return View(new RegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        var (isValidPwd, pwdError) = _passwords.ValidatePasswordComplexity(model.Password);
        if (!isValidPwd)
        {
            ModelState.AddModelError(nameof(model.Password), pwdError!);
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Departments = await _lookups.GetDepartmentsAsync();
            return View(model);
        }

        try
        {
            var hash = _passwords.HashPassword(model.Password);
            var newUserId = await _users.RegisterStudentAsync(model, hash);
            var created = await _users.FindByIdAsync(newUserId);

            if (created is not null)
            {
                var principal = ClaimsPrincipalExtensions.ToClaimsPrincipal(
                    created, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
            }

            TempData["Success"] = created?.IsEduVerified == true
                ? "Kaydınız tamamlandı ve kurumsal .edu.tr öğrenci e-postanız otomatik doğrulandı!"
                : "Kaydınız başarıyla oluşturuldu!";
            return RedirectToAction("Index", "Questions");
        }
        catch (PostgresException ex) when (ex.SqlState == "23505")
        {
            ModelState.AddModelError(string.Empty, "Bu kullanıcı adı veya e-posta adresi zaten kullanımda (UNIQUE kısıtı).");
            ViewBag.Departments = await _lookups.GetDepartmentsAsync();
            return View(model);
        }
    }

    [Authorize]
    [HttpGet]
    public IActionResult ChangePassword() => View(new ChangePasswordViewModel());

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        var (isValidPwd, pwdError) = _passwords.ValidatePasswordComplexity(model.NewPassword);
        if (!isValidPwd)
            ModelState.AddModelError(nameof(model.NewPassword), pwdError!);

        if (!ModelState.IsValid)
            return View(model);

        var userId = User.GetUserId()!.Value;
        var user = await _users.FindByIdAsync(userId);
        if (user is null || !_passwords.VerifyPassword(model.CurrentPassword, user.PasswordHash))
        {
            ModelState.AddModelError(nameof(model.CurrentPassword), "Mevcut parolanız hatalı.");
            return View(model);
        }

        var newHash = _passwords.HashPassword(model.NewPassword);
        await _users.UpdatePasswordHashAsync(userId, newHash);
        TempData["Success"] = "Parolanız güvenlik politikasına uygun olarak güncellendi.";
        return RedirectToAction("Index", "Profile");
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["Success"] = "Oturumunuz güvenli şekilde kapatıldı.";
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();
}
