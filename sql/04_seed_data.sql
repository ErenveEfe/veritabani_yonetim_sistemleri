-- =============================================================================
-- PROJE ADI : UniVerse - Üniversite Öğrencileri Soru-Cevap ve Yardımlaşma Platformu
-- DERS      : BMT-311 Veri Tabanı Yönetim Sistemleri (Şube 2)
-- VTYS      : PostgreSQL 16+
-- DOSYA     : 04_seed_data.sql (Fiziksel Tasarım - İlk Verilerin Yüklenmesi)
-- =============================================================================

BEGIN;

-- -----------------------------------------------------------------------------
-- 1. ROLES (3 Farklı Kullanıcı Tipi)
-- -----------------------------------------------------------------------------
INSERT INTO roles (role_id, role_code, role_name, description)
OVERRIDING SYSTEM VALUE VALUES
(1, 'ADMIN',     'Sistem Yöneticisi', 'Tüm üniversite, bölüm, kategori, rozet ve kullanıcı yönetimi yetkisine sahiptir.'),
(2, 'MODERATOR', 'Kampüs Moderatörü', 'Şikayet kuyruğunu inceleme, uygunsuz içerikleri gizleme ve uyarı verme yetkisine sahiptir.'),
(3, 'STUDENT',   'Üniversite Öğrencisi', 'Soru sorma, cevaplama, oylama, favoriye ekleme ve en iyi cevap seçme yetkisine sahiptir.');

-- -----------------------------------------------------------------------------
-- 2. CITIES (Örnek Türkiye Şehirleri)
-- -----------------------------------------------------------------------------
INSERT INTO cities (city_id, plate_code, city_name, region_name)
OVERRIDING SYSTEM VALUE VALUES
(1, 34, 'İstanbul',  'Marmara'),
(2,  6, 'Ankara',    'İç Anadolu'),
(3, 35, 'İzmir',     'Ege'),
(4, 26, 'Eskişehir', 'İç Anadolu'),
(5, 54, 'Sakarya',   'Marmara'),
(6, 16, 'Bursa',     'Marmara'),
(7,  7, 'Antalya',   'Akdeniz'),
(8, 42, 'Konya',     'İç Anadolu');

-- -----------------------------------------------------------------------------
-- 3. UNIVERSITIES (Devlet ve Vakıf Üniversiteleri)
-- -----------------------------------------------------------------------------
INSERT INTO universities (university_id, city_id, university_name, university_type, email_domain, website_url, founded_year)
OVERRIDING SYSTEM VALUE VALUES
(1, 5, 'Sakarya Üniversitesi',        'DEVLET', 'ogr.sakarya.edu.tr', 'https://www.sakarya.edu.tr',   1992),
(2, 1, 'İstanbul Teknik Üniversitesi','DEVLET', 'itu.edu.tr',         'https://www.itu.edu.tr',       1773),
(3, 2, 'Orta Doğu Teknik Üniversitesi','DEVLET','metu.edu.tr',        'https://www.metu.edu.tr',      1956),
(4, 3, 'Ege Üniversitesi',            'DEVLET', 'ogrenci.ege.edu.tr', 'https://www.ege.edu.tr',       1955),
(5, 4, 'Eskişehir Teknik Üniversitesi','DEVLET','eskisehir.edu.tr',   'https://www.eskisehir.edu.tr', 2018),
(6, 2, 'İhsan Doğramacı Bilkent Üniversitesi', 'VAKIF', 'ug.bilkent.edu.tr', 'https://w3.bilkent.edu.tr', 1984),
(7, 6, 'Bursa Uludağ Üniversitesi',   'DEVLET', 'ogr.uludag.edu.tr',  'https://www.uludag.edu.tr',    1975),
(8, 7, 'Akdeniz Üniversitesi',        'DEVLET', 'ogr.akdeniz.edu.tr', 'https://www.akdeniz.edu.tr',   1982);

-- -----------------------------------------------------------------------------
-- 4. DEPARTMENTS (Akademik Bölümler)
-- -----------------------------------------------------------------------------
INSERT INTO departments (department_id, university_id, faculty_name, department_name, degree_level)
OVERRIDING SYSTEM VALUE VALUES
(1,  1, 'Bilgisayar ve Bilişim Bilimleri Fakültesi', 'Bilgisayar Mühendisliği',          'LISANS'),
(2,  1, 'Bilgisayar ve Bilişim Bilimleri Fakültesi', 'Yazılım Mühendisliği',             'LISANS'),
(3,  1, 'Mühendislik Fakültesi',                     'Endüstri Mühendisliği',            'LISANS'),
(4,  2, 'Bilgisayar ve Bilişim Fakültesi',           'Bilgisayar Mühendisliği',          'LISANS'),
(5,  2, 'Mimarlık Fakültesi',                        'Mimarlık',                         'LISANS'),
(6,  3, 'Mühendislik Fakültesi',                     'Elektrik-Elektronik Mühendisliği', 'LISANS'),
(7,  4, 'Tıp Fakültesi',                             'Tıp',                              'LISANS'),
(8,  5, 'Mühendislik Fakültesi',                     'Bilgisayar Mühendisliği',          'LISANS'),
(9,  6, 'Mühendislik Fakültesi',                     'Bilgisayar Mühendisliği',          'LISANS'),
(10, 7, 'İktisadi ve İdari Bilimler Fakültesi',      'İşletme',                          'LISANS'),
(11, 8, 'Hukuk Fakültesi',                           'Hukuk',                            'LISANS');

-- -----------------------------------------------------------------------------
-- 5. USERS (Örnek BCrypt Hash'li Kullanıcılar - Şifre Temsili: UniVerse2026!)
-- -----------------------------------------------------------------------------
INSERT INTO users (user_id, role_id, department_id, username, email, password_hash, is_edu_verified, reputation_points, account_status)
OVERRIDING SYSTEM VALUE VALUES
(1, 1, 1,  'universe_admin', 'admin@ogr.sakarya.edu.tr',   '$2a$12$R9h/cIPz0gi.URNNX3kh2OPST9/PgBkqquzi.Ss7KIUgO2t0jWMUW', TRUE,  120, 'ACTIVE'),
(2, 2, 1,  'mehmet_mod',     'mehmet@ogr.sakarya.edu.tr',  '$2a$12$R9h/cIPz0gi.URNNX3kh2OPST9/PgBkqquzi.Ss7KIUgO2t0jWMUW', TRUE,   85, 'ACTIVE'),
(3, 2, 4,  'zeynep_itu',     'zeynep@itu.edu.tr',          '$2a$12$R9h/cIPz0gi.URNNX3kh2OPST9/PgBkqquzi.Ss7KIUgO2t0jWMUW', TRUE,   95, 'ACTIVE'),
(4, 3, 2,  'ali_yazilim',    'ali.kaya@ogr.sakarya.edu.tr','$2a$12$R9h/cIPz0gi.URNNX3kh2OPST9/PgBkqquzi.Ss7KIUgO2t0jWMUW', TRUE,   45, 'ACTIVE'),
(5, 3, 6,  'elif_odtu',      'elif.demir@metu.edu.tr',     '$2a$12$R9h/cIPz0gi.URNNX3kh2OPST9/PgBkqquzi.Ss7KIUgO2t0jWMUW', TRUE,   60, 'ACTIVE'),
(6, 3, 7,  'burak_ege',      'burak.yilmaz@ogrenci.ege.edu.tr', '$2a$12$R9h/cIPz0gi.URNNX3kh2OPST9/PgBkqquzi.Ss7KIUgO2t0jWMUW', TRUE, 30, 'ACTIVE'),
(7, 3, 8,  'selin_estu',     'selin@eskisehir.edu.tr',     '$2a$12$R9h/cIPz0gi.URNNX3kh2OPST9/PgBkqquzi.Ss7KIUgO2t0jWMUW', TRUE,   25, 'ACTIVE'),
(8, 3, 3,  'emre_aday',      'emre.aday@gmail.com',        '$2a$12$R9h/cIPz0gi.URNNX3kh2OPST9/PgBkqquzi.Ss7KIUgO2t0jWMUW', FALSE,   5, 'ACTIVE');

-- -----------------------------------------------------------------------------
-- 6. USER_PROFILES (1:1 Öğrenci Yaşam ve Barınma Bilgileri)
-- -----------------------------------------------------------------------------
INSERT INTO user_profiles (user_id, full_name, grade_year, accommodation_type, bio, avatar_url) VALUES
(1, 'Sistem Yöneticisi', 4, 'OGRENCI_EVI', 'UniVerse platformu kurucu sistem yöneticisi.', '/img/avatars/admin.png'),
(2, 'Mehmet Yılmaz',     3, 'KYK',         'SAÜ Bilgisayar Müh. 3. sınıf, VTYS ve arka uç geliştirme meraklısı.', '/img/avatars/u2.png'),
(3, 'Zeynep Arslan',     4, 'OGRENCI_EVI', 'İTÜ Ayazağa kampüs moderatörü. Staj ve Erasmus sorularına yardımcı olurum.', '/img/avatars/u3.png'),
(4, 'Ali Kaya',          2, 'OZEL_YURT',   'Serdivan bölgesinde barınma ve ulaşım konularında deneyimliyim.', '/img/avatars/u4.png'),
(5, 'Elif Demir',        3, 'KYK',         'ODTÜ Elektrik-Elektronik 3. sınıf öğrencisi.', '/img/avatars/u5.png'),
(6, 'Burak Yılmaz',      2, 'AILE_YANI',   'Bornova ve Ege Tıp ders notları üzerine paylaşımlar yapıyorum.', '/img/avatars/u6.png'),
(7, 'Selin Çelik',       1, 'KYK',         'Eskişehir''e yeni geldim, kampüs hayatını keşfediyorum.', '/img/avatars/u7.png'),
(8, 'Emre Şahin',        0, 'DIGER',       'Hazırlık sınıfı öğrencisiyim, yatay geçiş ve yurt araştırıyorum.', '/img/avatars/u8.png');

-- -----------------------------------------------------------------------------
-- 7. CATEGORIES (Ana ve Alt Kategoriler - Öz-İlişkili 1:N)
-- -----------------------------------------------------------------------------
INSERT INTO categories (category_id, parent_category_id, category_name, slug, icon_name, description, display_order)
OVERRIDING SYSTEM VALUE VALUES
(1,  NULL, 'Akademik ve Dersler',      'akademik-ve-dersler',   'bi-mortarboard', 'Ders seçimi, sınavlar, not sistemi ve bölüm soruları.', 1),
(2,  NULL, 'Barınma ve Yurt',          'barinma-ve-yurt',       'bi-house-door',  'KYK yurtları, özel yurtlar, kiralık ev ve ev arkadaşı arayışları.', 2),
(3,  NULL, 'Kampüs ve Şehir Ulaşımı',  'kampus-sehir-ulasim',   'bi-bus-front',   'Ring saatleri, öğrenci kartları, otobüs/tramvay hatları.', 3),
(4,  NULL, 'Burs, Staj ve Kariyer',    'burs-staj-kariyer',     'bi-briefcase',   'KYK/vakıf bursları, zorunlu staj yerleri ve yarı zamanlı işler.', 4),
(5,  NULL, 'Sosyal Yaşam ve Kulüpler', 'sosyal-yasam-kulupler', 'bi-people',      'Öğrenci toplulukları, yemekhane, etkinlikler ve şehir rehberi.', 5),
(6,  1,    'Ders Kaydı ve ÇAP/Yandal', 'ders-kaydi-cap-yandal', 'bi-journal-check','SABİS/OBS ders seçimi, üstten ders alma ve ÇAP koşulları.', 6),
(7,  2,    'KYK ve Yurt İzin/Nakil',   'kyk-yurt-nakil',        'bi-building',    'KYK yurt nakil, becayiş ve yemek/izin kuralları.', 7),
(8,  4,    'Zorunlu Yaz Stajı',        'zorunlu-yaz-staji',     'bi-laptop',      'Mühendislik ve fakülte zorunlu staj kabul süreçleri.', 8);

-- -----------------------------------------------------------------------------
-- 8. TAGS (Etiketler)
-- -----------------------------------------------------------------------------
INSERT INTO tags (tag_id, tag_name, slug)
OVERRIDING SYSTEM VALUE VALUES
(1,  'kyk-yurt',      'kyk-yurt'),
(2,  'serdivan',      'serdivan'),
(3,  'kampus-ulasim', 'kampus-ulasim'),
(4,  'vtys',          'vtys'),
(5,  'zorunlu-staj',  'zorunlu-staj'),
(6,  'burs-2026',     'burs-2026'),
(7,  'ev-arkadasi',   'ev-arkadasi'),
(8,  'erasmus',       'erasmus'),
(9,  'ogrenci-karti', 'ogrenci-karti'),
(10, 'esentepe',      'esentepe');

-- -----------------------------------------------------------------------------
-- 9. BADGES (Rozetler - BRONZE, SILVER, GOLD)
-- -----------------------------------------------------------------------------
INSERT INTO badges (badge_id, badge_code, badge_name, badge_tier, min_reputation, description, icon_url)
OVERRIDING SYSTEM VALUE VALUES
(1, 'FIRST_STEP',     'İlk Kıvılcım',    'BRONZE', 10,  'Toplulukta ilk 10 itibar puanına ulaşan yardımsever öğrenci.', '/img/badges/b1.svg'),
(2, 'CAMPUS_GUIDE',   'Kampüs Rehberi',  'SILVER', 50,  'Cevaplarıyla 50 itibar puanını aşan deneyimli kampüs rehberi.', '/img/badges/b2.svg'),
(3, 'UNI_MENTOR',     'Üniversite Bilgesi','GOLD', 100, '100+ itibar puanına ulaşarak öğrencilerin en güvendiği mentor olan üye.', '/img/badges/b3.svg');

-- -----------------------------------------------------------------------------
-- 10. QUESTIONS (4 Farklı Kapsam Türünün Tamamını Örneklendiren Sorular)
-- -----------------------------------------------------------------------------
INSERT INTO questions (
    question_id, author_id, category_id, scope_type,
    target_city_id, target_university_id, target_department_id,
    title, body, view_count, is_resolved, status
)
OVERRIDING SYSTEM VALUE VALUES
-- Soru 1: UNIVERSITY Kapsamı (Sakarya Üniversitesi)
(1, 4, 3, 'UNIVERSITY', NULL, 1, NULL,
 'Esentepe Kampüsüne sabah saatlerinde Serdivan''dan en hızlı ulaşım nasıl sağlanır?',
 'Sabah 08:30 derslerine yetişirken Serdivan AVM civarından kalkan belediye otobüsleri ve minibüs hatları çok yoğun oluyor. Alternatif aktarma veya kampüs ring saatleri konusunda deneyimli arkadaşlar yardımcı olabilir mi?',
 142, TRUE, 'PUBLISHED'),

-- Soru 2: DEPARTMENT Kapsamı (SAÜ Bilgisayar Mühendisliği)
(2, 8, 1, 'DEPARTMENT', NULL, NULL, 1,
 'BMT-311 Veri Tabanı Yönetim Sistemleri dönem projesinde dikkat edilmesi gerekenler nelerdir?',
 'Bu dönem BMT-311 dersini alıyorum. Dönem projesinde PostgreSQL kullanırken 3NF normalizasyon, zayıf varlık tasarımı ve Trigger/Stored Procedure entegrasyonunda sık yapılan hatalar nelerdir?',
 98, TRUE, 'PUBLISHED'),

-- Soru 3: CITY Kapsamı (Eskişehir)
(3, 7, 2, 'CITY', 4, NULL, NULL,
 'Eskişehir''de öğrenci için ulaşımı kolay ve güvenli mahalleler hangileridir?',
 'Önümüzdeki dönem KYK yurdundan çıkıp iki arkadaş öğrenci evine geçmeyi planlıyoruz. hem ESTÜ hem Anadolu Üniversitesi ulaşım aksına yakın hangi mahalleleri önerirsiniz?',
 76, FALSE, 'PUBLISHED'),

-- Soru 4: GENERAL Kapsamı (Tüm Üniversiteler)
(4, 5, 8, 'GENERAL', NULL, NULL, NULL,
 'Mühendislik 2. sınıf sonunda zorunlu yaz stajı bulmak için ne zaman başvuru yapılmalı?',
 'Türkiye genelindeki savunma sanayii ve yazılım firmalarının yaz stajı başvuruları hangi aylarda açılıyor? CV ve GitHub profilinde özellikle nelere bakıyorlar?',
 215, FALSE, 'PUBLISHED'),

-- Soru 5: CITY Kapsamı (İstanbul)
(5, 3, 7, 'CITY', 1, NULL, NULL,
 'İstanbul''da KYK yurt nakil başvurusu kaç günde sonuçlanıyor?',
 'Avrupa yakasındaki bir KYK yurduna nakil talebi oluşturdum. Yakın zamanda İstanbul içi KYK nakil süreci yaşayan var mı, e-Devlet üzerinden onay ne kadar sürüyor?',
 64, FALSE, 'PUBLISHED');

-- -----------------------------------------------------------------------------
-- 11. QUESTION_REVISIONS (Zayıf Varlık #1 Verisi)
-- -----------------------------------------------------------------------------
INSERT INTO question_revisions (question_id, revision_no, editor_id, old_title, old_body, edit_reason) VALUES
(1, 1, 4,
 'Esentepe ulaşım sorunu hakkında soru',
 'Sabah derse giderken Serdivan''dan hangi otobüse binmeliyim bilen var mı?',
 'Başlık ve saat/konum detayları daha anlaşılır olacak şekilde genişletildi.');

-- -----------------------------------------------------------------------------
-- 12. QUESTION_TAGS (M:N Soru-Etiket Eşleştirmeleri)
-- -----------------------------------------------------------------------------
INSERT INTO question_tags (question_id, tag_id) VALUES
(1, 2), (1, 3), (1, 10),
(2, 4),
(3, 7), (3, 3),
(4, 5), (4, 6),
(5, 1);

-- -----------------------------------------------------------------------------
-- 13. QUESTION_BOOKMARKS (M:N Favori Sorular)
-- -----------------------------------------------------------------------------
INSERT INTO question_bookmarks (user_id, question_id) VALUES
(2, 4),
(7, 4),
(8, 1),
(8, 2);

-- -----------------------------------------------------------------------------
-- 14. ANSWERS (Cevaplar ve Alt Yanıtlar)
-- -----------------------------------------------------------------------------
INSERT INTO answers (answer_id, question_id, author_id, parent_answer_id, body, is_accepted, status)
OVERRIDING SYSTEM VALUE VALUES
(1, 1, 2, NULL,
 'Sabah 07:45 - 08:15 arasında Mavi Durak ve Serdivan AVM önünden geçen 19K hattına ek olarak Kampüs-Serdivan mavi minibüslerini kullanabilirsin. Kart54 öğrenci abonmanını mutlaka aktif et, aktarmada ciddi avantaj sağlıyor.',
 TRUE, 'PUBLISHED'),
(2, 1, 4, 1,
 'Çok teşekkürler! 19K hattının sabah ek sefer saatlerine SAKUS uygulamasından baktım, tam aradığım çözüm oldu.',
 FALSE, 'PUBLISHED'),
(3, 2, 2, NULL,
 'En kritik nokta users veya questions tablosunda bölüm -> üniversite -> şehir geçişli bağımlılığı bırakmamaktır. Ayrıca Trigger ve Stored Procedure''leri sadece pgAdmin''de bırakmayıp C# arayüz ekranlarına bağladığından emin olmalısın.',
 TRUE, 'PUBLISHED'),
(4, 3, 5, NULL,
 'Eskişehir''de Yenibağlar ve Eskibağlar mahalleleri tramvay hattına yürüme mesafesinde olduğu için öğrenciler arasında en popüler bölgelerdir; ESTÜ otobüs duraklarına erişimi de rahattır.',
 FALSE, 'PUBLISHED'),
(5, 4, 3, NULL,
 'Büyük kurumsal firmalar ve savunma sanayii başvurularını genellikle Ocak-Şubat gibi açıp Mart sonunda kapatıyor. GitHub''da temiz README''li 2 sağlam proje bulundurmak mülakatta çok öne çıkarıyor.',
 FALSE, 'PUBLISHED'),
(6, 4, 8, NULL,
 'Bence staj aramaya hiç gerek yok, reklam linkime tıklayıp kolay yoldan sertifika satın alabilirsiniz: spam-ornegi.example.com',
 FALSE, 'HIDDEN');

-- -----------------------------------------------------------------------------
-- 15. VOTES (Öz-Oylama Kuralına Tam Uyumlu Örnek Oylar)
-- -----------------------------------------------------------------------------
INSERT INTO votes (vote_id, voter_id, question_id, answer_id, vote_value)
OVERRIDING SYSTEM VALUE VALUES
(1, 2, 1,    NULL,  1), -- mehmet_mod -> ali_yazilim'ın 1. sorusuna +1
(2, 5, 1,    NULL,  1), -- elif_odtu  -> ali_yazilim'ın 1. sorusuna +1
(3, 4, NULL, 1,     1), -- ali_yazilim -> mehmet_mod'un 1. cevabına +1
(4, 3, NULL, 1,     1), -- zeynep_itu  -> mehmet_mod'un 1. cevabına +1
(5, 4, NULL, 3,     1), -- ali_yazilim -> mehmet_mod'un 3. cevabına +1
(6, 7, 4,    NULL,  1), -- selin_estu  -> elif_odtu'nun 4. sorusuna +1
(7, 2, NULL, 5,     1), -- mehmet_mod  -> zeynep_itu'nun 5. cevabına +1
(8, 5, NULL, 6,    -1); -- elif_odtu   -> emre_aday'ın spam cevabına -1

-- -----------------------------------------------------------------------------
-- 16. MODERATION_REPORTS & USER_WARNINGS (Moderasyon ve Zayıf Varlık #2 Verisi)
-- -----------------------------------------------------------------------------
INSERT INTO moderation_reports (
    report_id, reporter_id, target_question_id, target_answer_id,
    reason_category, description, status, reviewed_by, resolution_note, resolved_at
)
OVERRIDING SYSTEM VALUE VALUES
(1, 5, NULL, 6, 'SPAM',
 'Cevap staj sorusuyla alakasız dış reklam bağlantısı içeriyor.',
 'APPROVED', 2, 'Reklam içerikli yanıt gizlendi ve kullanıcıya 1. seviye uyarı verildi.', NOW()),
(2, 6, 3, NULL, 'KONU_DISI',
 'Soru kategori seçimi doğru mu kontrol edilebilir mi?',
 'PENDING', NULL, NULL, NULL);

INSERT INTO user_warnings (
    user_id, warning_seq_no, moderator_id, report_id, warning_reason, penalty_points, expires_at
) VALUES
(8, 1, 2, 1, 'Topluluk kurallarına aykırı reklam/spam bağlantı paylaşımı.', 5, NOW() + INTERVAL '90 days');

-- -----------------------------------------------------------------------------
-- 17. REPUTATION_LOGS & USER_BADGES (Trigger Öncesi/Sonrası İdempotent Yükleme)
-- -----------------------------------------------------------------------------
INSERT INTO reputation_logs (user_id, points_delta, reason_code, source_question_id, source_answer_id)
SELECT v.author_id, v.delta, v.reason, v.q_id, v.a_id
FROM (VALUES
    (2::BIGINT, 15, 'BEST_ANSWER_ACCEPTED', 1::BIGINT, 1::BIGINT),
    (4::BIGINT,  2, 'SELECTED_BEST_ANSWER', 1::BIGINT, 1::BIGINT),
    (2::BIGINT, 15, 'BEST_ANSWER_ACCEPTED', 2::BIGINT, 3::BIGINT),
    (2::BIGINT, 40, 'INITIAL_COMMUNITY_CONTRIBUTION', NULL::BIGINT, NULL::BIGINT),
    (3::BIGINT, 85, 'INITIAL_COMMUNITY_CONTRIBUTION', NULL::BIGINT, NULL::BIGINT),
    (1::BIGINT,120, 'FOUNDING_ADMIN_GRANT', NULL::BIGINT, NULL::BIGINT),
    (4::BIGINT, 33, 'INITIAL_COMMUNITY_CONTRIBUTION', NULL::BIGINT, NULL::BIGINT),
    (5::BIGINT, 55, 'INITIAL_COMMUNITY_CONTRIBUTION', NULL::BIGINT, NULL::BIGINT),
    (6::BIGINT, 30, 'INITIAL_COMMUNITY_CONTRIBUTION', NULL::BIGINT, NULL::BIGINT),
    (7::BIGINT, 25, 'INITIAL_COMMUNITY_CONTRIBUTION', NULL::BIGINT, NULL::BIGINT),
    (8::BIGINT, 12, 'INITIAL_COMMUNITY_CONTRIBUTION', NULL::BIGINT, NULL::BIGINT),
    (8::BIGINT, -5, 'MODERATION_PENALTY', 4::BIGINT, 6::BIGINT)
) AS v(author_id, delta, reason, q_id, a_id)
WHERE NOT EXISTS (
    SELECT 1 FROM reputation_logs rl
    WHERE rl.user_id = v.author_id AND rl.reason_code = v.reason
      AND COALESCE(rl.source_answer_id, -1) = COALESCE(v.a_id, -1)
);

-- Eğer 04_seed_data.sql betiği Trigger kurulumundan önce çalıştırıldıysa oy puanlarını da ekle
INSERT INTO reputation_logs (user_id, points_delta, reason_code, source_question_id, source_answer_id)
SELECT
    COALESCE(q.author_id, a.author_id) AS target_user_id,
    CASE
        WHEN v.question_id IS NOT NULL AND v.vote_value = 1  THEN 5
        WHEN v.question_id IS NOT NULL AND v.vote_value = -1 THEN -2
        WHEN v.answer_id   IS NOT NULL AND v.vote_value = 1  THEN 10
        WHEN v.answer_id   IS NOT NULL AND v.vote_value = -1 THEN -2
    END AS points_delta,
    CASE
        WHEN v.question_id IS NOT NULL AND v.vote_value = 1  THEN 'QUESTION_UPVOTE'
        WHEN v.question_id IS NOT NULL AND v.vote_value = -1 THEN 'QUESTION_DOWNVOTE'
        WHEN v.answer_id   IS NOT NULL AND v.vote_value = 1  THEN 'ANSWER_UPVOTE'
        ELSE 'ANSWER_DOWNVOTE'
    END AS reason_code,
    v.question_id,
    v.answer_id
FROM votes v
LEFT JOIN questions q ON q.question_id = v.question_id
LEFT JOIN answers a   ON a.answer_id   = v.answer_id
WHERE NOT EXISTS (
    SELECT 1 FROM reputation_logs rl
    WHERE rl.user_id = COALESCE(q.author_id, a.author_id)
      AND COALESCE(rl.source_question_id, -1) = COALESCE(v.question_id, -1)
      AND COALESCE(rl.source_answer_id, -1)   = COALESCE(v.answer_id, -1)
      AND rl.reason_code IN ('QUESTION_UPVOTE','QUESTION_DOWNVOTE','ANSWER_UPVOTE','ANSWER_DOWNVOTE')
);

-- Kullanıcı itibar puanlarını hareket günlüğü ile tam senkronize et
UPDATE users u
SET reputation_points = GREATEST(0, COALESCE((
    SELECT SUM(rl.points_delta)
    FROM reputation_logs rl
    WHERE rl.user_id = u.user_id
), 0));

-- Puan eşiğini aşan kullanıcılara rozetlerini idempotent olarak ata
INSERT INTO user_badges (user_id, badge_id)
SELECT u.user_id, b.badge_id
FROM users u
JOIN badges b ON u.reputation_points >= b.min_reputation
ON CONFLICT (user_id, badge_id) DO NOTHING;

-- -----------------------------------------------------------------------------
-- 18. IDENTITY SEQUENCE SENKRONİZASYONU
--     (Uygulama arayüzünden yeni kayıt eklendiğinde PK çakışması yaşanmaması için)
-- -----------------------------------------------------------------------------
SELECT setval(pg_get_serial_sequence('roles', 'role_id'),               (SELECT MAX(role_id) FROM roles));
SELECT setval(pg_get_serial_sequence('cities', 'city_id'),              (SELECT MAX(city_id) FROM cities));
SELECT setval(pg_get_serial_sequence('universities', 'university_id'),  (SELECT MAX(university_id) FROM universities));
SELECT setval(pg_get_serial_sequence('departments', 'department_id'),   (SELECT MAX(department_id) FROM departments));
SELECT setval(pg_get_serial_sequence('users', 'user_id'),               (SELECT MAX(user_id) FROM users));
SELECT setval(pg_get_serial_sequence('categories', 'category_id'),      (SELECT MAX(category_id) FROM categories));
SELECT setval(pg_get_serial_sequence('tags', 'tag_id'),                 (SELECT MAX(tag_id) FROM tags));
SELECT setval(pg_get_serial_sequence('questions', 'question_id'),       (SELECT MAX(question_id) FROM questions));
SELECT setval(pg_get_serial_sequence('answers', 'answer_id'),           (SELECT MAX(answer_id) FROM answers));
SELECT setval(pg_get_serial_sequence('votes', 'vote_id'),               (SELECT MAX(vote_id) FROM votes));
SELECT setval(pg_get_serial_sequence('badges', 'badge_id'),             (SELECT MAX(badge_id) FROM badges));
SELECT setval(pg_get_serial_sequence('reputation_logs', 'log_id'),      (SELECT MAX(log_id) FROM reputation_logs));
SELECT setval(pg_get_serial_sequence('moderation_reports', 'report_id'),(SELECT MAX(report_id) FROM moderation_reports));

COMMIT;
