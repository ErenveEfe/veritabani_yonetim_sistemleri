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
    p_university_id INTEGER  DEFAULT NULL,
    p_category_id   SMALLINT DEFAULT NULL,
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
    v_query   TEXT;
    v_tsquery TSQUERY;
BEGIN
    v_query := NULLIF(BTRIM(p_query), '');
    IF v_query IS NOT NULL THEN
        v_tsquery := websearch_to_tsquery('turkish', v_query);
        IF v_tsquery = ''::TSQUERY THEN
            v_tsquery := NULL;
        END IF;
    END IF;

    RETURN QUERY
    SELECT
        v.question_id,
        v.title,
        v.body_excerpt,
        v.scope_type,
        v.scope_label::TEXT,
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
      AND (
          v_query IS NULL
          OR (v_tsquery IS NOT NULL AND to_tsvector('turkish', q.title || ' ' || q.body) @@ v_tsquery)
          OR q.title ILIKE '%' || v_query || '%'
          OR q.body ILIKE '%' || v_query || '%'
          OR v.scope_label ILIKE '%' || v_query || '%'
          OR v.category_name ILIKE '%' || v_query || '%'
      )
      AND (p_scope_type    IS NULL OR v.scope_type           = p_scope_type)
      AND (p_university_id IS NULL OR v.target_university_id = p_university_id)
      AND (p_category_id   IS NULL OR v.category_id          = p_category_id)
      AND (p_only_resolved IS NULL OR v.is_resolved          = p_only_resolved)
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
    v_is_verified  BOOLEAN;
    v_reputation   INTEGER;
    v_status       VARCHAR(20);
    v_accepted_cnt INTEGER;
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

    IF v_is_verified AND v_reputation >= 100 AND v_accepted_cnt >= 2 THEN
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
--            içerik sahibinin users.reputation_points puanını doğrudan günceller.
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
        UPDATE users
        SET reputation_points = GREATEST(0, reputation_points + v_delta)
        WHERE user_id = v_target_user_id;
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
-- 2.3. TRIGGER #3: trg_log_question_revision (Zayıf Varlık Otomasyonu)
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
-- 3.1. PROCEDURE: sp_create_question
--      Amaç: Kullanıcının hesap durumunu doğrulayıp yeni soruyu oluşturur
--            ve yeni question_id döndürür.
-- -----------------------------------------------------------------------------
CREATE OR REPLACE PROCEDURE sp_create_question(
    IN  p_author_id            BIGINT,
    IN  p_category_id          SMALLINT,
    IN  p_scope_type           VARCHAR(15),
    IN  p_target_university_id INTEGER,
    IN  p_title                VARCHAR(200),
    IN  p_body                 TEXT,
    OUT p_new_question_id      BIGINT
)
LANGUAGE plpgsql
AS $$
DECLARE
    v_account_status VARCHAR(20);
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
        author_id, category_id, scope_type, target_university_id, title, body
    ) VALUES (
        p_author_id, p_category_id, p_scope_type, p_target_university_id,
        BTRIM(p_title), BTRIM(p_body)
    )
    RETURNING question_id INTO p_new_question_id;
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

    -- Soru sahibi kendi cevabını seçtiyse ek itibar ödülü verilmez
    IF v_a_author_id <> v_q_author_id THEN
        UPDATE users SET reputation_points = reputation_points + 15 WHERE user_id = v_a_author_id;
        UPDATE users SET reputation_points = reputation_points + 2  WHERE user_id = v_q_author_id;
    END IF;
END;
$$;

COMMIT;
