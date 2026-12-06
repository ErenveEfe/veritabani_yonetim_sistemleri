-- =============================================================================
-- PROJE ADI : UniVerse - Üniversite Öğrencileri Soru-Cevap ve Yardımlaşma Platformu
-- DERS      : BMT-311 Veri Tabanı Yönetim Sistemleri (Şube 2)
-- VTYS      : PostgreSQL 16+ (PL/pgSQL)
-- DOSYA     : 03_functions_procedures_triggers.sql
--             (Fonksiyonlar, Saklı Yordamlar ve Tetikleyiciler)
-- =============================================================================

BEGIN;

-- =============================================================================
-- BÖLÜM 1: FONKSİYONLAR (FUNCTIONS)
-- =============================================================================

-- -----------------------------------------------------------------------------
-- 1.1. FUNCTION: fn_search_questions
--      Amaç: Web arayüzündeki Gelişmiş Arama ekranını (Rubrik: Arama 5 Puan)
--            Türkçe Tam Metin Arama (GIN Index) ve çoklu filtrelerle besler.
-- -----------------------------------------------------------------------------
CREATE OR REPLACE FUNCTION fn_search_questions(
    p_query         TEXT     DEFAULT NULL,
    p_scope_type    VARCHAR  DEFAULT NULL,
    p_city_id       SMALLINT DEFAULT NULL,
    p_university_id INTEGER  DEFAULT NULL,
    p_department_id INTEGER  DEFAULT NULL,
    p_category_id   SMALLINT DEFAULT NULL,
    p_tag_slug      VARCHAR  DEFAULT NULL,
    p_only_resolved BOOLEAN  DEFAULT NULL,
    p_limit         INTEGER  DEFAULT 20,
    p_offset        INTEGER  DEFAULT 0
)
RETURNS TABLE (
    question_id     BIGINT,
    title           VARCHAR(200),
    body_excerpt    TEXT,
    scope_type      VARCHAR(15),
    scope_label     TEXT,
    category_name   VARCHAR(80),
    author_username VARCHAR(40),
    vote_score      INTEGER,
    answer_count    INTEGER,
    is_resolved     BOOLEAN,
    created_at      TIMESTAMPTZ,
    relevance_rank  REAL
)
LANGUAGE plpgsql
STABLE
AS $$
DECLARE
    v_tsquery TSQUERY;
BEGIN
    IF p_query IS NOT NULL AND BTRIM(p_query) <> '' THEN
        v_tsquery := websearch_to_tsquery('turkish', BTRIM(p_query));
    END IF;

    RETURN QUERY
    SELECT
        v.question_id,
        v.title,
        v.body_excerpt,
        v.scope_type,
        v.scope_label,
        v.category_name,
        v.author_username,
        v.vote_score,
        v.answer_count,
        v.is_resolved,
        v.created_at,
        CASE
            WHEN v_tsquery IS NOT NULL THEN
                ts_rank(to_tsvector('turkish', q.title || ' ' || q.body), v_tsquery)
            ELSE 0.0::REAL
        END AS relevance_rank
    FROM vw_question_feed_detailed v
    JOIN questions q ON q.question_id = v.question_id
    WHERE v.status = 'PUBLISHED'
      AND (v_tsquery IS NULL OR to_tsvector('turkish', q.title || ' ' || q.body) @@ v_tsquery)
      AND (p_scope_type    IS NULL OR v.scope_type           = p_scope_type)
      AND (p_city_id       IS NULL OR v.target_city_id       = p_city_id)
      AND (p_university_id IS NULL OR v.target_university_id = p_university_id)
      AND (p_department_id IS NULL OR v.target_department_id = p_department_id)
      AND (p_category_id   IS NULL OR v.category_id          = p_category_id)
      AND (p_only_resolved IS NULL OR v.is_resolved          = p_only_resolved)
      AND (
          p_tag_slug IS NULL OR EXISTS (
              SELECT 1
              FROM question_tags qt
              JOIN tags t ON t.tag_id = qt.tag_id
              WHERE qt.question_id = v.question_id
                AND t.slug = LOWER(BTRIM(p_tag_slug))
          )
      )
    ORDER BY
        CASE WHEN v_tsquery IS NOT NULL THEN
            ts_rank(to_tsvector('turkish', q.title || ' ' || q.body), v_tsquery)
        ELSE 0.0 END DESC,
        v.vote_score DESC,
        v.created_at DESC
    LIMIT GREATEST(1, LEAST(p_limit, 100))
    OFFSET GREATEST(0, p_offset);
END;
$$;

-- -----------------------------------------------------------------------------
-- 1.2. FUNCTION: fn_calculate_user_trust_level
--      Amaç: Profil kartlarında öğrencinin güven düzeyini hesaplar.
-- -----------------------------------------------------------------------------
CREATE OR REPLACE FUNCTION fn_calculate_user_trust_level(p_user_id BIGINT)
RETURNS VARCHAR(30)
LANGUAGE plpgsql
STABLE
AS $$
DECLARE
    v_is_verified    BOOLEAN;
    v_reputation     INTEGER;
    v_status         VARCHAR(20);
    v_accepted_cnt   INTEGER;
    v_active_warns   INTEGER;
BEGIN
    SELECT u.is_edu_verified, u.reputation_points, u.account_status
    INTO v_is_verified, v_reputation, v_status
    FROM users u
    WHERE u.user_id = p_user_id;

    IF NOT FOUND THEN
        RETURN 'BILINMEYEN_KULLANICI';
    END IF;

    IF v_status IN ('SUSPENDED', 'BANNED') THEN
        RETURN 'KISITLI_HESAP';
    END IF;

    SELECT COUNT(*)::INTEGER INTO v_accepted_cnt
    FROM answers a
    WHERE a.author_id = p_user_id AND a.is_accepted = TRUE AND a.status = 'PUBLISHED';

    SELECT COUNT(*)::INTEGER INTO v_active_warns
    FROM user_warnings uw
    WHERE uw.user_id = p_user_id
      AND (uw.expires_at IS NULL OR uw.expires_at > NOW());

    IF v_active_warns >= 2 THEN
        RETURN 'DIKKAT_GEREKTIREN';
    ELSIF v_is_verified AND v_reputation >= 100 AND v_accepted_cnt >= 2 THEN
        RETURN 'KAMPUS_ELCISI';
    ELSIF v_is_verified AND v_reputation >= 40 THEN
        RETURN 'GUVENILIR_REHBER';
    ELSIF v_is_verified THEN
        RETURN 'DOGRULANMIS_OGRENCI';
    ELSE
        RETURN 'YENI_UYE';
    END IF;
END;
$$;

-- =============================================================================
-- BÖLÜM 2: TETİKLEYİCİLER (TRIGGERS) — Uygulama Rubriği: Trigger 5 Puan
-- =============================================================================

-- -----------------------------------------------------------------------------
-- 2.1. TRIGGER #1: trg_validate_vote_rules
--      Amaç: (1) Kullanıcının kendi sorusuna/cevabına oy vermesini engeller.
--            (2) Askıya alınmış veya yasaklı hesapların oy kullanmasını durdurur.
-- -----------------------------------------------------------------------------
CREATE OR REPLACE FUNCTION fn_trg_validate_vote_rules()
RETURNS TRIGGER
LANGUAGE plpgsql
AS $$
DECLARE
    v_voter_status VARCHAR(20);
    v_owner_id     BIGINT;
BEGIN
    SELECT account_status INTO v_voter_status
    FROM users
    WHERE user_id = NEW.voter_id;

    IF v_voter_status <> 'ACTIVE' THEN
        RAISE EXCEPTION 'Aktif olmayan hesaplar (durum: %) oy kullanamaz.', v_voter_status
            USING ERRCODE = 'P0001';
    END IF;

    IF NEW.question_id IS NOT NULL THEN
        SELECT author_id INTO v_owner_id FROM questions WHERE question_id = NEW.question_id;
    ELSE
        SELECT author_id INTO v_owner_id FROM answers WHERE answer_id = NEW.answer_id;
    END IF;

    IF v_owner_id = NEW.voter_id THEN
        RAISE EXCEPTION 'Kullanıcılar kendi sordukları sorulara veya kendi cevaplarına oy veremez.'
            USING ERRCODE = 'P0002';
    END IF;

    RETURN NEW;
END;
$$;

DROP TRIGGER IF EXISTS trg_validate_vote_rules ON votes;
CREATE TRIGGER trg_validate_vote_rules
    BEFORE INSERT OR UPDATE ON votes
    FOR EACH ROW
    EXECUTE FUNCTION fn_trg_validate_vote_rules();

-- -----------------------------------------------------------------------------
-- 2.2. TRIGGER #2: trg_vote_reputation_effect
--      Amaç: Oylama eklendiğinde, değiştirildiğinde (+1 <-> -1) veya silindiğinde
--            içerik sahibinin itibar puanı farkını reputation_logs tablosuna işler.
-- -----------------------------------------------------------------------------
CREATE OR REPLACE FUNCTION fn_trg_vote_reputation_effect()
RETURNS TRIGGER
LANGUAGE plpgsql
AS $$
DECLARE
    v_target_user_id BIGINT;
    v_q_id           BIGINT;
    v_a_id           BIGINT;
    v_old_pts        INTEGER := 0;
    v_new_pts        INTEGER := 0;
    v_delta          INTEGER := 0;
    v_reason         VARCHAR(40);
BEGIN
    v_q_id := COALESCE(NEW.question_id, OLD.question_id);
    v_a_id := COALESCE(NEW.answer_id,   OLD.answer_id);

    IF v_q_id IS NOT NULL THEN
        SELECT author_id INTO v_target_user_id FROM questions WHERE question_id = v_q_id;
    ELSE
        SELECT author_id INTO v_target_user_id FROM answers WHERE answer_id = v_a_id;
    END IF;

    -- İçerik CASCADE ile silindiyse işlem yapma
    IF v_target_user_id IS NULL THEN
        RETURN NULL;
    END IF;

    IF TG_OP IN ('UPDATE', 'DELETE') THEN
        v_old_pts := CASE
            WHEN OLD.question_id IS NOT NULL AND OLD.vote_value = 1  THEN 5
            WHEN OLD.question_id IS NOT NULL AND OLD.vote_value = -1 THEN -2
            WHEN OLD.answer_id   IS NOT NULL AND OLD.vote_value = 1  THEN 10
            WHEN OLD.answer_id   IS NOT NULL AND OLD.vote_value = -1 THEN -2
            ELSE 0
        END;
    END IF;

    IF TG_OP IN ('INSERT', 'UPDATE') THEN
        v_new_pts := CASE
            WHEN NEW.question_id IS NOT NULL AND NEW.vote_value = 1  THEN 5
            WHEN NEW.question_id IS NOT NULL AND NEW.vote_value = -1 THEN -2
            WHEN NEW.answer_id   IS NOT NULL AND NEW.vote_value = 1  THEN 10
            WHEN NEW.answer_id   IS NOT NULL AND NEW.vote_value = -1 THEN -2
            ELSE 0
        END;
    END IF;

    v_delta := v_new_pts - v_old_pts;

    IF v_delta <> 0 THEN
        v_reason := CASE
            WHEN TG_OP = 'DELETE' THEN 'VOTE_REVERTED'
            WHEN TG_OP = 'UPDATE' THEN 'VOTE_CHANGED'
            WHEN v_q_id IS NOT NULL AND NEW.vote_value = 1  THEN 'QUESTION_UPVOTE'
            WHEN v_q_id IS NOT NULL AND NEW.vote_value = -1 THEN 'QUESTION_DOWNVOTE'
            WHEN v_a_id IS NOT NULL AND NEW.vote_value = 1  THEN 'ANSWER_UPVOTE'
            ELSE 'ANSWER_DOWNVOTE'
        END;

        INSERT INTO reputation_logs (user_id, points_delta, reason_code, source_question_id, source_answer_id)
        VALUES (v_target_user_id, v_delta, v_reason, v_q_id, v_a_id);
    END IF;

    RETURN NULL;
END;
$$;

DROP TRIGGER IF EXISTS trg_vote_reputation_effect ON votes;
CREATE TRIGGER trg_vote_reputation_effect
    AFTER INSERT OR UPDATE OR DELETE ON votes
    FOR EACH ROW
    EXECUTE FUNCTION fn_trg_vote_reputation_effect();

-- -----------------------------------------------------------------------------
-- 2.3. TRIGGER #3: trg_sync_user_reputation_and_badges
--      Amaç: reputation_logs tablosuna her yeni kayıt eklendiğinde:
--            (1) users.reputation_points değerini 0'ın altına düşmeden günceller.
--            (2) Yeni puanla eşiği aşılan rozetleri user_badges tablosuna otomatik atar.
-- -----------------------------------------------------------------------------
CREATE OR REPLACE FUNCTION fn_trg_sync_user_reputation_and_badges()
RETURNS TRIGGER
LANGUAGE plpgsql
AS $$
DECLARE
    v_updated_rep INTEGER;
BEGIN
    UPDATE users
    SET reputation_points = GREATEST(0, reputation_points + NEW.points_delta)
    WHERE user_id = NEW.user_id
    RETURNING reputation_points INTO v_updated_rep;

    INSERT INTO user_badges (user_id, badge_id)
    SELECT NEW.user_id, b.badge_id
    FROM badges b
    WHERE b.min_reputation <= v_updated_rep
    ON CONFLICT (user_id, badge_id) DO NOTHING;

    RETURN NEW;
END;
$$;

DROP TRIGGER IF EXISTS trg_sync_user_reputation_and_badges ON reputation_logs;
CREATE TRIGGER trg_sync_user_reputation_and_badges
    AFTER INSERT ON reputation_logs
    FOR EACH ROW
    EXECUTE FUNCTION fn_trg_sync_user_reputation_and_badges();

-- -----------------------------------------------------------------------------
-- 2.4. TRIGGER #4: trg_log_question_revision (Zayıf Varlık Otomasyonu)
--      Amaç: Soru başlığı veya metni güncellendiğinde eski hali otomatik olarak
--            question_revisions zayıf varlık tablosuna ardışık revision_no ile yazar.
-- -----------------------------------------------------------------------------
CREATE OR REPLACE FUNCTION fn_trg_log_question_revision()
RETURNS TRIGGER
LANGUAGE plpgsql
AS $$
DECLARE
    v_next_rev INTEGER;
BEGIN
    IF (NEW.title IS DISTINCT FROM OLD.title) OR (NEW.body IS DISTINCT FROM OLD.body) THEN
        SELECT COALESCE(MAX(revision_no), 0) + 1
        INTO v_next_rev
        FROM question_revisions
        WHERE question_id = OLD.question_id;

        INSERT INTO question_revisions (
            question_id, revision_no, editor_id, old_title, old_body, edit_reason
        ) VALUES (
            OLD.question_id, v_next_rev, OLD.author_id, OLD.title, OLD.body,
            'Soru içeriği arayüz üzerinden güncellendi.'
        );

        NEW.updated_at := NOW();
    END IF;

    RETURN NEW;
END;
$$;

DROP TRIGGER IF EXISTS trg_log_question_revision ON questions;
CREATE TRIGGER trg_log_question_revision
    BEFORE UPDATE ON questions
    FOR EACH ROW
    EXECUTE FUNCTION fn_trg_log_question_revision();

-- =============================================================================
-- BÖLÜM 3: SAKLI YORDAMLAR (STORED PROCEDURES) — Uygulama Rubriği: Procedure 5 Puan
-- =============================================================================

-- -----------------------------------------------------------------------------
-- 3.1. PROCEDURE: sp_create_question_with_tags
--      Amaç: Yeni soruyu oluşturur, gelen etiketleri yoksa tags tablosuna ekler
--            ve question_tags ara tablosuna bağlayarak yeni question_id döndürür.
-- -----------------------------------------------------------------------------
CREATE OR REPLACE PROCEDURE sp_create_question_with_tags(
    IN  p_author_id            BIGINT,
    IN  p_category_id          SMALLINT,
    IN  p_scope_type           VARCHAR(15),
    IN  p_target_city_id       SMALLINT,
    IN  p_target_university_id INTEGER,
    IN  p_target_department_id INTEGER,
    IN  p_title                VARCHAR(200),
    IN  p_body                 TEXT,
    IN  p_tag_names            TEXT[],
    OUT p_new_question_id      BIGINT
)
LANGUAGE plpgsql
AS $$
DECLARE
    v_account_status VARCHAR(20);
    v_raw_tag        TEXT;
    v_clean_slug     VARCHAR(60);
    v_tag_id         INTEGER;
BEGIN
    SELECT account_status INTO v_account_status
    FROM users
    WHERE user_id = p_author_id;

    IF NOT FOUND THEN
        RAISE EXCEPTION 'Kullanıcı bulunamadı (user_id: %).', p_author_id;
    END IF;

    IF v_account_status <> 'ACTIVE' THEN
        RAISE EXCEPTION 'Hesabınız aktif olmadığı için (% ) yeni soru soramazsınız.', v_account_status;
    END IF;

    INSERT INTO questions (
        author_id, category_id, scope_type,
        target_city_id, target_university_id, target_department_id,
        title, body
    ) VALUES (
        p_author_id, p_category_id, p_scope_type,
        p_target_city_id, p_target_university_id, p_target_department_id,
        BTRIM(p_title), BTRIM(p_body)
    )
    RETURNING question_id INTO p_new_question_id;

    IF p_tag_names IS NOT NULL THEN
        FOREACH v_raw_tag IN ARRAY p_tag_names LOOP
            v_clean_slug := LOWER(REGEXP_REPLACE(BTRIM(v_raw_tag), '[^a-zA-Z0-9çğıöşüÇĞİÖŞÜ-]+', '-', 'g'));
            v_clean_slug := TRIM(BOTH '-' FROM v_clean_slug);

            IF CHAR_LENGTH(v_clean_slug) >= 2 THEN
                INSERT INTO tags (tag_name, slug)
                VALUES (BTRIM(v_raw_tag), v_clean_slug)
                ON CONFLICT (slug) DO NOTHING;

                SELECT tag_id INTO v_tag_id FROM tags WHERE slug = v_clean_slug;

                INSERT INTO question_tags (question_id, tag_id)
                VALUES (p_new_question_id, v_tag_id)
                ON CONFLICT (question_id, tag_id) DO NOTHING;
            END IF;
        END LOOP;
    END IF;
END;
$$;

-- -----------------------------------------------------------------------------
-- 3.2. PROCEDURE: sp_accept_best_answer
--      Amaç: Soruyu kilitleyerek (FOR UPDATE) seçilen cevabı En İyi Cevap yapar,
--            önceki kabulü kaldırır, soruyu çözüldü işaretler ve itibar puanı verir.
-- -----------------------------------------------------------------------------
CREATE OR REPLACE PROCEDURE sp_accept_best_answer(
    IN p_question_id   BIGINT,
    IN p_answer_id     BIGINT,
    IN p_actor_user_id BIGINT
)
LANGUAGE plpgsql
AS $$
DECLARE
    v_q_author_id      BIGINT;
    v_q_status         VARCHAR(15);
    v_a_author_id      BIGINT;
    v_a_question_id    BIGINT;
    v_a_status         VARCHAR(15);
    v_actor_role       VARCHAR(30);
    v_prev_accepted_id BIGINT;
BEGIN
    -- Eşzamanlı çift seçim yarışını (race condition) önlemek için soru satırını kilitle
    SELECT author_id, status
    INTO v_q_author_id, v_q_status
    FROM questions
    WHERE question_id = p_question_id
    FOR UPDATE;

    IF NOT FOUND THEN
        RAISE EXCEPTION 'Soru bulunamadı (question_id: %).', p_question_id;
    END IF;

    IF v_q_status = 'HIDDEN' THEN
        RAISE EXCEPTION 'Gizlenmiş bir soruda en iyi cevap seçilemez.';
    END IF;

    SELECT r.role_code INTO v_actor_role
    FROM users u
    JOIN roles r ON r.role_id = u.role_id
    WHERE u.user_id = p_actor_user_id;

    IF p_actor_user_id <> v_q_author_id AND v_actor_role NOT IN ('ADMIN', 'MODERATOR') THEN
        RAISE EXCEPTION 'Yalnızca soru sahibi veya moderatör/yönetici en iyi cevap seçebilir.';
    END IF;

    SELECT question_id, author_id, status
    INTO v_a_question_id, v_a_author_id, v_a_status
    FROM answers
    WHERE answer_id = p_answer_id;

    IF NOT FOUND OR v_a_question_id <> p_question_id THEN
        RAISE EXCEPTION 'Seçilen cevap bu soruya ait değil.';
    END IF;

    IF v_a_status <> 'PUBLISHED' THEN
        RAISE EXCEPTION 'Yalnızca yayındaki cevaplar en iyi cevap olarak seçilebilir.';
    END IF;

    -- Daha önce seçili başka bir cevap varsa işaretini kaldır
    SELECT answer_id INTO v_prev_accepted_id
    FROM answers
    WHERE question_id = p_question_id AND is_accepted = TRUE;

    IF v_prev_accepted_id = p_answer_id THEN
        RETURN; -- Zaten seçili
    END IF;

    IF v_prev_accepted_id IS NOT NULL THEN
        UPDATE answers SET is_accepted = FALSE WHERE answer_id = v_prev_accepted_id;
    END IF;

    -- Yeni en iyi cevabı işaretle ve soruyu çözüldü yap
    UPDATE answers   SET is_accepted = TRUE, updated_at = NOW() WHERE answer_id = p_answer_id;
    UPDATE questions SET is_resolved = TRUE, updated_at = NOW() WHERE question_id = p_question_id;

    -- BR-36: Soru sahibi kendi cevabını seçtiyse ek itibar ödülü verilmez
    IF v_a_author_id <> v_q_author_id THEN
        INSERT INTO reputation_logs (user_id, points_delta, reason_code, source_question_id, source_answer_id)
        VALUES (v_a_author_id, 15, 'BEST_ANSWER_ACCEPTED', p_question_id, p_answer_id);

        INSERT INTO reputation_logs (user_id, points_delta, reason_code, source_question_id, source_answer_id)
        VALUES (v_q_author_id, 2, 'SELECTED_BEST_ANSWER', p_question_id, p_answer_id);
    END IF;
END;
$$;

-- -----------------------------------------------------------------------------
-- 3.3. PROCEDURE: sp_resolve_moderation_report
--      Amaç: Moderatör kararını uygular; haklı şikayette (APPROVED) içeriği gizler,
--            user_warnings zayıf varlık kaydı açar, ceza puanı düşer ve
--            3 aktif uyarıya ulaşan kullanıcıyı otomatik SUSPENDED yapar.
-- -----------------------------------------------------------------------------
CREATE OR REPLACE PROCEDURE sp_resolve_moderation_report(
    IN p_report_id       BIGINT,
    IN p_moderator_id    BIGINT,
    IN p_decision        VARCHAR(15),
    IN p_resolution_note VARCHAR(500),
    IN p_penalty_points  INTEGER DEFAULT 10,
    IN p_warning_days    INTEGER DEFAULT 90
)
LANGUAGE plpgsql
AS $$
DECLARE
    v_mod_role        VARCHAR(30);
    v_report_status   VARCHAR(15);
    v_target_q_id     BIGINT;
    v_target_a_id     BIGINT;
    v_offender_id     BIGINT;
    v_next_warn_seq   SMALLINT;
    v_active_warns    INTEGER;
BEGIN
    IF p_decision NOT IN ('APPROVED', 'REJECTED') THEN
        RAISE EXCEPTION 'Geçersiz moderasyon kararı: %. APPROVED veya REJECTED olmalıdır.', p_decision;
    END IF;

    SELECT r.role_code INTO v_mod_role
    FROM users u
    JOIN roles r ON r.role_id = u.role_id
    WHERE u.user_id = p_moderator_id AND u.account_status = 'ACTIVE';

    IF v_mod_role NOT IN ('MODERATOR', 'ADMIN') THEN
        RAISE EXCEPTION 'Şikayet sonuçlandırma yetkisi yalnızca MODERATOR veya ADMIN rollerine aittir.';
    END IF;

    SELECT status, target_question_id, target_answer_id
    INTO v_report_status, v_target_q_id, v_target_a_id
    FROM moderation_reports
    WHERE report_id = p_report_id
    FOR UPDATE;

    IF NOT FOUND THEN
        RAISE EXCEPTION 'Şikayet kaydı bulunamadı (report_id: %).', p_report_id;
    END IF;

    IF v_report_status <> 'PENDING' THEN
        RAISE EXCEPTION 'Bu şikayet daha önce sonuçlandırılmış (durum: %).', v_report_status;
    END IF;

    UPDATE moderation_reports
    SET status          = p_decision,
        reviewed_by     = p_moderator_id,
        resolution_note = p_resolution_note,
        resolved_at     = NOW()
    WHERE report_id = p_report_id;

    IF p_decision = 'APPROVED' THEN
        -- 1. İhlal içeren soru veya cevabı gizle ve içerik sahibini bul
        IF v_target_q_id IS NOT NULL THEN
            UPDATE questions SET status = 'HIDDEN', updated_at = NOW()
            WHERE question_id = v_target_q_id
            RETURNING author_id INTO v_offender_id;
        ELSE
            UPDATE answers SET status = 'HIDDEN', is_accepted = FALSE, updated_at = NOW()
            WHERE answer_id = v_target_a_id
            RETURNING author_id INTO v_offender_id;
        END IF;

        -- 2. Zayıf Varlık (user_warnings) için kullanıcıya özel ardışık uyarı numarası üret
        SELECT COALESCE(MAX(warning_seq_no), 0) + 1
        INTO v_next_warn_seq
        FROM user_warnings
        WHERE user_id = v_offender_id;

        INSERT INTO user_warnings (
            user_id, warning_seq_no, moderator_id, report_id,
            warning_reason, penalty_points, expires_at
        ) VALUES (
            v_offender_id, v_next_warn_seq, p_moderator_id, p_report_id,
            COALESCE(p_resolution_note, 'Topluluk kuralları ihlali.'),
            GREATEST(0, p_penalty_points),
            NOW() + make_interval(days => GREATEST(1, p_warning_days))
        );

        -- 3. İtibar ceza puanını günlüğe işle (Trigger otomatik puanı düşer)
        IF p_penalty_points > 0 THEN
            INSERT INTO reputation_logs (user_id, points_delta, reason_code, source_question_id, source_answer_id)
            VALUES (v_offender_id, -p_penalty_points, 'MODERATION_PENALTY', v_target_q_id, v_target_a_id);
        END IF;

        -- 4. BR-45: Aktif uyarı sayısı 3 veya üzerine çıktıysa hesabı askıya al
        SELECT COUNT(*)::INTEGER INTO v_active_warns
        FROM user_warnings
        WHERE user_id = v_offender_id
          AND (expires_at IS NULL OR expires_at > NOW());

        IF v_active_warns >= 3 THEN
            UPDATE users
            SET account_status = 'SUSPENDED'
            WHERE user_id = v_offender_id AND account_status = 'ACTIVE';
        END IF;
    END IF;
END;
$$;

COMMIT;
