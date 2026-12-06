using Npgsql;
using NpgsqlTypes;
using UniVerse.Web.Models;

namespace UniVerse.Web.Data;

public class ModerationRepository
{
    private readonly DbConnectionFactory _db;

    public ModerationRepository(DbConnectionFactory db) => _db = db;

    public async Task CreateReportAsync(
        long reporterId,
        long? targetQuestionId,
        long? targetAnswerId,
        string reasonCategory,
        string description)
    {
        await using var conn = await _db.OpenConnectionAsync();
        const string sql = @"
            INSERT INTO moderation_reports (reporter_id, target_question_id, target_answer_id, reason_category, description)
            VALUES (@repId, @qId, @aId, @reason, @desc);";
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("repId", reporterId);
        cmd.Parameters.AddWithValue("qId", (object?)targetQuestionId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("aId", (object?)targetAnswerId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("reason", reasonCategory);
        cmd.Parameters.AddWithValue("desc", description.Trim());
        await cmd.ExecuteNonQueryAsync();
    }

    /// <summary>
    /// VIEW: vw_moderation_queue üzerinden bekleyen şikayetleri listeler.
    /// </summary>
    public async Task<List<ModerationQueueItem>> GetPendingQueueAsync()
    {
        var list = new List<ModerationQueueItem>();
        await using var conn = await _db.OpenConnectionAsync();
        const string sql = @"
            SELECT report_id, reason_category, report_description, reported_at,
                   reporter_username, target_type, target_id, target_preview,
                   offender_user_id, offender_username, offender_status, active_warning_count
            FROM vw_moderation_queue;";
        await using var cmd = new NpgsqlCommand(sql, conn);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
        {
            list.Add(new ModerationQueueItem(
                r.GetInt64(0),
                r.GetString(1),
                r.GetString(2),
                r.GetFieldValue<DateTimeOffset>(3),
                r.GetString(4),
                r.GetString(5),
                r.GetInt64(6),
                r.GetString(7),
                r.GetInt64(8),
                r.GetString(9),
                r.GetString(10),
                r.GetInt32(11)));
        }
        return list;
    }

    public async Task<List<ResolvedReportItem>> GetRecentResolvedReportsAsync()
    {
        var list = new List<ResolvedReportItem>();
        await using var conn = await _db.OpenConnectionAsync();
        const string sql = @"
            SELECT mr.report_id, mr.reason_category, mr.status, COALESCE(u.username, '-'),
                   mr.resolution_note, mr.resolved_at
            FROM moderation_reports mr
            LEFT JOIN users u ON u.user_id = mr.reviewed_by
            WHERE mr.status <> 'PENDING'
            ORDER BY mr.resolved_at DESC NULLS LAST
            LIMIT 15;";
        await using var cmd = new NpgsqlCommand(sql, conn);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
        {
            list.Add(new ResolvedReportItem(
                r.GetInt64(0),
                r.GetString(1),
                r.GetString(2),
                r.GetString(3),
                r.IsDBNull(4) ? null : r.GetString(4),
                r.IsDBNull(5) ? null : r.GetFieldValue<DateTimeOffset>(5)));
        }
        return list;
    }

    /// <summary>
    /// STORED PROCEDURE: sp_resolve_moderation_report çağrısı.
    /// </summary>
    public async Task ResolveReportAsync(
        long reportId,
        long moderatorId,
        string decision,
        string resolutionNote,
        int penaltyPoints)
    {
        await using var conn = await _db.OpenConnectionAsync();
        await using var tx = await conn.BeginTransactionAsync();
        try
        {
            const string sql = @"
                CALL sp_resolve_moderation_report(
                    @repId, @modId, @decision, @note, @penalty, 90
                );";
            await using var cmd = new NpgsqlCommand(sql, conn, tx);
            cmd.Parameters.Add(new NpgsqlParameter("repId", NpgsqlDbType.Bigint) { Value = reportId });
            cmd.Parameters.Add(new NpgsqlParameter("modId", NpgsqlDbType.Bigint) { Value = moderatorId });
            cmd.Parameters.Add(new NpgsqlParameter("decision", NpgsqlDbType.Varchar) { Value = decision });
            cmd.Parameters.Add(new NpgsqlParameter("note", NpgsqlDbType.Varchar) { Value = resolutionNote.Trim() });
            cmd.Parameters.Add(new NpgsqlParameter("penalty", NpgsqlDbType.Integer) { Value = penaltyPoints });
            await cmd.ExecuteNonQueryAsync();
            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }
}
