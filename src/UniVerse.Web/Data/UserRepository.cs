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
    /// ACID Transaction (users + 1:1 user_profiles) ile yeni öğrenci kaydı oluşturur.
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
                INSERT INTO users (role_id, department_id, username, email, password_hash, is_edu_verified)
                VALUES (
                    (SELECT role_id FROM roles WHERE role_code = 'STUDENT'),
                    @deptId, @username, @email, @hash, @verified
                )
                RETURNING user_id;";

            long newUserId;
            await using (var userCmd = new NpgsqlCommand(insertUserSql, conn, tx))
            {
                userCmd.Parameters.AddWithValue("deptId", model.DepartmentId);
                userCmd.Parameters.AddWithValue("username", model.Username.Trim());
                userCmd.Parameters.AddWithValue("email", cleanEmail);
                userCmd.Parameters.AddWithValue("hash", passwordHash);
                userCmd.Parameters.AddWithValue("verified", isEduVerified);
                newUserId = Convert.ToInt64(await userCmd.ExecuteScalarAsync());
            }

            await tx.SaveAsync("sp_user_profile_creation");

            const string insertProfileSql = @"
                INSERT INTO user_profiles (user_id, full_name, grade_year, accommodation_type)
                VALUES (@uId, @fullName, @grade, @acc);";
            await using (var profCmd = new NpgsqlCommand(insertProfileSql, conn, tx))
            {
                profCmd.Parameters.AddWithValue("uId", newUserId);
                profCmd.Parameters.AddWithValue("fullName", model.FullName.Trim());
                profCmd.Parameters.AddWithValue("grade", (object?)model.GradeYear ?? DBNull.Value);
                profCmd.Parameters.AddWithValue("acc", (object?)model.AccommodationType ?? DBNull.Value);
                await profCmd.ExecuteNonQueryAsync();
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
                   COALESCE(up.full_name, u.username), up.grade_year, up.accommodation_type, up.bio,
                   d.department_name, uni.university_name, c.city_name,
                   u.is_edu_verified, u.reputation_points,
                   fn_calculate_user_trust_level(u.user_id) AS trust_level,
                   u.created_at
            FROM users u
            JOIN roles r ON r.role_id = u.role_id
            JOIN departments d ON d.department_id = u.department_id
            JOIN universities uni ON uni.university_id = d.university_id
            JOIN cities c ON c.city_id = uni.city_id
            LEFT JOIN user_profiles up ON up.user_id = u.user_id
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
                GradeYear = r.IsDBNull(6) ? null : r.GetInt16(6),
                AccommodationType = r.IsDBNull(7) ? null : r.GetString(7),
                Bio = r.IsDBNull(8) ? null : r.GetString(8),
                DepartmentName = r.GetString(9),
                UniversityName = r.GetString(10),
                CityName = r.GetString(11),
                IsEduVerified = r.GetBoolean(12),
                ReputationPoints = r.GetInt32(13),
                TrustLevel = r.GetString(14),
                CreatedAt = r.GetFieldValue<DateTimeOffset>(15),
                IsOwnProfile = viewerUserId == targetUserId
            };
        }

        // Kazanılan Rozetler (M:N user_badges)
        const string badgesSql = @"
            SELECT b.badge_id, b.badge_code, b.badge_name, b.badge_tier, b.min_reputation, b.description, ub.awarded_at
            FROM user_badges ub
            JOIN badges b ON b.badge_id = ub.badge_id
            WHERE ub.user_id = @uId
            ORDER BY b.min_reputation DESC;";
        await using (var cmd = new NpgsqlCommand(badgesSql, conn))
        {
            cmd.Parameters.AddWithValue("uId", targetUserId);
            await using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                vm.Badges.Add(new BadgeItem(
                    r.GetInt16(0), r.GetString(1), r.GetString(2), r.GetString(3),
                    r.GetInt32(4), r.GetString(5), r.GetFieldValue<DateTimeOffset>(6)));
            }
        }

        // Son İtibar Puanı Hareketleri
        const string repSql = @"
            SELECT log_id, points_delta, reason_code, source_question_id, source_answer_id, created_at
            FROM reputation_logs
            WHERE user_id = @uId
            ORDER BY created_at DESC
            LIMIT 15;";
        await using (var cmd = new NpgsqlCommand(repSql, conn))
        {
            cmd.Parameters.AddWithValue("uId", targetUserId);
            await using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                vm.ReputationLogs.Add(new ReputationLogItem(
                    r.GetInt64(0),
                    r.GetInt32(1),
                    r.GetString(2),
                    r.IsDBNull(3) ? null : r.GetInt64(3),
                    r.IsDBNull(4) ? null : r.GetInt64(4),
                    r.GetFieldValue<DateTimeOffset>(5)));
            }
        }

        // Kullanıcının Sorduğu Sorular
        const string askedSql = @"
            SELECT question_id, title, body_excerpt, scope_type, scope_label, category_id, category_name,
                   author_id, author_username, author_is_verified, author_university, author_city,
                   view_count, is_resolved, vote_score, answer_count, tags, created_at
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

        // Kendi profiline bakıyorsa Favori Sorular (M:N) ve Uyarı Sicili (Zayıf Varlık #2)
        if (vm.IsOwnProfile)
        {
            const string bookSql = @"
                SELECT v.question_id, v.title, v.body_excerpt, v.scope_type, v.scope_label, v.category_id, v.category_name,
                       v.author_id, v.author_username, v.author_is_verified, v.author_university, v.author_city,
                       v.view_count, v.is_resolved, v.vote_score, v.answer_count, v.tags, v.created_at
                FROM question_bookmarks qb
                JOIN vw_question_feed_detailed v ON v.question_id = qb.question_id
                WHERE qb.user_id = @uId AND v.status = 'PUBLISHED'
                ORDER BY qb.created_at DESC;";
            await using (var cmd = new NpgsqlCommand(bookSql, conn))
            {
                cmd.Parameters.AddWithValue("uId", targetUserId);
                await using var r = await cmd.ExecuteReaderAsync();
                while (await r.ReadAsync())
                {
                    vm.BookmarkedQuestions.Add(QuestionRepository.MapFeedRow(r));
                }
            }

            const string warnSql = @"
                SELECT uw.warning_seq_no, m.username, uw.warning_reason, uw.penalty_points, uw.expires_at, uw.created_at
                FROM user_warnings uw
                JOIN users m ON m.user_id = uw.moderator_id
                WHERE uw.user_id = @uId
                ORDER BY uw.warning_seq_no DESC;";
            await using (var cmd = new NpgsqlCommand(warnSql, conn))
            {
                cmd.Parameters.AddWithValue("uId", targetUserId);
                await using var r = await cmd.ExecuteReaderAsync();
                while (await r.ReadAsync())
                {
                    vm.Warnings.Add(new UserWarningItem(
                        r.GetInt16(0),
                        r.GetString(1),
                        r.GetString(2),
                        r.GetInt32(3),
                        r.IsDBNull(4) ? null : r.GetFieldValue<DateTimeOffset>(4),
                        r.GetFieldValue<DateTimeOffset>(5)));
                }
            }
        }

        return vm;
    }

    public async Task<EditProfileViewModel?> GetEditProfileAsync(long userId)
    {
        await using var conn = await _db.OpenConnectionAsync();
        const string sql = @"
            SELECT COALESCE(up.full_name, u.username), up.grade_year, up.accommodation_type, up.bio, u.department_id
            FROM users u
            LEFT JOIN user_profiles up ON up.user_id = u.user_id
            WHERE u.user_id = @uId;";
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("uId", userId);
        await using var r = await cmd.ExecuteReaderAsync();
        if (!await r.ReadAsync()) return null;

        return new EditProfileViewModel
        {
            FullName = r.GetString(0),
            GradeYear = r.IsDBNull(1) ? null : r.GetInt16(1),
            AccommodationType = r.IsDBNull(2) ? null : r.GetString(2),
            Bio = r.IsDBNull(3) ? null : r.GetString(3),
            DepartmentId = r.GetInt32(4)
        };
    }

    public async Task UpdateProfileAsync(long userId, EditProfileViewModel model)
    {
        await using var conn = await _db.OpenConnectionAsync();
        await using var tx = await conn.BeginTransactionAsync();

        await using (var uCmd = new NpgsqlCommand(
            "UPDATE users SET department_id = @deptId WHERE user_id = @uId;", conn, tx))
        {
            uCmd.Parameters.AddWithValue("uId", userId);
            uCmd.Parameters.AddWithValue("deptId", model.DepartmentId);
            await uCmd.ExecuteNonQueryAsync();
        }

        const string upsertProfileSql = @"
            INSERT INTO user_profiles (user_id, full_name, grade_year, accommodation_type, bio, updated_at)
            VALUES (@uId, @fullName, @grade, @acc, @bio, NOW())
            ON CONFLICT (user_id) DO UPDATE
            SET full_name = EXCLUDED.full_name,
                grade_year = EXCLUDED.grade_year,
                accommodation_type = EXCLUDED.accommodation_type,
                bio = EXCLUDED.bio,
                updated_at = NOW();";

        await using (var pCmd = new NpgsqlCommand(upsertProfileSql, conn, tx))
        {
            pCmd.Parameters.AddWithValue("uId", userId);
            pCmd.Parameters.AddWithValue("fullName", model.FullName.Trim());
            pCmd.Parameters.AddWithValue("grade", (object?)model.GradeYear ?? DBNull.Value);
            pCmd.Parameters.AddWithValue("acc", string.IsNullOrWhiteSpace(model.AccommodationType) ? DBNull.Value : model.AccommodationType);
            pCmd.Parameters.AddWithValue("bio", string.IsNullOrWhiteSpace(model.Bio) ? DBNull.Value : model.Bio.Trim());
            await pCmd.ExecuteNonQueryAsync();
        }

        await tx.CommitAsync();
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
