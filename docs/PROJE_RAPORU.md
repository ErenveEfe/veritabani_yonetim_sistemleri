# BMT-311 VERİ TABANI YÖNETİM SİSTEMLERİ DÖNEM PROJESİ RAPORU

**Proje Adı:** UniVerse — Üniversite Öğrencileri Soru-Cevap ve Yardımlaşma Platformu  
**Ders:** BMT-311 Veri Tabanı Yönetim Sistemleri (Şube 2)  
**GitHub Deposu:** https://github.com/ErenveEfe/veritabani_yonetim_sistemleri  

---

## İÇİNDEKİLER

1. [Giriş](#1-giriş)
   - [1.1. Konu](#11-konu)
   - [1.2. Amaç](#12-amaç)
   - [1.3. GitHub Adresi](#13-github-adresi)
2. [Proje İçeriği](#2-proje-i̇çeriği)
   - [2.1. Tanıtım](#21-tanıtım)
   - [2.2. Tasarım](#22-tasarım)
   - [2.3. Kullanılan Teknolojiler](#23-kullanılan-teknolojiler)
3. [Veri Tabanı Tasarım Aşamaları](#3-veri-tabanı-tasarım-aşamaları)
   - [3.1. Kavramsal Tasarım](#31-kavramsal-tasarım)
   - [3.2. Mantıksal Tasarım](#32-mantıksal-tasarım)
   - [3.3. Fiziksel Tasarım](#33-fiziksel-tasarım)
4. [Güncel Veritabanı ve UML Diyagramı](#4-güncel-veritabanı-ve-uml-diyagramı)
   - [4.1. Güncel Veritabanı Envanteri](#41-güncel-veritabanı-envanteri)
   - [4.2. UML Sınıf Diyagramı](#42-uml-sınıf-diyagramı)
   - [4.3. Rol Bazlı Yetki Matrisi](#43-rol-bazlı-yetki-matrisi)
5. [Sonuç](#5-sonuç)
6. [Kaynakça](#6-kaynakça)

---

## 1. GİRİŞ

### 1.1. Konu
**UniVerse**, Türkiye genelindeki üniversite öğrencilerinin akademik dersler, barınma, kampüs ulaşımı, burs/staj ve sosyal yaşam konularında soru sorabildiği, cevap verebildiği, oylama yapabildiği ve çözüm seçebildiği ilişkisel veri tabanı tabanlı bir web uygulamasıdır.

### 1.2. Amaç
- Öğrencilerin kampüs ve genel konulardaki sorularını kategori ve üniversite kapsamına göre düzenli biçimde paylaşabilmesi.
- İlişkisel veri tabanı ilkelerinin (3NF normalizasyon, güçlü/zayıf varlıklar, referans bütünlüğü, tetikleyici, saklı yordam, görünüm ve Türkçe tam metin arama) gerçek bir C# web uygulamasında uçtan uca uygulanması.
- Çoklu kullanıcı rolleri (`ADMIN`, `MODERATOR`, `STUDENT`) ile güvenli oturum ve yetki yönetimi sağlanması.

### 1.3. GitHub Adresi
- **Depo:** https://github.com/ErenveEfe/veritabani_yonetim_sistemleri

---

## 2. PROJE İÇERİĞİ

### 2.1. Tanıtım
Uygulama 3 farklı kullanıcı rolünü destekler:
- **Öğrenci (`STUDENT`):** Kayıt olma, giriş yapma, profil ve şifre güncelleme, soru sorma, kendi sorusunu düzenleme/silme, cevap yazma, kendi cevabını silme, oylama ve kendi sorusunda en iyi cevap seçme.
- **Moderatör (`MODERATOR`):** Öğrenci yetkilerine ek olarak tüm soruları ve cevapları düzenleme, silme ve herhangi bir soruda en iyi cevap seçme.
- **Sistem Yöneticisi (`ADMIN`):** Tüm yetkilere ek olarak Yönetim Paneli üzerinden Üniversite, Akademik Bölüm, Kategori ve Kullanıcı Rol/Durum yönetimi (CRUD).

Temel ekranlar:
- **Soru Akışı (`/Questions`):** Tümü, Tüm Üniversiteler, Üniversitem ve Çözüm Bekleyenler sekmeleri ile kategori filtreleme.
- **Gelişmiş Arama (`/Questions/Search`):** Türkçe tam metin arama (`GIN` indeksi) + kapsam, üniversite, kategori ve çözüm durumu filtreleri.
- **Soru Detayı (`/Questions/Details/{id}`):** Oylama, cevap ekleme/silme, en iyi cevap seçme ve soru düzenleme geçmişi (`question_revisions`).
- **Üniversite Sıralaması (`/Home/Leaderboard`):** Üniversite bazlı öğrenci, soru, çözüm oranı ve toplam itibar tablosu.
- **Profil (`/Profile`):** Kullanıcı bilgileri, dinamik güven seviyesi, itibar puanı ve sorulan sorular.
- **Yönetim Paneli (`/Admin`):** Üniversite, Bölüm, Kategori CRUD ve kullanıcı rol/hesap durumu yönetimi.
- **Kurulum Paneli (`/Home/Setup`):** Veritabanı bağlantı durumu ve tek tıkla şema + başlangıç verisi yükleme.

### 2.2. Tasarım
Uygulama katmanlı ASP.NET Core MVC mimarisiyle geliştirilmiştir:
- **Sunum Katmanı (`Views/`):** Razor görünümleri ve Bootstrap 5 tabanlı duyarlı (responsive) arayüz.
- **Kontrol Katmanı (`Controllers/`):** İstek yönlendirme, Cookie kimlik doğrulama ve rol bazlı yetkilendirme (`[Authorize]`).
- **Veri Erişim Katmanı (`Data/`):** ORM kullanılmadan doğrudan `Npgsql` ile parametreli SQL sorguları, `VIEW` okumaları, `FUNCTION` ve `CALL` (Stored Procedure) çağrıları.
- **Veri Tabanı Katmanı (`sql/`):** Şema (`01`), indeks/görünüm (`02`), fonksiyon/tetikleyici/saklı yordam (`03`) ve başlangıç verileri (`04`).

### 2.3. Kullanılan Teknolojiler
| Katman | Teknoloji |
| :--- | :--- |
| Veri Tabanı Yönetim Sistemi | PostgreSQL 16 |
| Programlama Dili ve Çatı | C# / .NET 8 (ASP.NET Core MVC) |
| Veri Tabanı Sürücüsü | Npgsql 8.0.5 |
| Parola Güvenliği | BCrypt.Net-Next 4.0.3 + Özel Parola Karmaşıklık Kuralı |
| Arayüz | Razor Views, HTML5, CSS3, Bootstrap 5.3, Bootstrap Icons |
| Sürüm Kontrolü | Git & GitHub |

---

## 3. VERİ TABANI TASARIM AŞAMALARI

### 3.1. Kavramsal Tasarım

#### 3.1.1. Varlıklar ve Öznitelikler
1. **ROLES:** `role_id` (PK), `role_code`, `role_name`
2. **CITIES:** `city_id` (PK), `plate_code`, `city_name`
3. **UNIVERSITIES:** `university_id` (PK), `city_id` (FK), `university_name`, `university_type`, `email_domain`, `is_active`
4. **DEPARTMENTS:** `department_id` (PK), `university_id` (FK), `faculty_name`, `department_name`, `degree_level`, `is_active`
5. **USERS:** `user_id` (PK), `role_id` (FK), `department_id` (FK), `username`, `full_name`, `email`, `password_hash`, `bio`, `is_edu_verified`, `reputation_points`, `account_status`, `created_at`
6. **CATEGORIES:** `category_id` (PK), `category_name`, `slug`, `description`, `display_order`, `is_active`
7. **QUESTIONS:** `question_id` (PK), `author_id` (FK), `category_id` (FK), `scope_type`, `target_university_id` (FK), `title`, `body`, `view_count`, `is_resolved`, `status`, `created_at`
8. **QUESTION_REVISIONS (Zayıf Varlık):** `question_id` (PK, FK), `revision_no` (PK - Kısmi Anahtar), `editor_id` (FK), `old_title`, `old_body`, `edit_reason`, `edited_at`
9. **ANSWERS:** `answer_id` (PK), `question_id` (FK), `author_id` (FK), `body`, `is_accepted`, `status`, `created_at`
10. **VOTES:** `vote_id` (PK), `voter_id` (FK), `question_id` (FK), `answer_id` (FK), `vote_value`

#### 3.1.2. ER Diyagramı

```mermaid
erDiagram
    ROLES ||--o{ USERS : "sahip_olur"
    CITIES ||--o{ UNIVERSITIES : "barindirir"
    UNIVERSITIES ||--o{ DEPARTMENTS : "icerir"
    DEPARTMENTS ||--o{ USERS : "kayitlidir"
    USERS ||--o{ QUESTIONS : "sorar"
    CATEGORIES ||--o{ QUESTIONS : "siniflandirir"
    UNIVERSITIES ||--o{ QUESTIONS : "hedefler"
    QUESTIONS ||--o{ QUESTION_REVISIONS : "arsivler_zayif"
    USERS ||--o{ QUESTION_REVISIONS : "duzenler"
    QUESTIONS ||--o{ ANSWERS : "yanitlanir"
    USERS ||--o{ ANSWERS : "yazar"
    USERS ||--o{ VOTES : "oy_verir"
    QUESTIONS ||--o{ VOTES : "oylanir"
    ANSWERS ||--o{ VOTES : "oylanir"

    ROLES {
        smallint role_id PK
        varchar role_code UK
        varchar role_name
    }
    CITIES {
        smallint city_id PK
        smallint plate_code UK
        varchar city_name UK
    }
    UNIVERSITIES {
        int university_id PK
        smallint city_id FK
        varchar university_name UK
        varchar university_type
        varchar email_domain UK
        boolean is_active
    }
    DEPARTMENTS {
        int department_id PK
        int university_id FK
        varchar faculty_name
        varchar department_name
        varchar degree_level
        boolean is_active
    }
    USERS {
        bigint user_id PK
        smallint role_id FK
        int department_id FK
        varchar username UK
        varchar full_name
        varchar email UK
        varchar password_hash
        varchar bio
        boolean is_edu_verified
        int reputation_points
        varchar account_status
        timestamptz created_at
    }
    CATEGORIES {
        smallint category_id PK
        varchar category_name UK
        varchar slug UK
        varchar description
        smallint display_order
        boolean is_active
    }
    QUESTIONS {
        bigint question_id PK
        bigint author_id FK
        smallint category_id FK
        varchar scope_type
        int target_university_id FK
        varchar title
        text body
        int view_count
        boolean is_resolved
        varchar status
        timestamptz created_at
    }
    QUESTION_REVISIONS {
        bigint question_id PK,FK
        int revision_no PK
        bigint editor_id FK
        varchar old_title
        text old_body
        varchar edit_reason
        timestamptz edited_at
    }
    ANSWERS {
        bigint answer_id PK
        bigint question_id FK
        bigint author_id FK
        text body
        boolean is_accepted
        varchar status
        timestamptz created_at
    }
    VOTES {
        bigint vote_id PK
        bigint voter_id FK
        bigint question_id FK
        bigint answer_id FK
        smallint vote_value
    }
```

#### 3.1.3. Veri Sözlüğü
| Tablo | Sütun | Veri Tipi | Boş | Açıklama |
| :--- | :--- | :--- | :---: | :--- |
| `roles` | `role_id` | `SMALLINT` | Hayır | Birincil anahtar (Identity) |
| `roles` | `role_code` | `VARCHAR(30)` | Hayır | Rol kodu (`ADMIN`, `MODERATOR`, `STUDENT`) |
| `roles` | `role_name` | `VARCHAR(60)` | Hayır | Rolün Türkçe görünen adı |
| `cities` | `city_id` | `SMALLINT` | Hayır | Birincil anahtar (Identity) |
| `cities` | `plate_code` | `SMALLINT` | Hayır | İl plaka kodu (`1–81`, tekil) |
| `cities` | `city_name` | `VARCHAR(60)` | Hayır | Şehir adı (tekil) |
| `universities` | `university_id` | `INTEGER` | Hayır | Birincil anahtar (Identity) |
| `universities` | `city_id` | `SMALLINT` | Hayır | Bağlı şehir (`cities.city_id`) |
| `universities` | `university_name` | `VARCHAR(150)` | Hayır | Üniversite adı (tekil) |
| `universities` | `university_type` | `VARCHAR(15)` | Hayır | Üniversite türü (`DEVLET`, `VAKIF`) |
| `universities` | `email_domain` | `VARCHAR(100)` | Hayır | Kurumsal `.edu.tr` alan adı (tekil) |
| `universities` | `is_active` | `BOOLEAN` | Hayır | Aktiflik durumu (varsayılan `TRUE`) |
| `departments` | `department_id` | `INTEGER` | Hayır | Birincil anahtar (Identity) |
| `departments` | `university_id` | `INTEGER` | Hayır | Bağlı üniversite (`universities.university_id`) |
| `departments` | `faculty_name` | `VARCHAR(150)` | Hayır | Fakülte adı |
| `departments` | `department_name` | `VARCHAR(150)` | Hayır | Bölüm adı |
| `departments` | `degree_level` | `VARCHAR(20)` | Hayır | Öğrenim düzeyi (`ON_LISANS`, `LISANS`, `LISANSUSTU`) |
| `departments` | `is_active` | `BOOLEAN` | Hayır | Aktiflik durumu (varsayılan `TRUE`) |
| `users` | `user_id` | `BIGINT` | Hayır | Birincil anahtar (Identity) |
| `users` | `role_id` | `SMALLINT` | Hayır | Kullanıcı rolü (`roles.role_id`) |
| `users` | `department_id` | `INTEGER` | Hayır | Kayıtlı bölüm (`departments.department_id`) |
| `users` | `username` | `VARCHAR(40)` | Hayır | Kullanıcı adı (en az 3 karakter, tekil) |
| `users` | `full_name` | `VARCHAR(100)` | Hayır | Ad soyad |
| `users` | `email` | `VARCHAR(150)` | Hayır | E-posta adresi (tekil) |
| `users` | `password_hash` | `VARCHAR(255)` | Hayır | BCrypt parola özeti |
| `users` | `bio` | `VARCHAR(500)` | Evet | Kısa kullanıcı biyografisi |
| `users` | `is_edu_verified` | `BOOLEAN` | Hayır | `.edu.tr` doğrulama durumu |
| `users` | `reputation_points` | `INTEGER` | Hayır | Toplam itibar puanı (`>= 0`) |
| `users` | `account_status` | `VARCHAR(20)` | Hayır | Hesap durumu (`ACTIVE`, `SUSPENDED`, `BANNED`) |
| `users` | `created_at` | `TIMESTAMPTZ` | Hayır | Kayıt zamanı |
| `categories` | `category_id` | `SMALLINT` | Hayır | Birincil anahtar (Identity) |
| `categories` | `category_name` | `VARCHAR(80)` | Hayır | Kategori adı (tekil) |
| `categories` | `slug` | `VARCHAR(90)` | Hayır | URL dostu kısa ad (tekil) |
| `categories` | `description` | `VARCHAR(255)` | Evet | Kategori açıklaması |
| `categories` | `display_order` | `SMALLINT` | Hayır | Listeleme sırası |
| `categories` | `is_active` | `BOOLEAN` | Hayır | Aktiflik durumu |
| `questions` | `question_id` | `BIGINT` | Hayır | Birincil anahtar (Identity) |
| `questions` | `author_id` | `BIGINT` | Hayır | Soruyu soran kullanıcı (`users.user_id`) |
| `questions` | `category_id` | `SMALLINT` | Hayır | Soru kategorisi (`categories.category_id`) |
| `questions` | `scope_type` | `VARCHAR(15)` | Hayır | Kapsam türü (`GENERAL`, `UNIVERSITY`) |
| `questions` | `target_university_id` | `INTEGER` | Evet | Hedef üniversite (`UNIVERSITY` kapsamında dolu) |
| `questions` | `title` | `VARCHAR(200)` | Hayır | Soru başlığı (en az 10 karakter) |
| `questions` | `body` | `TEXT` | Hayır | Soru metni (en az 20 karakter) |
| `questions` | `view_count` | `INTEGER` | Hayır | Görüntülenme sayısı (`>= 0`) |
| `questions` | `is_resolved` | `BOOLEAN` | Hayır | En iyi cevap seçildi mi |
| `questions` | `status` | `VARCHAR(15)` | Hayır | Yayın durumu (`PUBLISHED`, `HIDDEN`, `CLOSED`) |
| `questions` | `created_at` | `TIMESTAMPTZ` | Hayır | Oluşturulma zamanı |
| `question_revisions` | `question_id` | `BIGINT` | Hayır | Bileşik PK / FK (`questions.question_id`) |
| `question_revisions` | `revision_no` | `INTEGER` | Hayır | Bileşik PK kısmi anahtar (`> 0`) |
| `question_revisions` | `editor_id` | `BIGINT` | Hayır | Düzenleyen kullanıcı (`users.user_id`) |
| `question_revisions` | `old_title` | `VARCHAR(200)` | Hayır | Güncelleme öncesi başlık |
| `question_revisions` | `old_body` | `TEXT` | Hayır | Güncelleme öncesi metin |
| `question_revisions` | `edit_reason` | `VARCHAR(200)` | Evet | Düzenleme açıklaması |
| `question_revisions` | `edited_at` | `TIMESTAMPTZ` | Hayır | Düzenleme zamanı |
| `answers` | `answer_id` | `BIGINT` | Hayır | Birincil anahtar (Identity) |
| `answers` | `question_id` | `BIGINT` | Hayır | Bağlı soru (`questions.question_id`) |
| `answers` | `author_id` | `BIGINT` | Hayır | Cevabı yazan kullanıcı (`users.user_id`) |
| `answers` | `body` | `TEXT` | Hayır | Cevap metni (en az 5 karakter) |
| `answers` | `is_accepted` | `BOOLEAN` | Hayır | En iyi cevap işareti |
| `answers` | `status` | `VARCHAR(15)` | Hayır | Yayın durumu (`PUBLISHED`, `HIDDEN`) |
| `answers` | `created_at` | `TIMESTAMPTZ` | Hayır | Oluşturulma zamanı |
| `votes` | `vote_id` | `BIGINT` | Hayır | Birincil anahtar (Identity) |
| `votes` | `voter_id` | `BIGINT` | Hayır | Oy veren kullanıcı (`users.user_id`) |
| `votes` | `question_id` | `BIGINT` | Evet | Oylanan soru (Exclusive Arc) |
| `votes` | `answer_id` | `BIGINT` | Evet | Oylanan cevap (Exclusive Arc) |
| `votes` | `vote_value` | `SMALLINT` | Hayır | Oy değeri (`+1` veya `-1`) |

---

### 3.2. Mantıksal Tasarım

#### 3.2.1. Güçlü Varlıklar ve Zayıf Varlık
- **Güçlü Varlıklar (9 adet):** Kendi birincil anahtarları ile bağımsız olarak tanımlanan tablolar: `roles`, `cities`, `universities`, `departments`, `users`, `categories`, `questions`, `answers`, `votes`.
- **Zayıf Varlık (1 adet):** `question_revisions`
  - **Sahip Varlık (Owner Entity):** `questions`
  - **Kısmi Anahtar (Partial Key):** `revision_no` (her soru için 1, 2, 3... şeklinde artar)
  - **Bileşik Birincil Anahtar:** `PRIMARY KEY (question_id, revision_no)`
  - **Varlık Bağımlılığı:** `ON DELETE CASCADE` ile soru silindiğinde tüm revizyon kayıtları otomatik silinir.

#### 3.2.2. İlişkiler
| İlişki | Kardinalite | Silme Kuralı | Açıklama |
| :--- | :---: | :--- | :--- |
| `roles` — `users` | `1:N` | `RESTRICT` | Her kullanıcının bir rolü vardır; kullanımdaki rol silinemez. |
| `cities` — `universities` | `1:N` | `RESTRICT` | Her üniversite bir şehre bağlıdır. |
| `universities` — `departments` | `1:N` | `RESTRICT` | Her bölüm bir üniversiteye bağlıdır. |
| `departments` — `users` | `1:N` | `RESTRICT` | Her kullanıcı bir bölüme kayıtlıdır. |
| `users` — `questions` | `1:N` | `RESTRICT` | Bir kullanıcı birden fazla soru sorabilir. |
| `categories` — `questions` | `1:N` | `RESTRICT` | Her soru bir kategoriye aittir. |
| `universities` — `questions` | `1:N` (opsiyonel) | `RESTRICT` | Yalnızca `UNIVERSITY` kapsamındaki sorular bir üniversiteyi hedefler. |
| `questions` — `question_revisions` | `1:N` (tanımlayıcı) | `CASCADE` | Zayıf varlık ilişkisi; soru silinince revizyonlar da silinir. |
| `questions` — `answers` | `1:N` | `CASCADE` | Bir sorunun birden fazla cevabı olabilir. |
| `users` — `answers` | `1:N` | `RESTRICT` | Bir kullanıcı birden fazla cevap yazabilir. |
| `users` — `votes` | `1:N` | `CASCADE` | Kullanıcı oyları; aynı içeriğe ikinci kez oy verilemez. |
| `questions` / `answers` — `votes` | Exclusive Arc | `CASCADE` | Bir oy ya yalnızca bir soruya ya da yalnızca bir cevaba verilir. |

#### 3.2.3. Normalleştirme Aşamaları (UNF → 1NF → 2NF → 3NF)

**1) UNF (Normalleştirilmemiş Form):**
Tüm platform verisi tek bir tabloda tutulsaydı tekrarlayan gruplar ve veri tekrarı oluşurdu:
`Platform(question_id, title, body, author_username, author_email, role_code, department_name, university_name, city_name, plate_code, category_name, answers_list, revisions_list, votes_list)`
- **Sorunlar:** `answers_list`, `revisions_list` ve `votes_list` atomik değildir (çok değerli alanlar). Aynı üniversite, şehir ve kullanıcı bilgisi her satırda tekrar eder; ekleme, güncelleme ve silme anomalileri oluşur.

**2) 1NF (Birinci Normal Form):**
Tekrarlayan gruplar ayrı tablolara çıkarılır ve her hücre atomik hale getirilir:
- `Questions_1NF(question_id, title, body, author_id, author_username, role_code, department_id, department_name, university_id, university_name, city_id, city_name, plate_code, category_id, category_name)`
- `Answers_1NF(answer_id, question_id, author_id, body, is_accepted)`
- `QuestionRevisions_1NF(question_id, revision_no, old_title, old_body, editor_id, editor_username)`
- `Votes_1NF(vote_id, voter_id, question_id, answer_id, vote_value)`

**3) 2NF (İkinci Normal Form — Kısmi Bağımlılıkların Giderilmesi):**
Bileşik anahtarlı `QuestionRevisions_1NF(question_id, revision_no)` tablosunda `editor_username` alanı bileşik anahtarın tamamına değil yalnızca `editor_id` üzerinden kullanıcıya bağımlıdır. Benzer şekilde soru tablosundaki kullanıcı ve kategori adları kendi tablolarına taşınır:
- `users(user_id, role_id, role_code, department_id, department_name, university_id, university_name, city_id, city_name, plate_code, username, full_name, email, password_hash, ...)`
- `categories(category_id, category_name, slug, description, display_order, is_active)`
- `questions(question_id, author_id, category_id, scope_type, target_university_id, title, body, ...)`
- `question_revisions(question_id, revision_no, editor_id, old_title, old_body, edit_reason, edited_at)`

**4) 3NF (Üçüncü Normal Form — Geçişli Bağımlılıkların Giderilmesi):**
`users` tablosunda anahtar olmayan sütunlar arasında geçişli bağımlılık (transitive dependency) mevcuttur:
- `user_id → role_id → role_code, role_name`
- `user_id → department_id → university_id → university_name, email_domain → city_id → city_name, plate_code`

Bu geçişli bağımlılıklar ayrıştırılarak son **10 tabloluk 3NF şema** elde edilmiştir:
- `roles(role_id, role_code, role_name)`
- `cities(city_id, plate_code, city_name)`
- `universities(university_id, city_id, university_name, university_type, email_domain, is_active)`
- `departments(department_id, university_id, faculty_name, department_name, degree_level, is_active)`
- `users(user_id, role_id, department_id, username, full_name, email, password_hash, bio, is_edu_verified, reputation_points, account_status, created_at)`
- `categories`, `questions`, `question_revisions`, `answers`, `votes`

Ayrıca türetilmiş değerler (`vote_score`, `answer_count`, `trust_level`, `resolution_rate_pct`) fiziksel tablolarda tutulmayıp `VIEW` ve `FUNCTION` üzerinden anlık hesaplanmaktadır.

---

### 3.3. Fiziksel Tasarım

#### 3.3.1. Tablolar ve Kısıtlar (`sql/01_schema_ddl.sql`)
- **Birincil Anahtarlar:** 9 güçlü tabloda `GENERATED ALWAYS AS IDENTITY`, zayıf varlık `question_revisions` tablosunda bileşik `PRIMARY KEY (question_id, revision_no)`.
- **Tekillik Kısıtları (`UNIQUE`):** `roles(role_code)`, `cities(plate_code)`, `cities(city_name)`, `universities(university_name)`, `universities(email_domain)`, `departments(university_id, department_name, degree_level)`, `users(username)`, `users(email)`, `categories(category_name)`, `categories(slug)`.
- **Doğrulama Kısıtları (`CHECK`):**
  - `chk_roles_code`: `role_code IN ('ADMIN', 'MODERATOR', 'STUDENT')`
  - `chk_cities_plate_range`: `plate_code BETWEEN 1 AND 81`
  - `chk_universities_type`: `university_type IN ('DEVLET', 'VAKIF')`
  - `chk_departments_degree`: `degree_level IN ('ON_LISANS', 'LISANS', 'LISANSUSTU')`
  - `chk_users_username_len` (`>= 3`), `chk_users_email_format` (`@` kontrolü), `chk_users_reputation_nonneg` (`>= 0`), `chk_users_status` (`ACTIVE`, `SUSPENDED`, `BANNED`)
  - `chk_questions_scope_targets`: `(scope_type = 'GENERAL' AND target_university_id IS NULL) OR (scope_type = 'UNIVERSITY' AND target_university_id IS NOT NULL)`
  - `chk_questions_title_len` (`>= 10`), `chk_questions_body_len` (`>= 20`), `chk_answers_body_len` (`>= 5`)
  - `chk_votes_value`: `vote_value IN (-1, 1)`
  - `chk_votes_exclusive_target`: `(question_id IS NOT NULL AND answer_id IS NULL) OR (question_id IS NULL AND answer_id IS NOT NULL)`

#### 3.3.2. İndeksler, Görünümler, Fonksiyonlar, Tetikleyiciler ve Saklı Yordamlar

**İndeksler (`sql/02_indexes_and_views.sql`):**
- `uq_answers_one_accepted_per_question`: Kısmi tekil indeks (`WHERE is_accepted = TRUE`) — bir soruda en fazla 1 kabul edilmiş cevap.
- `uq_votes_user_question`, `uq_votes_user_answer`: Kısmi tekil indeksler — mükerrer oylamayı engeller.
- `idx_questions_fts_tr`: `GIN (to_tsvector('turkish', title || ' ' || body))` — Türkçe tam metin aramayı hızlandırır.
- `idx_questions_status_scope_created`, `idx_questions_target_uni`, `idx_answers_question_accepted_created`: B-Tree sorgu performans indeksleri.

**Görünümler (`sql/02_indexes_and_views.sql`):**
- `vw_question_feed_detailed`: 3NF tabloları birleştirerek soru kartları için kapsam etiketi, kategori, yazar bilgisi, net oy skoru ve cevap sayısını döner.
- `vw_university_help_leaderboard`: Üniversite bazlı öğrenci sayısı, sorulan/çözülen soru, çözüm oranı (`%`) ve toplam itibar puanını raporlar.

**Fonksiyonlar (`sql/03_functions_procedures_triggers.sql`):**
- `fn_search_questions(...)`: Türkçe tam metin arama (`websearch_to_tsquery('turkish', ...)` + `ILIKE` yedeği) ve kapsam/üniversite/kategori/çözüm durumu filtrelerini çalıştırır.
- `fn_calculate_user_trust_level(p_user_id)`: `.edu.tr` doğrulama, itibar puanı, kabul edilmiş cevap sayısı ve hesap durumuna göre dinamik güven seviyesini hesaplar (`KAMPUS_ELCISI`, `GUVENILIR_REHBER`, `DOGRULANMIS_OGRENCI`, `YENI_UYE`, `KISITLI_HESAP`).

**Tetikleyiciler (`sql/03_functions_procedures_triggers.sql`):**
1. `trg_validate_vote_rules` (`BEFORE INSERT OR UPDATE ON votes`): Aktif olmayan hesapların oy kullanmasını ve kullanıcının kendi sorusuna/cevabına oy vermesini engeller.
2. `trg_vote_reputation_effect` (`AFTER INSERT OR UPDATE OR DELETE ON votes`): Oylama eklendiğinde, değiştirildiğinde veya geri çekildiğinde içerik sahibinin `users.reputation_points` puanını doğrudan günceller (Soru `+5`/`-2`, Cevap `+10`/`-2`).
3. `trg_log_question_revision` (`BEFORE UPDATE ON questions`): Soru başlığı veya metni değiştiğinde eski sürümü otomatik artan `revision_no` ile `question_revisions` zayıf varlık tablosuna kaydeder.

**Saklı Yordamlar (`sql/03_functions_procedures_triggers.sql`):**
1. `sp_create_question(...)`: Kullanıcının `ACTIVE` hesap durumunu doğrular, soruyu ekler ve `OUT p_new_question_id` döndürür.
2. `sp_accept_best_answer(...)`: Soruyu `FOR UPDATE` ile kilitler, yetki kontrolü yapar, önceki kabulü kaldırır, yeni cevabı `is_accepted = TRUE` ve soruyu `is_resolved = TRUE` yapar, cevap sahibine `+15` ve soru sahibine `+2` itibar puanı ekler.

#### 3.3.3. İlk Verilerin Yüklenmesi (`sql/04_seed_data.sql`)
Başlangıç verileri `OVERRIDING SYSTEM VALUE` ile yüklenir ve sonunda `setval(pg_get_serial_sequence(...))` çağrılarıyla tüm Identity sayaçları senkronize edilir:

| Tablo | Başlangıç Kayıt Sayısı | Örnek İçerik |
| :--- | :---: | :--- |
| `roles` | 3 | `ADMIN`, `MODERATOR`, `STUDENT` |
| `cities` | 8 | İstanbul, Ankara, İzmir, Eskişehir, Sakarya, Bursa, Antalya, Konya |
| `universities` | 8 | Sakarya Üni., İTÜ, ODTÜ, Ege, ESTÜ, Bilkent, Uludağ, Akdeniz |
| `departments` | 11 | Bilgisayar Müh., Yazılım Müh., Endüstri Müh., Elektrik-Elektronik, Tıp vb. |
| `users` | 8 | 1 Admin, 2 Moderatör, 5 Öğrenci |
| `categories` | 6 | Akademik, Barınma, Ulaşım, Burs/Staj, Sosyal Yaşam, Diğer |
| `questions` | 5 | 3 `UNIVERSITY`, 2 `GENERAL` kapsamlı soru |
| `question_revisions` | 1 | 1. sorunun ilk revizyon kaydı |
| `answers` | 4 | 2 kabul edilmiş en iyi cevap dahil 4 cevap |
| `votes` | 7 | Öz-oylama kuralına uygun örnek oylar |

**Demo Giriş Hesapları (Şifre: `UniVerse2026!`):**
- `universe_admin` (`ADMIN`)
- `mehmet_mod` (`MODERATOR`)
- `ali_yazilim` (`STUDENT`)

---

## 4. GÜNCEL VERİTABANI VE UML DİYAGRAMI

### 4.1. Güncel Veritabanı Envanteri
| Bileşen Türü | Adet | İsimler |
| :--- | :---: | :--- |
| Tablo | 10 | `roles`, `cities`, `universities`, `departments`, `users`, `categories`, `questions`, `question_revisions`, `answers`, `votes` |
| Görünüm (`VIEW`) | 2 | `vw_question_feed_detailed`, `vw_university_help_leaderboard` |
| Fonksiyon (`FUNCTION`) | 2 | `fn_search_questions`, `fn_calculate_user_trust_level` |
| Tetikleyici (`TRIGGER`) | 3 | `trg_validate_vote_rules`, `trg_vote_reputation_effect`, `trg_log_question_revision` |
| Saklı Yordam (`PROCEDURE`) | 2 | `sp_create_question`, `sp_accept_best_answer` |
| Özel İndeks (`INDEX`) | 7 | 3 Kısmi Tekil, 1 GIN FTS, 3 B-Tree |

### 4.2. UML Sınıf Diyagramı

```mermaid
classDiagram
    class DbConnectionFactory {
        -string _connectionString
        -NpgsqlDataSource _dataSource
        +OpenConnectionAsync() NpgsqlConnection
        +CheckDatabaseHealthAsync() DatabaseHealthResult
        +InitializeSchemaAndSeedAsync() Task
    }

    class PasswordPolicyService {
        +ValidatePasswordComplexity(password) tuple
        +HashPassword(rawPassword) string
        +VerifyPassword(rawPassword, hash) bool
    }

    class LookupRepository {
        +GetCitiesAsync() List~CityItem~
        +GetUniversitiesAsync() List~UniversityItem~
        +GetDepartmentsAsync() List~DepartmentOptionItem~
        +GetCategoriesAsync() List~CategoryItem~
        +AddUniversityAsync() Task
        +UpdateUniversityAsync() Task
        +DeleteUniversityAsync() Task
        +AddDepartmentAsync() Task
        +DeleteDepartmentAsync() Task
        +AddCategoryAsync() Task
        +UpdateCategoryAsync() Task
        +DeleteCategoryAsync() Task
    }

    class UserRepository {
        +FindByUsernameOrEmailAsync() UserSessionDto
        +RegisterStudentAsync() long
        +UpdatePasswordHashAsync() Task
        +GetProfilePageAsync() UserProfilePageViewModel
        +UpdateProfileAsync() Task
        +GetAllUsersForAdminAsync() List~AdminUserItem~
        +UpdateUserRoleAndStatusAsync() Task
    }

    class QuestionRepository {
        +GetFeedAsync() List~QuestionFeedItem~
        +SearchQuestionsAsync() List~QuestionFeedItem~
        +GetDetailAsync() QuestionDetailViewModel
        +CreateQuestionAsync() long
        +UpdateQuestionAsync() bool
        +DeleteQuestionAsync() bool
        +AddAnswerAsync() Task
        +DeleteAnswerAsync() bool
        +AcceptBestAnswerAsync() Task
        +CastOrToggleVoteAsync() Task
        +GetLeaderboardAsync() List~UniversityLeaderboardItem~
    }

    class AccountController {
        +Login() IActionResult
        +Register() IActionResult
        +Logout() IActionResult
        +ChangePassword() IActionResult
    }

    class QuestionsController {
        +Index() IActionResult
        +Search() IActionResult
        +Details(id) IActionResult
        +Create() IActionResult
        +Edit(id) IActionResult
        +Delete(id) IActionResult
        +AddAnswer() IActionResult
        +AcceptAnswer() IActionResult
        +Vote() IActionResult
    }

    class ProfileController {
        +Index(id) IActionResult
        +Edit() IActionResult
    }

    class AdminController {
        +Index() IActionResult
        +AddUniversity() IActionResult
        +UpdateUniversity() IActionResult
        +DeleteUniversity() IActionResult
        +AddDepartment() IActionResult
        +DeleteDepartment() IActionResult
        +AddCategory() IActionResult
        +UpdateCategory() IActionResult
        +DeleteCategory() IActionResult
        +UpdateUserRoleStatus() IActionResult
    }

    class HomeController {
        +Index() IActionResult
        +Leaderboard() IActionResult
        +Setup() IActionResult
        +InitializeDatabase() IActionResult
    }

    LookupRepository --> DbConnectionFactory
    UserRepository --> DbConnectionFactory
    QuestionRepository --> DbConnectionFactory
    AccountController --> UserRepository
    AccountController --> LookupRepository
    AccountController --> PasswordPolicyService
    QuestionsController --> QuestionRepository
    QuestionsController --> LookupRepository
    ProfileController --> UserRepository
    ProfileController --> LookupRepository
    AdminController --> LookupRepository
    AdminController --> UserRepository
    HomeController --> DbConnectionFactory
    HomeController --> QuestionRepository
```

### 4.3. Rol Bazlı Yetki Matrisi
| İşlem | Ziyaretçi | `STUDENT` | `MODERATOR` | `ADMIN` |
| :--- | :---: | :---: | :---: | :---: |
| Soru listeleme, arama, detay ve sıralama | Evet | Evet | Evet | Evet |
| Soru sorma ve cevap yazma | Hayır | Evet | Evet | Evet |
| Kendi soru/cevabını düzenleme ve silme | Hayır | Evet | Evet | Evet |
| Oylama ve kendi sorusunda en iyi cevap seçme | Hayır | Evet | Evet | Evet |
| Başkasının soru/cevabını düzenleme/silme ve çözüm seçme | Hayır | Hayır | Evet | Evet |
| Üniversite, Bölüm, Kategori CRUD ve Kullanıcı Rol Yönetimi | Hayır | Hayır | Hayır | Evet |

---

## 5. SONUÇ

UniVerse projesi, BMT-311 Veri Tabanı Yönetim Sistemleri dersi kapsamında belirlenen tüm zorunlu kriterleri eksiksiz karşılayacak şekilde geliştirilmiştir:
- **PostgreSQL 16** üzerinde **3NF** kurallarına uygun 10 tabloluk sade ve tutarlı bir şema oluşturulmuş; güçlü varlıkların yanında `question_revisions` zayıf varlığı tasarlanmıştır.
- **C# ASP.NET Core MVC (.NET 8)** arayüzü üzerinden Soru, Üniversite ve Kategori başta olmak üzere çoklu nesnede Ekleme, Listeleme, Güncelleme ve Silme (CRUD) işlemleri gerçekleştirilmiştir.
- **3 Tetikleyici (Trigger)**, **2 Saklı Yordam (Stored Procedure)**, **2 Görünüm (View)**, **2 Fonksiyon (Function)** ve **GIN Türkçe Tam Metin Arama** doğrudan web arayüzüne bağlanarak test edilmiştir.
- **BCrypt** parola doğrulama ve **3 kullanıcı rolü** (`ADMIN`, `MODERATOR`, `STUDENT`) ile güvenli erişim sağlanmış, uygulama ayrıca bağımsız çalıştırılabilir (`UniVerse.exe`) hale getirilmiştir.

---

## 6. KAYNAKÇA

1. Elmasri, R., & Navathe, S. B. (2016). *Fundamentals of Database Systems* (7th ed.). Pearson Education.
2. Silberschatz, A., Korth, H. F., & Sudarshan, S. (2020). *Database System Concepts* (7th ed.). McGraw-Hill Education.
3. PostgreSQL Global Development Group. (2024). *PostgreSQL 16 Documentation — Data Definition, Triggers, Procedures, Full Text Search*. https://www.postgresql.org/docs/16/
4. Microsoft Learn. (2024). *ASP.NET Core MVC (.NET 8) Documentation*. https://learn.microsoft.com/en-us/aspnet/core/
5. Npgsql Development Team. (2024). *Npgsql — .NET Data Provider for PostgreSQL*. https://www.npgsql.org/doc/
6. Bootstrap Team. (2024). *Bootstrap 5.3 Documentation*. https://getbootstrap.com/docs/5.3/
