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
(1, 'ADMIN',     'Sistem Yöneticisi',    'Tüm üniversite, bölüm, kategori ve kullanıcı yönetimi yetkisine sahiptir.'),
(2, 'MODERATOR', 'Kampüs Moderatörü',    'Soru ve cevapları düzenleme, silme ve en iyi cevap seçme yetkisine sahiptir.'),
(3, 'STUDENT',   'Üniversite Öğrencisi', 'Soru sorma, cevaplama, oylama ve en iyi cevap seçme yetkisine sahiptir.');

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
(1, 5, 'Sakarya Üniversitesi',                 'DEVLET', 'ogr.sakarya.edu.tr', 'https://www.sakarya.edu.tr',   1992),
(2, 1, 'İstanbul Teknik Üniversitesi',         'DEVLET', 'itu.edu.tr',         'https://www.itu.edu.tr',       1773),
(3, 2, 'Orta Doğu Teknik Üniversitesi',        'DEVLET', 'metu.edu.tr',        'https://www.metu.edu.tr',      1956),
(4, 3, 'Ege Üniversitesi',                     'DEVLET', 'ogrenci.ege.edu.tr', 'https://www.ege.edu.tr',       1955),
(5, 4, 'Eskişehir Teknik Üniversitesi',        'DEVLET', 'eskisehir.edu.tr',   'https://www.eskisehir.edu.tr', 2018),
(6, 2, 'İhsan Doğramacı Bilkent Üniversitesi', 'VAKIF',  'ug.bilkent.edu.tr',  'https://w3.bilkent.edu.tr',    1984),
(7, 6, 'Bursa Uludağ Üniversitesi',            'DEVLET', 'ogr.uludag.edu.tr',  'https://www.uludag.edu.tr',    1975),
(8, 7, 'Akdeniz Üniversitesi',                 'DEVLET', 'ogr.akdeniz.edu.tr', 'https://www.akdeniz.edu.tr',   1982);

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
-- 5. USERS (Kullanıcı ve Profil Bilgileri - Demo Şifre: UniVerse2026!)
-- -----------------------------------------------------------------------------
INSERT INTO users (
    user_id, role_id, department_id, username, full_name, email, password_hash,
    bio, avatar_url, is_edu_verified, reputation_points, account_status
)
OVERRIDING SYSTEM VALUE VALUES
(1, 1, 1, 'universe_admin', 'Sistem Yöneticisi', 'admin@ogr.sakarya.edu.tr',
 '$2a$12$R9h/cIPz0gi.URNNX3kh2OPST9/PgBkqquzi.Ss7KIUgO2t0jWMUW',
 'UniVerse platformu kurucu sistem yöneticisi.', '/img/avatars/admin.png', TRUE, 120, 'ACTIVE'),

(2, 2, 1, 'mehmet_mod', 'Mehmet Yılmaz', 'mehmet@ogr.sakarya.edu.tr',
 '$2a$12$R9h/cIPz0gi.URNNX3kh2OPST9/PgBkqquzi.Ss7KIUgO2t0jWMUW',
 'SAÜ Bilgisayar Müh., VTYS ve arka uç geliştirme meraklısı.', '/img/avatars/u2.png', TRUE, 70, 'ACTIVE'),

(3, 2, 4, 'zeynep_itu', 'Zeynep Arslan', 'zeynep@itu.edu.tr',
 '$2a$12$R9h/cIPz0gi.URNNX3kh2OPST9/PgBkqquzi.Ss7KIUgO2t0jWMUW',
 'İTÜ Ayazağa kampüs moderatörü. Staj ve Erasmus sorularına yardımcı olurum.', '/img/avatars/u3.png', TRUE, 85, 'ACTIVE'),

(4, 3, 2, 'ali_yazilim', 'Ali Kaya', 'ali.kaya@ogr.sakarya.edu.tr',
 '$2a$12$R9h/cIPz0gi.URNNX3kh2OPST9/PgBkqquzi.Ss7KIUgO2t0jWMUW',
 'Serdivan bölgesinde barınma ve ulaşım konularında deneyimliyim.', '/img/avatars/u4.png', TRUE, 35, 'ACTIVE'),

(5, 3, 6, 'elif_odtu', 'Elif Demir', 'elif.demir@metu.edu.tr',
 '$2a$12$R9h/cIPz0gi.URNNX3kh2OPST9/PgBkqquzi.Ss7KIUgO2t0jWMUW',
 'ODTÜ Elektrik-Elektronik öğrencisi.', '/img/avatars/u5.png', TRUE, 55, 'ACTIVE'),

(6, 3, 7, 'burak_ege', 'Burak Yılmaz', 'burak.yilmaz@ogrenci.ege.edu.tr',
 '$2a$12$R9h/cIPz0gi.URNNX3kh2OPST9/PgBkqquzi.Ss7KIUgO2t0jWMUW',
 'Bornova ve Ege Tıp ders notları üzerine paylaşımlar yapıyorum.', '/img/avatars/u6.png', TRUE, 30, 'ACTIVE'),

(7, 3, 8, 'selin_estu', 'Selin Çelik', 'selin@eskisehir.edu.tr',
 '$2a$12$R9h/cIPz0gi.URNNX3kh2OPST9/PgBkqquzi.Ss7KIUgO2t0jWMUW',
 'Eskişehir''e yeni geldim, kampüs hayatını keşfediyorum.', '/img/avatars/u7.png', TRUE, 25, 'ACTIVE'),

(8, 3, 3, 'emre_aday', 'Emre Şahin', 'emre.aday@gmail.com',
 '$2a$12$R9h/cIPz0gi.URNNX3kh2OPST9/PgBkqquzi.Ss7KIUgO2t0jWMUW',
 'Yatay geçiş ve yurt araştırıyorum.', '/img/avatars/u8.png', FALSE, 10, 'ACTIVE');

-- -----------------------------------------------------------------------------
-- 6. CATEGORIES (Düz Kategori Listesi)
-- -----------------------------------------------------------------------------
INSERT INTO categories (category_id, category_name, slug, icon_name, description, display_order)
OVERRIDING SYSTEM VALUE VALUES
(1, 'Akademik ve Dersler',      'akademik-ve-dersler',   'bi-mortarboard', 'Ders seçimi, sınavlar, not sistemi ve bölüm soruları.', 1),
(2, 'Barınma ve Yurt',          'barinma-ve-yurt',       'bi-house-door',  'KYK yurtları, özel yurtlar, kiralık ev ve ev arkadaşı arayışları.', 2),
(3, 'Kampüs ve Şehir Ulaşımı',  'kampus-sehir-ulasim',   'bi-bus-front',   'Ring saatleri, öğrenci kartları, otobüs/tramvay hatları.', 3),
(4, 'Burs, Staj ve Kariyer',    'burs-staj-kariyer',     'bi-briefcase',   'KYK/vakıf bursları, zorunlu staj yerleri ve yarı zamanlı işler.', 4),
(5, 'Sosyal Yaşam ve Kulüpler', 'sosyal-yasam-kulupler', 'bi-people',      'Öğrenci toplulukları, yemekhane, etkinlikler ve şehir rehberi.', 5),
(6, 'Diğer',                    'diger',                 'bi-three-dots',  'Diğer kategorilere girmeyen genel öğrenci soruları.', 6);

-- -----------------------------------------------------------------------------
-- 7. QUESTIONS (GENERAL ve UNIVERSITY Kapsamlı Sorular)
-- -----------------------------------------------------------------------------
INSERT INTO questions (
    question_id, author_id, category_id, scope_type, target_university_id,
    title, body, view_count, is_resolved, status
)
OVERRIDING SYSTEM VALUE VALUES
-- Soru 1: UNIVERSITY Kapsamı (Sakarya Üniversitesi)
(1, 4, 3, 'UNIVERSITY', 1,
 'Esentepe Kampüsüne sabah saatlerinde Serdivan''dan en hızlı ulaşım nasıl sağlanır?',
 'Sabah 08:30 derslerine yetişirken Serdivan AVM civarından kalkan belediye otobüsleri ve minibüs hatları çok yoğun oluyor. Alternatif aktarma veya kampüs ring saatleri konusunda deneyimli arkadaşlar yardımcı olabilir mi?',
 142, TRUE, 'PUBLISHED'),

-- Soru 2: UNIVERSITY Kapsamı (Sakarya Üniversitesi)
(2, 8, 1, 'UNIVERSITY', 1,
 'BMT-311 Veri Tabanı Yönetim Sistemleri dönem projesinde dikkat edilmesi gerekenler nelerdir?',
 'Bu dönem BMT-311 dersini alıyorum. Dönem projesinde PostgreSQL kullanırken 3NF normalizasyon, zayıf varlık tasarımı ve Trigger/Stored Procedure entegrasyonunda sık yapılan hatalar nelerdir?',
 98, TRUE, 'PUBLISHED'),

-- Soru 3: UNIVERSITY Kapsamı (Eskişehir Teknik Üniversitesi)
(3, 7, 2, 'UNIVERSITY', 5,
 'Eskişehir''de öğrenci için ulaşımı kolay ve güvenli mahalleler hangileridir?',
 'Önümüzdeki dönem KYK yurdundan çıkıp iki arkadaş öğrenci evine geçmeyi planlıyoruz. Hem ESTÜ hem Anadolu Üniversitesi ulaşım aksına yakın hangi mahalleleri önerirsiniz?',
 76, FALSE, 'PUBLISHED'),

-- Soru 4: GENERAL Kapsamı (Tüm Üniversiteler)
(4, 5, 4, 'GENERAL', NULL,
 'Mühendislik 2. sınıf sonunda zorunlu yaz stajı bulmak için ne zaman başvuru yapılmalı?',
 'Türkiye genelindeki savunma sanayii ve yazılım firmalarının yaz stajı başvuruları hangi aylarda açılıyor? CV ve GitHub profilinde özellikle nelere bakıyorlar?',
 215, FALSE, 'PUBLISHED'),

-- Soru 5: GENERAL Kapsamı (Tüm Üniversiteler)
(5, 3, 2, 'GENERAL', NULL,
 'İstanbul''da KYK yurt nakil başvurusu kaç günde sonuçlanıyor?',
 'Avrupa yakasındaki bir KYK yurduna nakil talebi oluşturdum. Yakın zamanda İstanbul içi KYK nakil süreci yaşayan var mı, e-Devlet üzerinden onay ne kadar sürüyor?',
 64, FALSE, 'PUBLISHED');

-- -----------------------------------------------------------------------------
-- 8. QUESTION_REVISIONS (Zayıf Varlık Verisi)
-- -----------------------------------------------------------------------------
INSERT INTO question_revisions (question_id, revision_no, editor_id, old_title, old_body, edit_reason) VALUES
(1, 1, 4,
 'Esentepe ulaşım sorunu hakkında soru',
 'Sabah derse giderken Serdivan''dan hangi otobüse binmeliyim bilen var mı?',
 'Başlık ve saat/konum detayları daha anlaşılır olacak şekilde genişletildi.');

-- -----------------------------------------------------------------------------
-- 9. ANSWERS (Cevaplar)
-- -----------------------------------------------------------------------------
INSERT INTO answers (answer_id, question_id, author_id, body, is_accepted, status)
OVERRIDING SYSTEM VALUE VALUES
(1, 1, 2,
 'Sabah 07:45 - 08:15 arasında Mavi Durak ve Serdivan AVM önünden geçen 19K hattına ek olarak Kampüs-Serdivan mavi minibüslerini kullanabilirsin. Kart54 öğrenci abonmanını mutlaka aktif et, aktarmada ciddi avantaj sağlıyor.',
 TRUE, 'PUBLISHED'),
(2, 2, 2,
 'En kritik nokta users veya questions tablosunda bölüm -> üniversite -> şehir geçişli bağımlılığı bırakmamaktır. Ayrıca Trigger ve Stored Procedure''leri sadece pgAdmin''de bırakmayıp C# arayüz ekranlarına bağladığından emin olmalısın.',
 TRUE, 'PUBLISHED'),
(3, 3, 5,
 'Eskişehir''de Yenibağlar ve Eskibağlar mahalleleri tramvay hattına yürüme mesafesinde olduğu için öğrenciler arasında en popüler bölgelerdir; ESTÜ otobüs duraklarına erişimi de rahattır.',
 FALSE, 'PUBLISHED'),
(4, 4, 3,
 'Büyük kurumsal firmalar ve savunma sanayii başvurularını genellikle Ocak-Şubat gibi açıp Mart sonunda kapatıyor. GitHub''da temiz README''li 2 sağlam proje bulundurmak mülakatta çok öne çıkarıyor.',
 FALSE, 'PUBLISHED');

-- -----------------------------------------------------------------------------
-- 10. VOTES (Öz-Oylama Kuralına Tam Uyumlu Örnek Oylar — Trigger İtibarı Günceller)
-- -----------------------------------------------------------------------------
INSERT INTO votes (vote_id, voter_id, question_id, answer_id, vote_value)
OVERRIDING SYSTEM VALUE VALUES
(1, 2, 1,    NULL, 1), -- mehmet_mod -> ali_yazilim'ın 1. sorusuna +1
(2, 5, 1,    NULL, 1), -- elif_odtu  -> ali_yazilim'ın 1. sorusuna +1
(3, 4, NULL, 1,    1), -- ali_yazilim -> mehmet_mod'un 1. cevabına +1
(4, 3, NULL, 1,    1), -- zeynep_itu  -> mehmet_mod'un 1. cevabına +1
(5, 4, NULL, 2,    1), -- ali_yazilim -> mehmet_mod'un 2. cevabına +1
(6, 7, 4,    NULL, 1), -- selin_estu  -> elif_odtu'nun 4. sorusuna +1
(7, 2, NULL, 4,    1); -- mehmet_mod  -> zeynep_itu'nun 4. cevabına +1

-- -----------------------------------------------------------------------------
-- 11. IDENTITY SEQUENCE SENKRONİZASYONU
--     (Uygulama arayüzünden yeni kayıt eklendiğinde PK çakışması yaşanmaması için)
-- -----------------------------------------------------------------------------
SELECT setval(pg_get_serial_sequence('roles', 'role_id'),               (SELECT MAX(role_id) FROM roles));
SELECT setval(pg_get_serial_sequence('cities', 'city_id'),              (SELECT MAX(city_id) FROM cities));
SELECT setval(pg_get_serial_sequence('universities', 'university_id'),  (SELECT MAX(university_id) FROM universities));
SELECT setval(pg_get_serial_sequence('departments', 'department_id'),   (SELECT MAX(department_id) FROM departments));
SELECT setval(pg_get_serial_sequence('users', 'user_id'),               (SELECT MAX(user_id) FROM users));
SELECT setval(pg_get_serial_sequence('categories', 'category_id'),      (SELECT MAX(category_id) FROM categories));
SELECT setval(pg_get_serial_sequence('questions', 'question_id'),       (SELECT MAX(question_id) FROM questions));
SELECT setval(pg_get_serial_sequence('answers', 'answer_id'),           (SELECT MAX(answer_id) FROM answers));
SELECT setval(pg_get_serial_sequence('votes', 'vote_id'),               (SELECT MAX(vote_id) FROM votes));

COMMIT;
