using Npgsql;
using NpgsqlTypes;
using UniVerse.Web.Models;

namespace UniVerse.Web.Data;

public class QuestionRepository
{
    private readonly DbConnectionFactory _db;

    public QuestionRepository(DbConnectionFactory db) => _db = db;

    internal static QuestionFeedItem MapFeedRow(NpgsqlDataReader r)
    {
        return new QuestionFeedItem
        {
            QuestionId = r.GetInt64(0),
            Title = r.GetString(1),
            BodyExcerpt = r.GetString(2),
            ScopeType = r.GetString(3),
            ScopeLabel = r.IsDBNull(4) ? "Tüm Üniversiteler" : r.GetString(4),
            CategoryId = r.GetInt16(5),
            CategoryName = r.GetString(6),
            AuthorId = r.GetInt64(7),
            AuthorUsername = r.GetString(8),
            AuthorIsVerified = r.GetBoolean(9),
            AuthorUniversity = r.GetString(10),
            AuthorCity = r.GetString(11),
            ViewCount = r.GetInt32(12),
            IsResolved = r.GetBoolean(13),
            VoteScore = r.GetInt32(14),
            AnswerCount = r.GetInt32(15),
            Tags = r.IsDBNull(16) ? Array.Empty<string>() : r.GetFieldValue<string[]>(16),
            CreatedAt = r.GetFieldValue<DateTimeOffset>(17)
        };
    }

    /// <summary>
    /// VIEW: vw_question_feed_detailed üzerinden ana akış ve kapsam sekmelerini listeler.
    /// </summary>
    public async Task<List<QuestionFeedItem>> GetFeedAsync(
        string? scopeTab = null,
        short? userCityId = null,
        int? userUniversityId = null,
        int? userDepartmentId = null,
        short? categoryId = null)
    {
        var list = new List<QuestionFeedItem>();
        await using var conn = await _db.OpenConnectionAsync();

        var where = "WHERE status = 'PUBLISHED'";
        if (scopeTab == "MY_CITY" && userCityId.HasValue)
            where += " AND scope_type = 'CITY' AND target_city_id = @cityId";
        else if (scopeTab == "MY_UNI" && userUniversityId.HasValue)
            where += " AND scope_type = 'UNIVERSITY' AND target_university_id = @uniId";
        else if (scopeTab == "MY_DEPT" && userDepartmentId.HasValue)
            where += " AND scope_type = 'DEPARTMENT' AND target_department_id = @deptId";
        else if (scopeTab == "GENERAL")
            where += " AND scope_type = 'GENERAL'";
        else if (scopeTab == "UNRESOLVED")
            where += " AND is_resolved = FALSE";

        if (categoryId.HasValue)
            where += " AND category_id = @catId";

        var sql = $@"
            SELECT question_id, title, body_excerpt, scope_type, scope_label, category_id, category_name,
                   author_id, author_username, author_is_verified, author_university, author_city,
                   view_count, is_resolved, vote_score, answer_count, tags, created_at
            FROM vw_question_feed_detailed
            {where}
            ORDER BY created_at DESC
            LIMIT 40;";

        await using var cmd = new NpgsqlCommand(sql, conn);
        if (userCityId.HasValue) cmd.Parameters.AddWithValue("cityId", userCityId.Value);
        if (userUniversityId.HasValue) cmd.Parameters.AddWithValue("uniId", userUniversityId.Value);
        if (userDepartmentId.HasValue) cmd.Parameters.AddWithValue("deptId", userDepartmentId.Value);
        if (categoryId.HasValue) cmd.Parameters.AddWithValue("catId", categoryId.Value);

        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
        {
            list.Add(MapFeedRow(r));
        }
        return list;
    }

    /// <summary>
    /// FUNCTION: fn_search_questions üzerinden Türkçe Tam Metin Arama (GIN Index) ve çoklu filtre sorgusu.
    /// </summary>
    public async Task<List<QuestionFeedItem>> SearchQuestionsAsync(QuestionSearchFilter f)
    {
        var list = new List<QuestionFeedItem>();
        await using var conn = await _db.OpenConnectionAsync();
        const string sql = @"
            SELECT question_id, title, body_excerpt, scope_type, scope_label,
                   category_name, author_username, vote_score, answer_count,
                   is_resolved, created_at, relevance_rank
            FROM fn_search_questions(
                @q, @scope, @cityId, @uniId, @deptId, @catId, @tagSlug, @onlyResolved, 50, 0
            );";

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.Add(new NpgsqlParameter("q", NpgsqlDbType.Text) { Value = string.IsNullOrWhiteSpace(f.Query) ? DBNull.Value : f.Query.Trim() });
        cmd.Parameters.Add(new NpgsqlParameter("scope", NpgsqlDbType.Varchar) { Value = string.IsNullOrWhiteSpace(f.ScopeType) ? DBNull.Value : f.ScopeType });
        cmd.Parameters.Add(new NpgsqlParameter("cityId", NpgsqlDbType.Smallint) { Value = (object?)f.CityId ?? DBNull.Value });
        cmd.Parameters.Add(new NpgsqlParameter("uniId", NpgsqlDbType.Integer) { Value = (object?)f.UniversityId ?? DBNull.Value });
        cmd.Parameters.Add(new NpgsqlParameter("deptId", NpgsqlDbType.Integer) { Value = (object?)f.DepartmentId ?? DBNull.Value });
        cmd.Parameters.Add(new NpgsqlParameter("catId", NpgsqlDbType.Smallint) { Value = (object?)f.CategoryId ?? DBNull.Value });
        cmd.Parameters.Add(new NpgsqlParameter("tagSlug", NpgsqlDbType.Varchar) { Value = string.IsNullOrWhiteSpace(f.TagSlug) ? DBNull.Value : f.TagSlug.Trim() });
        cmd.Parameters.Add(new NpgsqlParameter("onlyResolved", NpgsqlDbType.Boolean) { Value = (object?)f.OnlyResolved ?? DBNull.Value });

        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
        {
            list.Add(new QuestionFeedItem
            {
                QuestionId = r.GetInt64(0),
                Title = r.GetString(1),
                BodyExcerpt = r.GetString(2),
                ScopeType = r.GetString(3),
                ScopeLabel = r.IsDBNull(4) ? "Tüm Üniversiteler" : r.GetString(4),
                CategoryName = r.GetString(5),
                AuthorUsername = r.GetString(6),
                VoteScore = r.GetInt32(7),
                AnswerCount = r.GetInt32(8),
                IsResolved = r.GetBoolean(9),
                CreatedAt = r.GetFieldValue<DateTimeOffset>(10),
                RelevanceRank = r.GetFloat(11)
            });
        }
        return list;
    }

    public async Task<QuestionDetailViewModel?> GetDetailAsync(long questionId, long? currentUserId, bool incrementView = true)
    {
        await using var conn = await _db.OpenConnectionAsync();

        if (incrementView)
        {
            await using var vCmd = new NpgsqlCommand(
                "UPDATE questions SET view_count = view_count + 1 WHERE question_id = @id;", conn);
            vCmd.Parameters.AddWithValue("id", questionId);
            await vCmd.ExecuteNonQueryAsync();
        }

        const string qSql = @"
            SELECT q.question_id, q.author_id, v.author_username, v.author_is_verified,
                   v.author_university, ad.department_name,
                   fn_calculate_user_trust_level(q.author_id),
                   q.category_id, v.category_name, q.scope_type, v.scope_label,
                   q.title, q.body, q.view_count, q.is_resolved, q.status,
                   v.vote_score, v.tags, q.created_at, q.updated_at,
                   (SELECT vote_value FROM votes WHERE question_id = q.question_id AND voter_id = @viewerId LIMIT 1),
                   EXISTS(SELECT 1 FROM question_bookmarks WHERE question_id = q.question_id AND user_id = @viewerId)
            FROM questions q
            JOIN vw_question_feed_detailed v ON v.question_id = q.question_id
            JOIN users u ON u.user_id = q.author_id
            JOIN departments ad ON ad.department_id = u.department_id
            WHERE q.question_id = @id;";

        QuestionDetailViewModel vm;
        await using (var cmd = new NpgsqlCommand(qSql, conn))
        {
            cmd.Parameters.AddWithValue("id", questionId);
            cmd.Parameters.Add(new NpgsqlParameter("viewerId", NpgsqlDbType.Bigint) { Value = (object?)currentUserId ?? DBNull.Value });
            await using var r = await cmd.ExecuteReaderAsync();
            if (!await r.ReadAsync()) return null;

            vm = new QuestionDetailViewModel
            {
                QuestionId = r.GetInt64(0),
                AuthorId = r.GetInt64(1),
                AuthorUsername = r.GetString(2),
                AuthorIsVerified = r.GetBoolean(3),
                AuthorUniversity = r.GetString(4),
                AuthorDepartment = r.GetString(5),
                AuthorTrustLevel = r.GetString(6),
                CategoryId = r.GetInt16(7),
                CategoryName = r.GetString(8),
                ScopeType = r.GetString(9),
                ScopeLabel = r.IsDBNull(10) ? "Tüm Üniversiteler" : r.GetString(10),
                Title = r.GetString(11),
                Body = r.GetString(12),
                ViewCount = r.GetInt32(13),
                IsResolved = r.GetBoolean(14),
                Status = r.GetString(15),
                VoteScore = r.GetInt32(16),
                Tags = r.IsDBNull(17) ? Array.Empty<string>() : r.GetFieldValue<string[]>(17),
                CreatedAt = r.GetFieldValue<DateTimeOffset>(18),
                UpdatedAt = r.GetFieldValue<DateTimeOffset>(19),
                CurrentUserVote = r.IsDBNull(20) ? null : r.GetInt16(20),
                IsBookmarked = !r.IsDBNull(21) && r.GetBoolean(21)
            };
        }

        // Cevaplar ve Alt Yanıtlar
        const string aSql = @"
            SELECT a.answer_id, a.question_id, a.author_id, u.username, u.is_edu_verified,
                   uni.university_name, fn_calculate_user_trust_level(a.author_id),
                   a.parent_answer_id, a.body, a.is_accepted,
                   COALESCE((SELECT SUM(vote_value)::INTEGER FROM votes WHERE answer_id = a.answer_id), 0) AS net_score,
                   (SELECT vote_value FROM votes WHERE answer_id = a.answer_id AND voter_id = @viewerId LIMIT 1),
                   a.created_at
            FROM answers a
            JOIN users u ON u.user_id = a.author_id
            JOIN departments d ON d.department_id = u.department_id
            JOIN universities uni ON uni.university_id = d.university_id
            WHERE a.question_id = @qId AND a.status = 'PUBLISHED'
            ORDER BY a.is_accepted DESC, net_score DESC, a.created_at ASC;";

        await using (var cmd = new NpgsqlCommand(aSql, conn))
        {
            cmd.Parameters.AddWithValue("qId", questionId);
            cmd.Parameters.Add(new NpgsqlParameter("viewerId", NpgsqlDbType.Bigint) { Value = (object?)currentUserId ?? DBNull.Value });
            await using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                vm.Answers.Add(new AnswerItem
                {
                    AnswerId = r.GetInt64(0),
                    QuestionId = r.GetInt64(1),
                    AuthorId = r.GetInt64(2),
                    AuthorUsername = r.GetString(3),
                    AuthorIsVerified = r.GetBoolean(4),
                    AuthorUniversity = r.GetString(5),
                    AuthorTrustLevel = r.GetString(6),
                    ParentAnswerId = r.IsDBNull(7) ? null : r.GetInt64(7),
                    Body = r.GetString(8),
                    IsAccepted = r.GetBoolean(9),
                    VoteScore = r.GetInt32(10),
                    CurrentUserVote = r.IsDBNull(11) ? null : r.GetInt16(11),
                    CreatedAt = r.GetFieldValue<DateTimeOffset>(12)
                });
            }
        }

        // Zayıf Varlık #1: question_revisions (Trigger ile otomatik arşivlenen sürüm geçmişi)
        const string revSql = @"
            SELECT qr.revision_no, u.username, qr.old_title, qr.old_body, qr.edit_reason, qr.edited_at
            FROM question_revisions qr
            JOIN users u ON u.user_id = qr.editor_id
            WHERE qr.question_id = @qId
            ORDER BY qr.revision_no DESC;";

        await using (var cmd = new NpgsqlCommand(revSql, conn))
        {
            cmd.Parameters.AddWithValue("qId", questionId);
            await using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                vm.Revisions.Add(new QuestionRevisionItem(
                    r.GetInt32(0),
                    r.GetString(1),
                    r.GetString(2),
                    r.GetString(3),
                    r.IsDBNull(4) ? null : r.GetString(4),
                    r.GetFieldValue<DateTimeOffset>(5)));
            }
        }

        return vm;
    }

    /// <summary>
    /// STORED PROCEDURE: sp_create_question_with_tags çağrısı.
    /// </summary>
    public async Task<long> CreateWithTagsAsync(long authorId, CreateQuestionViewModel m)
    {
        var tags = string.IsNullOrWhiteSpace(m.TagsCsv)
            ? Array.Empty<string>()
            : m.TagsCsv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        short? cityId = m.ScopeType == "CITY" ? m.TargetCityId : null;
        int? uniId = m.ScopeType == "UNIVERSITY" ? m.TargetUniversityId : null;
        int? deptId = m.ScopeType == "DEPARTMENT" ? m.TargetDepartmentId : null;

        await using var conn = await _db.OpenConnectionAsync();
        await using var tx = await conn.BeginTransactionAsync();

        const string sql = @"
            CALL sp_create_question_with_tags(
                @authorId, @catId, @scope, @cityId, @uniId, @deptId, @title, @body, @tags, NULL
            );";

        await using var cmd = new NpgsqlCommand(sql, conn, tx);
        cmd.Parameters.Add(new NpgsqlParameter("authorId", NpgsqlDbType.Bigint) { Value = authorId });
        cmd.Parameters.Add(new NpgsqlParameter("catId", NpgsqlDbType.Smallint) { Value = m.CategoryId });
        cmd.Parameters.Add(new NpgsqlParameter("scope", NpgsqlDbType.Varchar) { Value = m.ScopeType });
        cmd.Parameters.Add(new NpgsqlParameter("cityId", NpgsqlDbType.Smallint) { Value = (object?)cityId ?? DBNull.Value });
        cmd.Parameters.Add(new NpgsqlParameter("uniId", NpgsqlDbType.Integer) { Value = (object?)uniId ?? DBNull.Value });
        cmd.Parameters.Add(new NpgsqlParameter("deptId", NpgsqlDbType.Integer) { Value = (object?)deptId ?? DBNull.Value });
        cmd.Parameters.Add(new NpgsqlParameter("title", NpgsqlDbType.Varchar) { Value = m.Title.Trim() });
        cmd.Parameters.Add(new NpgsqlParameter("body", NpgsqlDbType.Text) { Value = m.Body.Trim() });
        cmd.Parameters.Add(new NpgsqlParameter("tags", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = tags });

        var newId = Convert.ToInt64(await cmd.ExecuteScalarAsync());
        await tx.CommitAsync();
        return newId;
    }

    /// <summary>
    /// Soru güncelleme — PostgreSQL tarafında trg_log_question_revision Trigger'ını otomatik ateşler!
    /// </summary>
    public async Task<bool> UpdateQuestionAsync(EditQuestionViewModel m, long actorId, bool isModeratorOrAdmin)
    {
        await using var conn = await _db.OpenConnectionAsync();
        var sql = @"
            UPDATE questions
            SET title = @title, body = @body, category_id = @catId
            WHERE question_id = @qId" + (isModeratorOrAdmin ? ";" : " AND author_id = @actorId;");

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("qId", m.QuestionId);
        cmd.Parameters.AddWithValue("title", m.Title.Trim());
        cmd.Parameters.AddWithValue("body", m.Body.Trim());
        cmd.Parameters.AddWithValue("catId", m.CategoryId);
        if (!isModeratorOrAdmin) cmd.Parameters.AddWithValue("actorId", actorId);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> DeleteQuestionAsync(long questionId, long actorId, bool isModeratorOrAdmin)
    {
        await using var conn = await _db.OpenConnectionAsync();
        var sql = "DELETE FROM questions WHERE question_id = @qId" +
                  (isModeratorOrAdmin ? ";" : " AND author_id = @actorId;");
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("qId", questionId);
        if (!isModeratorOrAdmin) cmd.Parameters.AddWithValue("actorId", actorId);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task AddAnswerAsync(long questionId, long authorId, string body, long? parentAnswerId)
    {
        await using var conn = await _db.OpenConnectionAsync();
        const string sql = @"
            INSERT INTO answers (question_id, author_id, parent_answer_id, body)
            VALUES (@qId, @authorId, @parentId, @body);";
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("qId", questionId);
        cmd.Parameters.AddWithValue("authorId", authorId);
        cmd.Parameters.AddWithValue("parentId", (object?)parentAnswerId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("body", body.Trim());
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<bool> DeleteAnswerAsync(long answerId, long actorId, bool isModeratorOrAdmin)
    {
        await using var conn = await _db.OpenConnectionAsync();
        var sql = "DELETE FROM answers WHERE answer_id = @aId" +
                  (isModeratorOrAdmin ? ";" : " AND author_id = @actorId;");
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("aId", answerId);
        if (!isModeratorOrAdmin) cmd.Parameters.AddWithValue("actorId", actorId);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    /// <summary>
    /// STORED PROCEDURE + ACID TRANSACTION: sp_accept_best_answer çağrısı.
    /// </summary>
    public async Task AcceptBestAnswerAsync(long questionId, long answerId, long actorUserId)
    {
        await using var conn = await _db.OpenConnectionAsync();
        await using var tx = await conn.BeginTransactionAsync();
        try
        {
            await using var cmd = new NpgsqlCommand(
                "CALL sp_accept_best_answer(@qId, @aId, @actorId);", conn, tx);
            cmd.Parameters.Add(new NpgsqlParameter("qId", NpgsqlDbType.Bigint) { Value = questionId });
            cmd.Parameters.Add(new NpgsqlParameter("aId", NpgsqlDbType.Bigint) { Value = answerId });
            cmd.Parameters.Add(new NpgsqlParameter("actorId", NpgsqlDbType.Bigint) { Value = actorUserId });
            await cmd.ExecuteNonQueryAsync();
            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    /// <summary>
    /// Oylama işlemi — trg_validate_vote_rules, trg_vote_reputation_effect ve
    /// trg_sync_user_reputation_and_badges tetikleyicilerini çalıştırır!
    /// </summary>
    public async Task CastOrToggleVoteAsync(long voterId, long? questionId, long? answerId, short voteValue)
    {
        await using var conn = await _db.OpenConnectionAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            var findSql = questionId.HasValue
                ? "SELECT vote_id, vote_value FROM votes WHERE voter_id = @vId AND question_id = @tId;"
                : "SELECT vote_id, vote_value FROM votes WHERE voter_id = @vId AND answer_id = @tId;";

            long? existingVoteId = null;
            short? existingVal = null;

            await using (var findCmd = new NpgsqlCommand(findSql, conn, tx))
            {
                findCmd.Parameters.AddWithValue("vId", voterId);
                findCmd.Parameters.AddWithValue("tId", questionId ?? answerId!.Value);
                await using var r = await findCmd.ExecuteReaderAsync();
                if (await r.ReadAsync())
                {
                    existingVoteId = r.GetInt64(0);
                    existingVal = r.GetInt16(1);
                }
            }

            if (existingVoteId.HasValue)
            {
                if (existingVal == voteValue)
                {
                    // Aynı oya tekrar basıldıysa oyu geri çek (DELETE Trigger çalışır)
                    await using var delCmd = new NpgsqlCommand(
                        "DELETE FROM votes WHERE vote_id = @id;", conn, tx);
                    delCmd.Parameters.AddWithValue("id", existingVoteId.Value);
                    await delCmd.ExecuteNonQueryAsync();
                }
                else
                {
                    // Oy yönünü değiştir (+1 <-> -1) (UPDATE Trigger çalışır)
                    await using var updCmd = new NpgsqlCommand(
                        "UPDATE votes SET vote_value = @val WHERE vote_id = @id;", conn, tx);
                    updCmd.Parameters.AddWithValue("val", voteValue);
                    updCmd.Parameters.AddWithValue("id", existingVoteId.Value);
                    await updCmd.ExecuteNonQueryAsync();
                }
            }
            else
            {
                // Yeni oy ekle (INSERT Trigger çalışır; öz-oylama ise veritabanı engeller)
                const string insSql = @"
                    INSERT INTO votes (voter_id, question_id, answer_id, vote_value)
                    VALUES (@vId, @qId, @aId, @val);";
                await using var insCmd = new NpgsqlCommand(insSql, conn, tx);
                insCmd.Parameters.AddWithValue("vId", voterId);
                insCmd.Parameters.AddWithValue("qId", (object?)questionId ?? DBNull.Value);
                insCmd.Parameters.AddWithValue("aId", (object?)answerId ?? DBNull.Value);
                insCmd.Parameters.AddWithValue("val", voteValue);
                await insCmd.ExecuteNonQueryAsync();
            }

            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task<bool> ToggleBookmarkAsync(long userId, long questionId)
    {
        await using var conn = await _db.OpenConnectionAsync();
        await using var delCmd = new NpgsqlCommand(
            "DELETE FROM question_bookmarks WHERE user_id = @uId AND question_id = @qId;", conn);
        delCmd.Parameters.AddWithValue("uId", userId);
        delCmd.Parameters.AddWithValue("qId", questionId);
        var deleted = await delCmd.ExecuteNonQueryAsync();
        if (deleted > 0) return false;

        await using var insCmd = new NpgsqlCommand(
            "INSERT INTO question_bookmarks (user_id, question_id) VALUES (@uId, @qId) ON CONFLICT DO NOTHING;", conn);
        insCmd.Parameters.AddWithValue("uId", userId);
        insCmd.Parameters.AddWithValue("qId", questionId);
        await insCmd.ExecuteNonQueryAsync();
        return true;
    }

    /// <summary>
    /// VIEW: vw_university_help_leaderboard sorgusu.
    /// </summary>
    public async Task<List<UniversityLeaderboardItem>> GetLeaderboardAsync()
    {
        var list = new List<UniversityLeaderboardItem>();
        await using var conn = await _db.OpenConnectionAsync();
        const string sql = @"
            SELECT university_id, university_name, university_type, city_name,
                   total_students, total_questions_asked, resolved_questions,
                   resolution_rate_pct, total_reputation
            FROM vw_university_help_leaderboard;";
        await using var cmd = new NpgsqlCommand(sql, conn);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
        {
            list.Add(new UniversityLeaderboardItem(
                r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3),
                r.GetInt32(4), r.GetInt32(5), r.GetInt32(6),
                r.GetDecimal(7), r.GetInt64(8)));
        }
        return list;
    }
}
