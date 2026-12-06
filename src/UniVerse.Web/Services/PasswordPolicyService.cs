using System.Security.Claims;
using UniVerse.Web.Models;

namespace UniVerse.Web.Services;

public class PasswordPolicyService
{
    /// <summary>
    /// Rubrik: "Kullanıcı Paneli ve Şifre Kontrolü (5p)"
    /// En az 8 karakter, 1 büyük harf, 1 küçük harf ve 1 rakam zorunluluğunu denetler.
    /// </summary>
    public (bool IsValid, string? ErrorMessage) ValidatePasswordComplexity(string password)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
            return (false, "Parola en az 8 karakter uzunluğunda olmalıdır.");

        if (!password.Any(char.IsUpper))
            return (false, "Parola en az bir büyük harf (A-Z) içermelidir.");

        if (!password.Any(char.IsLower))
            return (false, "Parola en az bir küçük harf (a-z) içermelidir.");

        if (!password.Any(char.IsDigit))
            return (false, "Parola en az bir rakam (0-9) içermelidir.");

        return (true, null);
    }

    public string HashPassword(string rawPassword)
        => BCrypt.Net.BCrypt.HashPassword(rawPassword, workFactor: 11);

    public bool VerifyPassword(string rawPassword, string passwordHash)
    {
        try
        {
            return BCrypt.Net.BCrypt.Verify(rawPassword, passwordHash);
        }
        catch
        {
            return false;
        }
    }
}

public static class ClaimsPrincipalExtensions
{
    public static long? GetUserId(this ClaimsPrincipal user)
    {
        var val = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return long.TryParse(val, out var id) ? id : null;
    }

    public static string GetRoleCode(this ClaimsPrincipal user)
        => user.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

    public static bool IsModeratorOrAdmin(this ClaimsPrincipal user)
        => user.IsInRole("ADMIN") || user.IsInRole("MODERATOR");

    public static short? GetCityId(this ClaimsPrincipal user)
        => short.TryParse(user.FindFirstValue("CityId"), out var id) ? id : null;

    public static int? GetUniversityId(this ClaimsPrincipal user)
        => int.TryParse(user.FindFirstValue("UniversityId"), out var id) ? id : null;

    public static int? GetDepartmentId(this ClaimsPrincipal user)
        => int.TryParse(user.FindFirstValue("DepartmentId"), out var id) ? id : null;

    public static ClaimsPrincipal ToClaimsPrincipal(UserSessionDto dto, string authScheme)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, dto.UserId.ToString()),
            new(ClaimTypes.Name, dto.Username),
            new(ClaimTypes.Email, dto.Email),
            new(ClaimTypes.Role, dto.RoleCode),
            new("RoleName", dto.RoleName),
            new("CityId", dto.CityId.ToString()),
            new("CityName", dto.CityName),
            new("UniversityId", dto.UniversityId.ToString()),
            new("UniversityName", dto.UniversityName),
            new("DepartmentId", dto.DepartmentId.ToString()),
            new("DepartmentName", dto.DepartmentName),
            new("IsEduVerified", dto.IsEduVerified.ToString())
        };

        return new ClaimsPrincipal(new ClaimsIdentity(claims, authScheme));
    }
}
