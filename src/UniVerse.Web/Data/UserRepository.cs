using Npgsql;
using NpgsqlTypes;
using UniVerse.Web.Models;

namespace UniVerse.Web.Data;

public class UserRepository
{
    private readonly DbConnectionFactory _db;

    public UserRepository(DbConnectionFactory db) => _db = db;

    public async Task<UserSessionDto?> FindByUsernameOrEmailAsync(string usernameOrEmail)
    {
        await using var conn = await _db.OpenConnectionAsync();
        const string sql = @"
            SELECT u.user_id, u.username, u.email, r.role_code, r.role_name,
                   d.department_id, d.department_name, uni.university_id, uni.university_name,
                   c.city_id, c.city_name, u.is_edu_verified, u.reputation_points,
                   u.account_status, u.password_hash
            FROM users u
            JOIN roles r ON r.role_id = u.role_id
            JOIN departments d ON d.department_id = u.department_id
            JOIN universities uni ON uni.university_id = d.university_id
            JOIN cities c ON c.city_id = uni.city_id
            WHERE LOWER(u.username) = LOWER(@ident) OR LOWER(u.email) = LOWER(@ident)
            LIMIT 1;";
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("ident", usernameOrEmail.Trim());
        await using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return null;

        return new UserSessionDto(
            reader.GetInt64(0),
            reader.GetString(1),
            reader.GetString(2),
            reader.GetString(3),
            reader.GetString(4),
            reader.GetInt32(5),
            reader.GetString(6),
            reader.GetInt32(7),
            reader.GetString(8),
            reader.GetInt16(9),
            reader.GetString(10),
            reader.GetBoolean(11),
            reader.GetInt32(12),
            reader.GetString(13),
            reader.GetString(14));
    }

    public async Task<UserSessionDto?> FindByIdAsync(long userId)
    {
        await using var conn = await _db.OpenConnectionAsync();
        const string sql = @"
            SELECT u.user_id, u.username, u.email, r.role_code, r.role_name,
                   d.department_id, d.department_name, uni.university_id, uni.university_name,
                   c.city_id, c.city_name, u.is_edu_verified, u.reputation_points,
                   u.account_status, u.password_hash
            FROM users u
            JOIN roles r ON r.role_id = u.role_id
            JOIN departments d ON d.department_id = u.department_id
            JOIN universities uni ON uni.university_id = d.university_id
            JOIN cities c ON c.city_id = uni.city_id
            WHERE u.user_id = @id;";
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("id", userId);
        await using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return null;

        return new UserSessionDto(
            reader.GetInt64(0),
            reader.GetString(1),
            reader.GetString(2),
            reader.GetString(3),
            reader.GetString(4),
            reader.GetInt32(5),
            reader.GetString(6),
            reader.GetInt32(7),
            reader.GetString(8),
            reader.GetInt16(9),
            reader.GetString(10),
            reader.GetBoolean(11),
            reader.GetInt32(12),
            reader.GetString(13),
            reader.GetString(14));
    }

    public async Task TouchLastLoginAsync(long userId)
    {
        await using var conn = await _db.OpenConnectionAsync();
        await using var cmd = new NpgsqlCommand(
            "UPDATE users SET last_login_at = NOW() WHERE user_id = @id;", conn);
        cmd.Parameters.AddWithValue("id", userId);
        await cmd.ExecuteNonQueryAsync();
    }

    /// <summary>
    /// Yeni öğrenci kaydı oluşturur.
    /// E-posta uzantısı üniversitenin email_domain alanı ile eşleşirse is_edu_verified = TRUE atanır.
    /// </summary>
    public async Task<long> RegisterStudentAsync(RegisterViewModel model, string passwordHash)
    {
        await using var conn = await _db.OpenConnectionAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            const string domainSql = @"
                SELECT u.email_domain
                FROM departments d
                JOIN universities u ON u.university_id = d.university_id
                WHERE d.department_id = @deptId;";
            string? uniDomain;
            await using (var domainCmd = new NpgsqlCommand(domainSql, conn, tx))
            {
                domainCmd.Parameters.AddWithValue("deptId", model.DepartmentId);
                uniDomain = (await domainCmd.ExecuteScalarAsync())?.ToString();
            }

            var cleanEmail = model.Email.Trim().ToLowerInvariant();
            var isEduVerified = !string.IsNullOrWhiteSpace(uniDomain) &&
                                (cleanEmail.EndsWith("@" + uniDomain.ToLowerInvariant()) ||
                                 cleanEmail.EndsWith(".edu.tr"));

            const string insertUserSql = @"
                INSERT INTO users (role_id, department_id, username, full_name, email, password_hash, is_edu_verified)
                VALUES (
                    (SELECT role_id FROM roles WHERE role_code = 'STUDENT'),
                    @deptId, @username, @fullName, @email, @hash, @verified
                )
                RETURNING user_id;";

            long newUserId;
            await using (var userCmd = new NpgsqlCommand(insertUserSql, conn, tx))
            {
                userCmd.Parameters.AddWithValue("deptId", model.DepartmentId);
                userCmd.Parameters.AddWithValue("username", model.Username.Trim());
                userCmd.Parameters.AddWithValue("fullName", model.FullName.Trim());
                userCmd.Parameters.AddWithValue("email", cleanEmail);
                userCmd.Parameters.AddWithValue("hash", passwordHash);
                userCmd.Parameters.AddWithValue("verified", isEduVerified);
                newUserId = Convert.ToInt64(await userCmd.ExecuteScalarAsync());
            }

            await tx.CommitAsync();
            return newUserId;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task UpdatePasswordHashAsync(long userId, string newHash)
    {
        await using var conn = await _db.OpenConnectionAsync();
        await using var cmd = new NpgsqlCommand(
            "UPDATE users SET password_hash = @hash WHERE user_id = @id;", conn);
        cmd.Parameters.AddWithValue("id", userId);
        cmd.Parameters.AddWithValue("hash", newHash);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<UserProfilePageViewModel?> GetProfilePageAsync(long targetUserId, long? viewerUserId)
    {
        await using var conn = await _db.OpenConnectionAsync();
        const string headerSql = @"
            SELECT u.user_id, u.username, u.email, r.role_code, r.role_name,
                   u.full_name, u.bio,
                   d.department_name, uni.university_name, c.city_name,
                   u.is_edu_verified, u.reputation_points,
                   fn_calculate_user_trust_level(u.user_id) AS trust_level,
                   u.created_at
            FROM users u
            JOIN roles r ON r.role_id = u.role_id
            JOIN departments d ON d.department_id = u.department_id
            JOIN universities uni ON uni.university_id = d.university_id
            JOIN cities c ON c.city_id = uni.city_id
            WHERE u.user_id = @uId;";

        UserProfilePageViewModel vm;
        await using (var cmd = new NpgsqlCommand(headerSql, conn))
        {
            cmd.Parameters.AddWithValue("uId", targetUserId);
            await using var r = await cmd.ExecuteReaderAsync();
            if (!await r.ReadAsync()) return null;

            vm = new UserProfilePageViewModel
            {
                UserId = r.GetInt64(0),
                Username = r.GetString(1),
                Email = r.GetString(2),
                RoleCode = r.GetString(3),
                RoleName = r.GetString(4),
                FullName = r.GetString(5),
                Bio = r.IsDBNull(6) ? null : r.GetString(6),
                DepartmentName = r.GetString(7),
                UniversityName = r.GetString(8),
                CityName = r.GetString(9),
                IsEduVerified = r.GetBoolean(10),
                ReputationPoints = r.GetInt32(11),
                TrustLevel = r.GetString(12),
                CreatedAt = r.GetFieldValue<DateTimeOffset>(13),
                IsOwnProfile = viewerUserId == targetUserId
            };
        }

        // Kullanıcının Sorduğu Sorular
        const string askedSql = @"
            SELECT question_id, title, body_excerpt, scope_type, scope_label, category_id, category_name,
                   author_id, author_username, author_is_verified, author_university, author_city,
                   view_count, is_resolved, vote_score, answer_count, created_at
            FROM vw_question_feed_detailed
            WHERE author_id = @uId AND status <> 'HIDDEN'
            ORDER BY created_at DESC
            LIMIT 10;";
        await using (var cmd = new NpgsqlCommand(askedSql, conn))
        {
            cmd.Parameters.AddWithValue("uId", targetUserId);
            await using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                vm.AskedQuestions.Add(QuestionRepository.MapFeedRow(r));
            }
        }

        return vm;
    }

    public async Task<EditProfileViewModel?> GetEditProfileAsync(long userId)
    {
        await using var conn = await _db.OpenConnectionAsync();
        const string sql = @"
            SELECT full_name, bio, department_id
            FROM users
            WHERE user_id = @uId;";
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("uId", userId);
        await using var r = await cmd.ExecuteReaderAsync();
        if (!await r.ReadAsync()) return null;

        return new EditProfileViewModel
        {
            FullName = r.GetString(0),
            Bio = r.IsDBNull(1) ? null : r.GetString(1),
            DepartmentId = r.GetInt32(2)
        };
    }

    public async Task UpdateProfileAsync(long userId, EditProfileViewModel model)
    {
        await using var conn = await _db.OpenConnectionAsync();
        const string sql = @"
            UPDATE users
            SET full_name = @fullName,
                bio = @bio,
                department_id = @deptId
            WHERE user_id = @uId;";
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("uId", userId);
        cmd.Parameters.AddWithValue("fullName", model.FullName.Trim());
        cmd.Parameters.AddWithValue("bio", string.IsNullOrWhiteSpace(model.Bio) ? DBNull.Value : model.Bio.Trim());
        cmd.Parameters.AddWithValue("deptId", model.DepartmentId);
        await cmd.ExecuteNonQueryAsync();
    }

    // Admin kullanıcı yönetimi
    public async Task<List<AdminUserItem>> GetAllUsersForAdminAsync()
    {
        var list = new List<AdminUserItem>();
        await using var conn = await _db.OpenConnectionAsync();
        const string sql = @"
            SELECT u.user_id, u.username, u.email, r.role_code, uni.university_name,
                   d.department_name, u.is_edu_verified, u.reputation_points, u.account_status, u.created_at
            FROM users u
            JOIN roles r ON r.role_id = u.role_id
            JOIN departments d ON d.department_id = u.department_id
            JOIN universities uni ON uni.university_id = d.university_id
            ORDER BY u.created_at DESC;";
        await using var cmd = new NpgsqlCommand(sql, conn);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
        {
            list.Add(new AdminUserItem(
                r.GetInt64(0), r.GetString(1), r.GetString(2), r.GetString(3),
                r.GetString(4), r.GetString(5), r.GetBoolean(6),
                r.GetInt32(7), r.GetString(8), r.GetFieldValue<DateTimeOffset>(9)));
        }
        return list;
    }

    public async Task UpdateUserRoleAndStatusAsync(long userId, string roleCode, string accountStatus)
    {
        await using var conn = await _db.OpenConnectionAsync();
        const string sql = @"
            UPDATE users
            SET role_id = (SELECT role_id FROM roles WHERE role_code = @role),
                account_status = @status
            WHERE user_id = @uId;";
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("uId", userId);
        cmd.Parameters.AddWithValue("role", roleCode);
        cmd.Parameters.AddWithValue("status", accountStatus);
        await cmd.ExecuteNonQueryAsync();
    }
}
