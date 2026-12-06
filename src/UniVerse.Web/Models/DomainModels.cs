using System.ComponentModel.DataAnnotations;

namespace UniVerse.Web.Models;

// =============================================================================
// 1. KİMLİK DOĞRULAMA VE KULLANICI MODELLERİ
// =============================================================================

public record UserSessionDto(
    long UserId,
    string Username,
    string Email,
    string RoleCode,
    string RoleName,
    int DepartmentId,
    string DepartmentName,
    int UniversityId,
    string UniversityName,
    short CityId,
    string CityName,
    bool IsEduVerified,
    int ReputationPoints,
    string AccountStatus,
    string PasswordHash
);

public class LoginViewModel
{
    [Required(ErrorMessage = "Kullanıcı adı veya e-posta zorunludur.")]
    public string UsernameOrEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Parola zorunludur.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}

public class RegisterViewModel
{
    [Required(ErrorMessage = "Ad Soyad zorunludur.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Ad Soyad 3-100 karakter olmalıdır.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
    [StringLength(40, MinimumLength = 3, ErrorMessage = "Kullanıcı adı en az 3 karakter olmalıdır.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta adresi zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Akademik bölüm seçimi zorunludur.")]
    public int DepartmentId { get; set; }

    public short? GradeYear { get; set; } = 1;
    public string? AccommodationType { get; set; } = "KYK";

    [Required(ErrorMessage = "Parola zorunludur.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Parola tekrarı zorunludur.")]
    [Compare(nameof(Password), ErrorMessage = "Parolalar birbiriyle eşleşmiyor.")]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class ChangePasswordViewModel
{
    [Required(ErrorMessage = "Mevcut parola zorunludur.")]
    [DataType(DataType.Password)]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yeni parola zorunludur.")]
    [DataType(DataType.Password)]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yeni parola tekrarı zorunludur.")]
    [Compare(nameof(NewPassword), ErrorMessage = "Yeni parolalar eşleşmiyor.")]
    [DataType(DataType.Password)]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}

// =============================================================================
// 2. 1:1 PROFİL, ROZET, İTİBAR VE UYARI SİCİLİ MODELLERİ
// =============================================================================

public record BadgeItem(
    short BadgeId,
    string BadgeCode,
    string BadgeName,
    string BadgeTier,
    int MinReputation,
    string Description,
    DateTimeOffset? AwardedAt
);

public record ReputationLogItem(
    long LogId,
    int PointsDelta,
    string ReasonCode,
    long? SourceQuestionId,
    long? SourceAnswerId,
    DateTimeOffset CreatedAt
);

public record UserWarningItem(
    short WarningSeqNo,
    string ModeratorUsername,
    string WarningReason,
    int PenaltyPoints,
    DateTimeOffset? ExpiresAt,
    DateTimeOffset CreatedAt
);

public class UserProfilePageViewModel
{
    public long UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string RoleCode { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public short? GradeYear { get; set; }
    public string? AccommodationType { get; set; }
    public string? Bio { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public string UniversityName { get; set; } = string.Empty;
    public string CityName { get; set; } = string.Empty;
    public bool IsEduVerified { get; set; }
    public int ReputationPoints { get; set; }
    public string TrustLevel { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
    public bool IsOwnProfile { get; set; }

    public List<BadgeItem> Badges { get; set; } = new();
    public List<ReputationLogItem> ReputationLogs { get; set; } = new();
    public List<QuestionFeedItem> BookmarkedQuestions { get; set; } = new();
    public List<QuestionFeedItem> AskedQuestions { get; set; } = new();
    public List<UserWarningItem> Warnings { get; set; } = new();
}

public class EditProfileViewModel
{
    [Required(ErrorMessage = "Ad Soyad zorunludur.")]
    [StringLength(100, MinimumLength = 3)]
    public string FullName { get; set; } = string.Empty;

    [Range(0, 6, ErrorMessage = "Sınıf düzeyi 0 (Hazırlık) ile 6 arasında olmalıdır.")]
    public short? GradeYear { get; set; }

    public string? AccommodationType { get; set; }

    [StringLength(500, ErrorMessage = "Biyografi en fazla 500 karakter olabilir.")]
    public string? Bio { get; set; }

    [Required]
    public int DepartmentId { get; set; }
}

// =============================================================================
// 3. SORU, CEVAP, ARAMA VE REVİZYON MODELLERİ
// =============================================================================

public class QuestionFeedItem
{
    public long QuestionId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string BodyExcerpt { get; set; } = string.Empty;
    public string ScopeType { get; set; } = "GENERAL";
    public string ScopeLabel { get; set; } = string.Empty;
    public short CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public long AuthorId { get; set; }
    public string AuthorUsername { get; set; } = string.Empty;
    public bool AuthorIsVerified { get; set; }
    public string AuthorUniversity { get; set; } = string.Empty;
    public string AuthorCity { get; set; } = string.Empty;
    public int ViewCount { get; set; }
    public bool IsResolved { get; set; }
    public int VoteScore { get; set; }
    public int AnswerCount { get; set; }
    public string[] Tags { get; set; } = Array.Empty<string>();
    public DateTimeOffset CreatedAt { get; set; }
    public float RelevanceRank { get; set; }
}

public class QuestionSearchFilter
{
    public string? Query { get; set; }
    public string? ScopeType { get; set; }
    public short? CityId { get; set; }
    public int? UniversityId { get; set; }
    public int? DepartmentId { get; set; }
    public short? CategoryId { get; set; }
    public string? TagSlug { get; set; }
    public bool? OnlyResolved { get; set; }
}

public class AnswerItem
{
    public long AnswerId { get; set; }
    public long QuestionId { get; set; }
    public long AuthorId { get; set; }
    public string AuthorUsername { get; set; } = string.Empty;
    public bool AuthorIsVerified { get; set; }
    public string AuthorUniversity { get; set; } = string.Empty;
    public string AuthorTrustLevel { get; set; } = string.Empty;
    public long? ParentAnswerId { get; set; }
    public string Body { get; set; } = string.Empty;
    public bool IsAccepted { get; set; }
    public int VoteScore { get; set; }
    public short? CurrentUserVote { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public record QuestionRevisionItem(
    int RevisionNo,
    string EditorUsername,
    string OldTitle,
    string OldBody,
    string? EditReason,
    DateTimeOffset EditedAt
);

public class QuestionDetailViewModel
{
    public long QuestionId { get; set; }
    public long AuthorId { get; set; }
    public string AuthorUsername { get; set; } = string.Empty;
    public bool AuthorIsVerified { get; set; }
    public string AuthorUniversity { get; set; } = string.Empty;
    public string AuthorDepartment { get; set; } = string.Empty;
    public string AuthorTrustLevel { get; set; } = string.Empty;
    public short CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string ScopeType { get; set; } = "GENERAL";
    public string ScopeLabel { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public int ViewCount { get; set; }
    public bool IsResolved { get; set; }
    public string Status { get; set; } = "PUBLISHED";
    public int VoteScore { get; set; }
    public short? CurrentUserVote { get; set; }
    public bool IsBookmarked { get; set; }
    public string[] Tags { get; set; } = Array.Empty<string>();
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public List<AnswerItem> Answers { get; set; } = new();
    public List<QuestionRevisionItem> Revisions { get; set; } = new();
}

public class CreateQuestionViewModel
{
    [Required(ErrorMessage = "Soru başlığı zorunludur.")]
    [StringLength(200, MinimumLength = 10, ErrorMessage = "Başlık 10 ile 200 karakter arasında olmalıdır.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soru detayı zorunludur.")]
    [MinLength(20, ErrorMessage = "Soru detayı en az 20 karakter olmalıdır.")]
    public string Body { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kategori seçimi zorunludur.")]
    public short CategoryId { get; set; }

    [Required]
    public string ScopeType { get; set; } = "GENERAL";

    public short? TargetCityId { get; set; }
    public int? TargetUniversityId { get; set; }
    public int? TargetDepartmentId { get; set; }

    public string? TagsCsv { get; set; }
}

public class EditQuestionViewModel
{
    public long QuestionId { get; set; }

    [Required(ErrorMessage = "Soru başlığı zorunludur.")]
    [StringLength(200, MinimumLength = 10, ErrorMessage = "Başlık 10 ile 200 karakter arasında olmalıdır.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soru detayı zorunludur.")]
    [MinLength(20, ErrorMessage = "Soru detayı en az 20 karakter olmalıdır.")]
    public string Body { get; set; } = string.Empty;

    [Required]
    public short CategoryId { get; set; }
}

// =============================================================================
// 4. LİDERLİK TABLOSU, MODERASYON VE YÖNETİM (ADMIN CRUD) MODELLERİ
// =============================================================================

public record UniversityLeaderboardItem(
    int UniversityId,
    string UniversityName,
    string UniversityType,
    string CityName,
    int TotalStudents,
    int TotalQuestionsAsked,
    int ResolvedQuestions,
    decimal ResolutionRatePct,
    long TotalReputation
);

public record ModerationQueueItem(
    long ReportId,
    string ReasonCategory,
    string ReportDescription,
    DateTimeOffset ReportedAt,
    string ReporterUsername,
    string TargetType,
    long TargetId,
    string TargetPreview,
    long OffenderUserId,
    string OffenderUsername,
    string OffenderStatus,
    int ActiveWarningCount
);

public record ResolvedReportItem(
    long ReportId,
    string ReasonCategory,
    string Status,
    string ModeratorUsername,
    string? ResolutionNote,
    DateTimeOffset? ResolvedAt
);

public record CityItem(short CityId, short PlateCode, string CityName, string RegionName);

public record UniversityItem(
    int UniversityId,
    short CityId,
    string CityName,
    string UniversityName,
    string UniversityType,
    string EmailDomain,
    short? FoundedYear,
    bool IsActive
);

public record DepartmentOptionItem(
    int DepartmentId,
    int UniversityId,
    string UniversityName,
    string CityName,
    string FacultyName,
    string DepartmentName,
    string DegreeLevel,
    string EmailDomain
);

public record CategoryItem(
    short CategoryId,
    short? ParentCategoryId,
    string? ParentCategoryName,
    string CategoryName,
    string Slug,
    string? IconName,
    string? Description,
    short DisplayOrder
);

public record AdminUserItem(
    long UserId,
    string Username,
    string Email,
    string RoleCode,
    string UniversityName,
    string DepartmentName,
    bool IsEduVerified,
    int ReputationPoints,
    string AccountStatus,
    DateTimeOffset CreatedAt
);

public class AdminDashboardViewModel
{
    public List<CityItem> Cities { get; set; } = new();
    public List<UniversityItem> Universities { get; set; } = new();
    public List<DepartmentOptionItem> Departments { get; set; } = new();
    public List<CategoryItem> Categories { get; set; } = new();
    public List<AdminUserItem> Users { get; set; } = new();
    public List<BadgeItem> Badges { get; set; } = new();
}
