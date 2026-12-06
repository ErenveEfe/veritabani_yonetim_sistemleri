-- =============================================================================
-- PROJE ADI : UniVerse - Üniversite Öğrencileri Soru-Cevap ve Yardımlaşma Platformu
-- DERS      : BMT-311 Veri Tabanı Yönetim Sistemleri (Şube 2)
-- VTYS      : PostgreSQL 16+
-- DOSYA     : 02_indexes_and_views.sql (Performans İndeksleri ve Arayüz Görünümleri)
-- =============================================================================

BEGIN;

-- =============================================================================
-- BÖLÜM 1: İNDEKSLER (INDEXES)
-- =============================================================================

-- 1.1. Kısmi Tekil İndeks (Partial Unique Index):
--      Her soruda en fazla BİR adet kabul edilmiş (is_accepted = TRUE) cevap olabilir.
CREATE UNIQUE INDEX IF NOT EXISTS uq_answers_one_accepted_per_question
    ON answers (question_id)
    WHERE is_accepted = TRUE;

-- 1.2. Kısmi Tekil İndeksler:
--      Bir kullanıcı aynı soruya veya aynı cevaba yalnızca bir kez oy verebilir.
CREATE UNIQUE INDEX IF NOT EXISTS uq_votes_user_question
    ON votes (voter_id, question_id)
    WHERE question_id IS NOT NULL;

CREATE UNIQUE INDEX IF NOT EXISTS uq_votes_user_answer
    ON votes (voter_id, answer_id)
    WHERE answer_id IS NOT NULL;

-- 1.3. GIN İndeksi (Türkçe Tam Metin Arama - Uygulama Rubriği: Arama 5 Puan):
--      Soru başlığı ve metni üzerinde morfolojik Türkçe tam metin aramasını hızlandırır.
CREATE INDEX IF NOT EXISTS idx_questions_fts_tr
    ON questions
    USING GIN (to_tsvector('turkish', title || ' ' || body));

-- 1.4. Birleşik B-Tree İndeksi:
--      Ana akış ve kapsam sekmelerinde (Genel / Şehir / Üniversite / Bölüm) tarihe göre listeleme.
CREATE INDEX IF NOT EXISTS idx_questions_status_scope_created
    ON questions (status, scope_type, created_at DESC);

-- 1.5. Kapsam Hedefleme ve Foreign Key Performans İndeksleri:
CREATE INDEX IF NOT EXISTS idx_questions_target_city
    ON questions (target_city_id)
    WHERE target_city_id IS NOT NULL;

CREATE INDEX IF NOT EXISTS idx_questions_target_uni
    ON questions (target_university_id)
    WHERE target_university_id IS NOT NULL;

CREATE INDEX IF NOT EXISTS idx_questions_target_dept
    ON questions (target_department_id)
    WHERE target_department_id IS NOT NULL;

CREATE INDEX IF NOT EXISTS idx_answers_question_accepted_created
    ON answers (question_id, is_accepted DESC, created_at ASC);

CREATE INDEX IF NOT EXISTS idx_reputation_logs_user_created
    ON reputation_logs (user_id, created_at DESC);

-- 1.6. Kısmi İndeks (Partial Index - Moderatör Kuyruğu):
--      Yalnızca inceleme bekleyen ('PENDING') şikayetleri indeksleyerek kuyruk sorgusunu hafifletir.
CREATE INDEX IF NOT EXISTS idx_moderation_reports_pending
    ON moderation_reports (created_at ASC)
    WHERE status = 'PENDING';

-- =============================================================================
-- BÖLÜM 2: GÖRÜNÜMLER (VIEWS)
-- =============================================================================

-- -----------------------------------------------------------------------------
-- 2.1. VIEW: vw_question_feed_detailed
--      Amaç: Web arayüzündeki Ana Akış, Kategori ve Kampüs sayfalarının
--            soru kartlarını tek sorguda (3NF tablolardan türeterek) besler.
-- -----------------------------------------------------------------------------
CREATE OR REPLACE VIEW vw_question_feed_detailed AS
SELECT
    q.question_id,
    q.title,
    LEFT(q.body, 220) AS body_excerpt,
    q.scope_type,
    CASE q.scope_type
        WHEN 'GENERAL'    THEN 'Tüm Üniversiteler'
        WHEN 'CITY'       THEN tc.city_name
        WHEN 'UNIVERSITY' THEN tu.university_name
        WHEN 'DEPARTMENT' THEN td_uni.university_name || ' - ' || td.department_name
    END AS scope_label,
    q.target_city_id,
    q.target_university_id,
    q.target_department_id,
    c.category_id,
    c.category_name,
    c.slug AS category_slug,
    u.user_id AS author_id,
    u.username AS author_username,
    u.is_edu_verified AS author_is_verified,
    au.university_name AS author_university,
    ac.city_name AS author_city,
    q.view_count,
    q.is_resolved,
    q.status,
    q.created_at,
    q.updated_at,
    COALESCE(v_stats.net_score, 0) AS vote_score,
    COALESCE(a_stats.answer_count, 0) AS answer_count,
    COALESCE(t_stats.tag_names, ARRAY[]::TEXT[]) AS tags
FROM questions q
JOIN categories c        ON c.category_id    = q.category_id
JOIN users u             ON u.user_id        = q.author_id
JOIN departments ad      ON ad.department_id = u.department_id
JOIN universities au     ON au.university_id = ad.university_id
JOIN cities ac           ON ac.city_id       = au.city_id
LEFT JOIN cities tc      ON tc.city_id       = q.target_city_id
LEFT JOIN universities tu ON tu.university_id = q.target_university_id
LEFT JOIN departments td ON td.department_id = q.target_department_id
LEFT JOIN universities td_uni ON td_uni.university_id = td.university_id
LEFT JOIN (
    SELECT question_id, SUM(vote_value)::INTEGER AS net_score
    FROM votes
    WHERE question_id IS NOT NULL
    GROUP BY question_id
) v_stats ON v_stats.question_id = q.question_id
LEFT JOIN (
    SELECT question_id, COUNT(*)::INTEGER AS answer_count
    FROM answers
    WHERE status = 'PUBLISHED'
    GROUP BY question_id
) a_stats ON a_stats.question_id = q.question_id
LEFT JOIN (
    SELECT qt.question_id, ARRAY_AGG(t.tag_name ORDER BY t.tag_name) AS tag_names
    FROM question_tags qt
    JOIN tags t ON t.tag_id = qt.tag_id
    GROUP BY qt.question_id
) t_stats ON t_stats.question_id = q.question_id;

COMMENT ON VIEW vw_question_feed_detailed IS 'Ana akış ve listeleme ekranları için tüm ilişkisel detayları ve türetilmiş oy/cevap sayılarını birleştiren görünüm.';

-- -----------------------------------------------------------------------------
-- 2.2. VIEW: vw_university_help_leaderboard
--      Amaç: Admin ve İstatistik ekranında üniversitelerin yardımlaşma
--            etkinliğini, çözüm oranlarını ve toplam itibar puanlarını raporlar.
-- -----------------------------------------------------------------------------
CREATE OR REPLACE VIEW vw_university_help_leaderboard AS
SELECT
    uni.university_id,
    uni.university_name,
    uni.university_type,
    c.city_name,
    COALESCE(u_stats.total_students, 0) AS total_students,
    COALESCE(q_stats.total_questions_asked, 0) AS total_questions_asked,
    COALESCE(q_stats.resolved_questions, 0) AS resolved_questions,
    CASE
        WHEN COALESCE(q_stats.total_questions_asked, 0) = 0 THEN 0.00
        ELSE ROUND(
            (q_stats.resolved_questions::NUMERIC / q_stats.total_questions_asked::NUMERIC) * 100,
            2
        )
    END AS resolution_rate_pct,
    COALESCE(u_stats.total_reputation, 0) AS total_reputation
FROM universities uni
JOIN cities c ON c.city_id = uni.city_id
LEFT JOIN (
    SELECT
        d.university_id,
        COUNT(u.user_id)::INTEGER AS total_students,
        COALESCE(SUM(u.reputation_points), 0)::BIGINT AS total_reputation
    FROM departments d
    JOIN users u ON u.department_id = d.department_id
    GROUP BY d.university_id
) u_stats ON u_stats.university_id = uni.university_id
LEFT JOIN (
    SELECT
        d.university_id,
        COUNT(q.question_id)::INTEGER AS total_questions_asked,
        COUNT(q.question_id) FILTER (WHERE q.is_resolved = TRUE)::INTEGER AS resolved_questions
    FROM departments d
    JOIN users u ON u.department_id = d.department_id
    JOIN questions q ON q.author_id = u.user_id AND q.status <> 'HIDDEN'
    GROUP BY d.university_id
) q_stats ON q_stats.university_id = uni.university_id
ORDER BY total_reputation DESC, resolved_questions DESC;

COMMENT ON VIEW vw_university_help_leaderboard IS 'Üniversite bazlı aktif öğrenci, soru, çözüm oranı ve toplam itibar istatistikleri.';

-- -----------------------------------------------------------------------------
-- 2.3. VIEW: vw_moderation_queue
--      Amaç: Moderatör ve Admin panelinde bekleyen şikayetleri içerik özeti
--            ve içerik sahibinin mevcut aktif uyarı sayısıyla listeler.
-- -----------------------------------------------------------------------------
CREATE OR REPLACE VIEW vw_moderation_queue AS
SELECT
    mr.report_id,
    mr.reason_category,
    mr.description AS report_description,
    mr.created_at AS reported_at,
    rep_u.username AS reporter_username,
    CASE
        WHEN mr.target_question_id IS NOT NULL THEN 'QUESTION'
        ELSE 'ANSWER'
    END AS target_type,
    COALESCE(mr.target_question_id, mr.target_answer_id) AS target_id,
    CASE
        WHEN mr.target_question_id IS NOT NULL THEN q.title
        ELSE LEFT(a.body, 140)
    END AS target_preview,
    offender.user_id AS offender_user_id,
    offender.username AS offender_username,
    offender.account_status AS offender_status,
    (
        SELECT COUNT(*)::INTEGER
        FROM user_warnings uw
        WHERE uw.user_id = offender.user_id
          AND (uw.expires_at IS NULL OR uw.expires_at > NOW())
    ) AS active_warning_count
FROM moderation_reports mr
JOIN users rep_u ON rep_u.user_id = mr.reporter_id
LEFT JOIN questions q ON q.question_id = mr.target_question_id
LEFT JOIN answers a   ON a.answer_id   = mr.target_answer_id
JOIN users offender   ON offender.user_id = COALESCE(q.author_id, a.author_id)
WHERE mr.status = 'PENDING'
ORDER BY mr.created_at ASC;

COMMENT ON VIEW vw_moderation_queue IS 'Moderatör paneli için bekleyen şikayetler ve ihlal geçmişi özeti.';

COMMIT;
