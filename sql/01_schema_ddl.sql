-- =============================================================================
-- PROJE ADI : UniVerse - Üniversite Öğrencileri Soru-Cevap ve Yardımlaşma Platformu
-- DERS      : BMT-311 Veri Tabanı Yönetim Sistemleri (Şube 2)
-- VTYS      : PostgreSQL 16+
-- DOSYA     : 01_schema_ddl.sql (Fiziksel Tablolar ve Bütünlük Kısıtları - 3NF, 10 Tablo)
-- =============================================================================

BEGIN;

-- Yeniden çalıştırılabilirlik için mevcut tabloları bağımlılık sırasının tersiyle temizle
DROP TABLE IF EXISTS user_warnings CASCADE;
DROP TABLE IF EXISTS moderation_reports CASCADE;
DROP TABLE IF EXISTS reputation_logs CASCADE;
DROP TABLE IF EXISTS votes CASCADE;
DROP TABLE IF EXISTS answers CASCADE;
DROP TABLE IF EXISTS question_bookmarks CASCADE;
DROP TABLE IF EXISTS question_revisions CASCADE;
DROP TABLE IF EXISTS questions CASCADE;
DROP TABLE IF EXISTS categories CASCADE;
DROP TABLE IF EXISTS user_profiles CASCADE;
DROP TABLE IF EXISTS users CASCADE;
DROP TABLE IF EXISTS departments CASCADE;
DROP TABLE IF EXISTS universities CASCADE;
DROP TABLE IF EXISTS cities CASCADE;
DROP TABLE IF EXISTS roles CASCADE;

-- =============================================================================
-- 1. ROLES (Kullanıcı Yetki Rolleri - Güçlü Varlık)
-- =============================================================================
CREATE TABLE roles (
    role_id     SMALLINT GENERATED ALWAYS AS IDENTITY,
    role_code   VARCHAR(30)  NOT NULL,
    role_name   VARCHAR(60)  NOT NULL,
    description VARCHAR(255),
    created_at  TIMESTAMPTZ  NOT NULL DEFAULT NOW(),

    CONSTRAINT pk_roles PRIMARY KEY (role_id),
    CONSTRAINT uq_roles_code UNIQUE (role_code),
    CONSTRAINT chk_roles_code CHECK (role_code IN ('ADMIN', 'MODERATOR', 'STUDENT'))
);

COMMENT ON TABLE roles IS 'Sistemdeki kullanıcı yetki gruplarını (Öğrenci, Moderatör, Yönetici) tutar.';

-- =============================================================================
-- 2. CITIES (Şehirler - Güçlü Varlık)
-- =============================================================================
CREATE TABLE cities (
    city_id     SMALLINT GENERATED ALWAYS AS IDENTITY,
    plate_code  SMALLINT    NOT NULL,
    city_name   VARCHAR(60) NOT NULL,
    region_name VARCHAR(40) NOT NULL,

    CONSTRAINT pk_cities PRIMARY KEY (city_id),
    CONSTRAINT uq_cities_plate UNIQUE (plate_code),
    CONSTRAINT uq_cities_name UNIQUE (city_name),
    CONSTRAINT chk_cities_plate_range CHECK (plate_code BETWEEN 1 AND 81)
);

COMMENT ON TABLE cities IS 'Türkiye il plaka kodları, şehir adları ve coğrafi bölgeler.';

-- =============================================================================
-- 3. UNIVERSITIES (Üniversiteler - Güçlü Varlık | cities 1:N universities)
-- =============================================================================
CREATE TABLE universities (
    university_id   INTEGER GENERATED ALWAYS AS IDENTITY,
    city_id         SMALLINT     NOT NULL,
    university_name VARCHAR(150) NOT NULL,
    university_type VARCHAR(15)  NOT NULL,
    email_domain    VARCHAR(100) NOT NULL,
    website_url     VARCHAR(200),
    founded_year    SMALLINT,
    is_active       BOOLEAN      NOT NULL DEFAULT TRUE,

    CONSTRAINT pk_universities PRIMARY KEY (university_id),
    CONSTRAINT fk_universities_city FOREIGN KEY (city_id)
        REFERENCES cities (city_id) ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT uq_universities_name UNIQUE (university_name),
    CONSTRAINT uq_universities_domain UNIQUE (email_domain),
    CONSTRAINT chk_universities_type CHECK (university_type IN ('DEVLET', 'VAKIF')),
    CONSTRAINT chk_universities_year CHECK (founded_year IS NULL OR (founded_year BETWEEN 1453 AND 2100))
);

COMMENT ON TABLE universities IS 'Şehirlere bağlı üniversiteler ve kurumsal .edu.tr doğrulama alan adları.';

-- =============================================================================
-- 4. DEPARTMENTS (Akademik Bölümler - Güçlü Varlık | universities 1:N departments)
-- =============================================================================
CREATE TABLE departments (
    department_id   INTEGER GENERATED ALWAYS AS IDENTITY,
    university_id   INTEGER      NOT NULL,
    faculty_name    VARCHAR(150) NOT NULL,
    department_name VARCHAR(150) NOT NULL,
    degree_level    VARCHAR(20)  NOT NULL DEFAULT 'LISANS',
    is_active       BOOLEAN      NOT NULL DEFAULT TRUE,

    CONSTRAINT pk_departments PRIMARY KEY (department_id),
    CONSTRAINT fk_departments_university FOREIGN KEY (university_id)
        REFERENCES universities (university_id) ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT uq_departments_uni_dept_deg UNIQUE (university_id, department_name, degree_level),
    CONSTRAINT chk_departments_degree CHECK (degree_level IN ('ON_LISANS', 'LISANS', 'LISANSUSTU'))
);

COMMENT ON TABLE departments IS 'Üniversitelere bağlı fakülte ve akademik bölümler.';

-- =============================================================================
-- 5. USERS (Kullanıcı Hesapları ve Profil Bilgileri - Güçlü Varlık | 3NF)
-- =============================================================================
CREATE TABLE users (
    user_id           BIGINT GENERATED ALWAYS AS IDENTITY,
    role_id           SMALLINT     NOT NULL,
    department_id     INTEGER      NOT NULL,
    username          VARCHAR(40)  NOT NULL,
    full_name         VARCHAR(100) NOT NULL,
    email             VARCHAR(150) NOT NULL,
    password_hash     VARCHAR(255) NOT NULL,
    bio               VARCHAR(500),
    avatar_url        VARCHAR(255),
    is_edu_verified   BOOLEAN      NOT NULL DEFAULT FALSE,
    reputation_points INTEGER      NOT NULL DEFAULT 0,
    account_status    VARCHAR(20)  NOT NULL DEFAULT 'ACTIVE',
    created_at        TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    last_login_at     TIMESTAMPTZ,

    CONSTRAINT pk_users PRIMARY KEY (user_id),
    CONSTRAINT fk_users_role FOREIGN KEY (role_id)
        REFERENCES roles (role_id) ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT fk_users_department FOREIGN KEY (department_id)
        REFERENCES departments (department_id) ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT uq_users_username UNIQUE (username),
    CONSTRAINT uq_users_email UNIQUE (email),
    CONSTRAINT chk_users_username_len CHECK (CHAR_LENGTH(TRIM(username)) >= 3),
    CONSTRAINT chk_users_email_format CHECK (POSITION('@' IN email) > 1),
    CONSTRAINT chk_users_reputation_nonneg CHECK (reputation_points >= 0),
    CONSTRAINT chk_users_status CHECK (account_status IN ('ACTIVE', 'SUSPENDED', 'BANNED'))
);

COMMENT ON TABLE users IS 'Kullanıcı kimlik doğrulama, profil, rol, bölüm ve itibar bilgileri (3NF uyumlu).';

-- =============================================================================
-- 6. CATEGORIES (Soru Kategorileri - Güçlü Varlık)
-- =============================================================================
CREATE TABLE categories (
    category_id   SMALLINT GENERATED ALWAYS AS IDENTITY,
    category_name VARCHAR(80)  NOT NULL,
    slug          VARCHAR(90)  NOT NULL,
    icon_name     VARCHAR(50),
    description   VARCHAR(255),
    display_order SMALLINT     NOT NULL DEFAULT 0,
    is_active     BOOLEAN      NOT NULL DEFAULT TRUE,

    CONSTRAINT pk_categories PRIMARY KEY (category_id),
    CONSTRAINT uq_categories_name UNIQUE (category_name),
    CONSTRAINT uq_categories_slug UNIQUE (slug)
);

COMMENT ON TABLE categories IS 'Soru kategorilerini tutar.';

-- =============================================================================
-- 7. QUESTIONS (Sorular - Kapsam Kısıtlı 3NF Güçlü Varlık)
-- =============================================================================
CREATE TABLE questions (
    question_id          BIGINT GENERATED ALWAYS AS IDENTITY,
    author_id            BIGINT       NOT NULL,
    category_id          SMALLINT     NOT NULL,
    scope_type           VARCHAR(15)  NOT NULL DEFAULT 'GENERAL',
    target_university_id INTEGER,
    title                VARCHAR(200) NOT NULL,
    body                 TEXT         NOT NULL,
    view_count           INTEGER      NOT NULL DEFAULT 0,
    is_resolved          BOOLEAN      NOT NULL DEFAULT FALSE,
    status               VARCHAR(15)  NOT NULL DEFAULT 'PUBLISHED',
    created_at           TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at           TIMESTAMPTZ  NOT NULL DEFAULT NOW(),

    CONSTRAINT pk_questions PRIMARY KEY (question_id),
    CONSTRAINT fk_questions_author FOREIGN KEY (author_id)
        REFERENCES users (user_id) ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT fk_questions_category FOREIGN KEY (category_id)
        REFERENCES categories (category_id) ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT fk_questions_target_uni FOREIGN KEY (target_university_id)
        REFERENCES universities (university_id) ON UPDATE CASCADE ON DELETE RESTRICT,

    CONSTRAINT chk_questions_scope_type CHECK (
        scope_type IN ('GENERAL', 'UNIVERSITY')
    ),
    -- Kapsam Hedefleme Kısıtı: GENERAL ise üniversite boş, UNIVERSITY ise dolu olmalıdır
    CONSTRAINT chk_questions_scope_targets CHECK (
        (scope_type = 'GENERAL'    AND target_university_id IS NULL) OR
        (scope_type = 'UNIVERSITY' AND target_university_id IS NOT NULL)
    ),
    CONSTRAINT chk_questions_title_len CHECK (CHAR_LENGTH(TRIM(title)) >= 10),
    CONSTRAINT chk_questions_body_len CHECK (CHAR_LENGTH(TRIM(body)) >= 20),
    CONSTRAINT chk_questions_views_nonneg CHECK (view_count >= 0),
    CONSTRAINT chk_questions_status CHECK (status IN ('PUBLISHED', 'HIDDEN', 'CLOSED'))
);

COMMENT ON TABLE questions IS 'Genel veya üniversite kapsamlı öğrenci soruları.';

-- =============================================================================
-- 8. QUESTION_REVISIONS (Zayıf Varlık - Soru Düzenleme Geçmişi)
-- =============================================================================
CREATE TABLE question_revisions (
    question_id BIGINT       NOT NULL,
    revision_no INTEGER      NOT NULL,
    editor_id   BIGINT       NOT NULL,
    old_title   VARCHAR(200) NOT NULL,
    old_body    TEXT         NOT NULL,
    edit_reason VARCHAR(200),
    edited_at   TIMESTAMPTZ  NOT NULL DEFAULT NOW(),

    CONSTRAINT pk_question_revisions PRIMARY KEY (question_id, revision_no),
    CONSTRAINT fk_qrevisions_question FOREIGN KEY (question_id)
        REFERENCES questions (question_id) ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT fk_qrevisions_editor FOREIGN KEY (editor_id)
        REFERENCES users (user_id) ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT chk_qrevisions_seq_pos CHECK (revision_no > 0)
);

COMMENT ON TABLE question_revisions IS 'Zayıf Varlık: Soru güncellendiğinde önceki sürümleri tutar (Kısmi Anahtar: revision_no).';

-- =============================================================================
-- 9. ANSWERS (Cevaplar | questions 1:N answers)
-- =============================================================================
CREATE TABLE answers (
    answer_id   BIGINT GENERATED ALWAYS AS IDENTITY,
    question_id BIGINT      NOT NULL,
    author_id   BIGINT      NOT NULL,
    body        TEXT        NOT NULL,
    is_accepted BOOLEAN     NOT NULL DEFAULT FALSE,
    status      VARCHAR(15) NOT NULL DEFAULT 'PUBLISHED',
    created_at  TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at  TIMESTAMPTZ NOT NULL DEFAULT NOW(),

    CONSTRAINT pk_answers PRIMARY KEY (answer_id),
    CONSTRAINT fk_answers_question FOREIGN KEY (question_id)
        REFERENCES questions (question_id) ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT fk_answers_author FOREIGN KEY (author_id)
        REFERENCES users (user_id) ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT chk_answers_body_len CHECK (CHAR_LENGTH(TRIM(body)) >= 5),
    CONSTRAINT chk_answers_status CHECK (status IN ('PUBLISHED', 'HIDDEN'))
);

COMMENT ON TABLE answers IS 'Sorulara verilen cevaplar ve kabul edilen en iyi cevap bilgisi.';

-- =============================================================================
-- 10. VOTES (Oylama Sistemi - Exclusive Arc Kısıtlı)
-- =============================================================================
CREATE TABLE votes (
    vote_id     BIGINT GENERATED ALWAYS AS IDENTITY,
    voter_id    BIGINT      NOT NULL,
    question_id BIGINT,
    answer_id   BIGINT,
    vote_value  SMALLINT    NOT NULL,
    created_at  TIMESTAMPTZ NOT NULL DEFAULT NOW(),

    CONSTRAINT pk_votes PRIMARY KEY (vote_id),
    CONSTRAINT fk_votes_voter FOREIGN KEY (voter_id)
        REFERENCES users (user_id) ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT fk_votes_question FOREIGN KEY (question_id)
        REFERENCES questions (question_id) ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT fk_votes_answer FOREIGN KEY (answer_id)
        REFERENCES answers (answer_id) ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT chk_votes_value CHECK (vote_value IN (-1, 1)),
    -- Exclusive Arc: Oy yalnızca bir soruya VEYA bir cevaba verilebilir
    CONSTRAINT chk_votes_exclusive_target CHECK (
        (question_id IS NOT NULL AND answer_id IS NULL) OR
        (question_id IS NULL     AND answer_id IS NOT NULL)
    )
);

COMMENT ON TABLE votes IS 'Sorulara veya cevaplara verilen +1 / -1 yönlü oylar.';

COMMIT;
