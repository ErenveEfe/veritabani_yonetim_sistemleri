# BMT-311 VERİ TABANI YÖNETİM SİSTEMLERİ DÖNEM PROJESİ RAPORU

> **Kullanım Notu:** Bu rapor taslağı, *Proje-RAPOR PUANLANDIRMA* rubriğindeki tüm ana/alt başlıklara ve puan ağırlıklarına (**Toplam 100 Puan → Genel Nota %30 Etki + 70 Puan Uygulama Kriterleri**) birebir uyumlu olacak şekilde hazırlanmıştır. Köşeli parantez `[...]` içindeki öğrenci bilgisi ve ekran görüntüsü alanlarını uygulama tamamlandığında doldurarak doğrudan PDF çıktısı alabilirsiniz.

---

<div align="center">

### T.C.
### [ÜNİVERSİTE ADI]
### [FAKÜLTE ADI]
### [BÖLÜM ADI]

<br/>

# **UniVerse**
### **Üniversite Öğrencileri Kapsam Tabanlı Soru-Cevap, Yardımlaşma ve Topluluk Platformu**

<br/>

**Ders Kodu ve Adı:** BMT-311 Veri Tabanı Yönetim Sistemleri (Şube 2 / Salı)  
**Dersi Veren Öğretim Üyesi:** `[Unvan ve Ad Soyad]`  

**Hazırlayanlar:**  
`[Öğrenci 1 Ad Soyad — Öğrenci No]`  
`[Öğrenci 2 Ad Soyad — Öğrenci No]`  

**Teslim Tarihi:** `[GG.AA.2026]`

</div>

---

## İÇİNDEKİLER *(Rubrik Karşılığı: 3 Puan)*

- **1. GİRİŞ**
  - 1.1. Projenin Konusu
  - 1.2. Projenin Amacı ve Kapsamı
  - 1.3. Proje GitHub Depo Adresi
- **2. PROJE İÇERİĞİ**
  - 2.1. Sistemin Tanıtımı ve Temel Modüller
  - 2.2. Uygulama Mimarisi ve Arayüz Tasarımı
  - 2.3. Kullanılan Teknolojiler ve Seçim Gerekçeleri
- **3. VERİ TABANI TASARIM AŞAMALARI**
  - **3.1. Kavramsal Veri Tabanı Tasarımı**
    - 3.1.1. Varlıklar ve Öznitelikler
    - 3.1.2. Kavramsal Varlık-İlişki (ER) Diyagramı
    - 3.1.3. Veri Sözlüğü (*Data Dictionary*)
  - **3.2. Mantıksal Veri Tabanı Tasarımı**
    - 3.2.1. Güçlü Varlıklar (*Strong Entities*)
    - 3.2.2. Zayıf Varlıklar (*Weak Entities*)
    - 3.2.3. İlişkiler ve Kardinalite Analizi (`1:1`, `1:N`, Öz-İlişkili `1:N`, `M:N`)
    - 3.2.4. Normalizasyon Aşamaları (`UNF → 1NF → 2NF → 3NF`)
  - **3.3. Fiziksel Veri Tabanı Tasarımı**
    - 3.3.1. Fiziksel Tablolar ve Veri Tipleri
    - 3.3.2. Bütünlük Kısıtları (`PK`, `FK`, `UNIQUE`, `CHECK`, `DEFAULT`)
    - 3.3.3. İleri Düzey VTYS Nesneleri (`Procedure`, `Trigger`, `Function`, `View`, `Index`)
    - 3.3.4. İlk Verilerin Yüklenmesi (*Seed Data*)
- **4. GÜNCEL VERİTABANI VE UML DİYAGRAMI**
  - 4.1. Güncel Fiziksel İlişkisel Veritabanı Diyagramı
  - 4.2. Yazılım Mimarisi UML Sınıf (*Class*) Diyagramı
  - 4.3. Kullanıcı Rolleri ve Yetkileri Diyagramı
- **5. SONUÇ**
- **6. KAYNAKÇA**
- **EK-A: Uygulama Değerlendirme (%70 / 70 Puan) Sunum Kontrol Listesi**

---

## 1. GİRİŞ *(Rubrik Karşılığı: 6 Puan)*

### 1.1. Projenin Konusu
Üniversiteye yeni başlayan veya öğrenimine devam eden öğrenciler; akademik ders içerikleri, barınma (KYK yurtları, özel yurtlar, öğrenci evi), şehir içi ve kampüs ulaşımı, burs/staj olanakları ve sosyal yaşam gibi konularda güvenilir, güncel ve doğrudan o kampüste yaşayan akranlarından gelen bilgilere ihtiyaç duymaktadır. Genel sosyal medya platformlarında bu bilgiler dağınık, doğrulanmamış ve arandığında tekrar bulunamaz durumdadır. **UniVerse**, üniversite öğrencilerinin sorularını hedef kitle kapsamına göre (**Genel**, **Şehir**, **Üniversite** veya **Bölüm**) yöneltebildiği, doğruluk ve faydalılığın topluluk oylaması ve en iyi cevap mekanizmasıyla öne çıkarıldığı ilişkisel veri tabanı tabanlı bir soru-cevap ve yardımlaşma platformudur.

### 1.2. Projenin Amacı ve Kapsamı
Projenin temel amacı; güçlü bir **PostgreSQL** ilişkisel veri tabanı mimarisi üzerinde veri bütünlüğünü, 3NF normalizasyon kurallarını, saklı yordamları (*Stored Procedures*), tetikleyicileri (*Triggers*) ve tam metin arama yeteneklerini **C# ASP.NET Core** web arayüzü ile bütünleştirmektir.

Bu kapsamda sistem şu temel işlevleri sunar:
- Kurumsal öğrenci e-postası (`.edu.tr`) doğrulaması destekli kayıt, güvenli parola denetimi ve 3 farklı kullanıcı yetki rolü (`STUDENT`, `MODERATOR`, `ADMIN`).
- Türkiye geneli, belirli bir il, belirli bir üniversite veya belirli bir akademik bölüme özel soru sorma ve hiyerarşik cevaplama.
- Türkçe tam metin araması (`GIN Index`) ve çok boyutlu filtreleme.
- Öz-oylama engelli `+1 / -1` oylama, en iyi cevap seçimi, otomatik itibar puanı hesaplama ve puan eşiklerine göre otomatik rozet kazanımı.
- Şikayet bildirimi, moderatör inceleme kuyruğu, sıralı kullanıcı uyarı sicili ve kural ihlallerinde otomatik hesap askıya alma.

### 1.3. Proje GitHub Depo Adresi
Projenin tüm kaynak kodları, veri tabanı kurulum betikleri (`DDL`, `View/Index`, `PL/pgSQL Procedure/Trigger`, `Seed Data`) ve teknik tasarım dokümanları aşağıdaki açık GitHub deposunda barındırılmaktadır:

- **GitHub Adresi:** https://github.com/ErenveEfe/veritabani_yonetim_sistemleri

---

## 2. PROJE İÇERİĞİ *(Rubrik Karşılığı: 6 Puan)*

### 2.1. Sistemin Tanıtımı ve Temel Modüller
UniVerse web uygulaması birbirine entegre 6 ana modülden oluşur:
1. **Kimlik Doğrulama ve Profil Modülü:** Kayıt, giriş, parola karmaşıklık kontrolü (`BCrypt` hash) ve `1:1` öğrenci yaşam profili (sınıf, barınma türü, biyografi) yönetimi.
2. **Soru-Cevap ve Kapsam Modülü:** Kapsam seçerek etiketli soru oluşturma (`sp_create_question_with_tags`), soru düzenleme ve otomatik sürüm geçmişi (`trg_log_question_revision`), cevap/alt yanıt yazma ve en iyi cevap kabulü (`sp_accept_best_answer`).
3. **Arama ve Keşif Modülü:** Anahtar kelime + şehir + üniversite + bölüm + kategori + etiket + çözüldü durumu filtreleriyle çalışan gelişmiş arama sayfası (`fn_search_questions`).
4. **Oylama, İtibar ve Rozet Modülü:** Soru/cevap oylama, öz-oylama engelleme, puan hareket günlüğü (`reputation_logs`) ve otomatik rozet kazanımı (`Bronz`, `Gümüş`, `Altın`).
5. **Moderasyon ve Güvenlik Modülü:** Topluluk şikayetleri, bekleyen şikayet kuyruğu (`vw_moderation_queue`), içerik gizleme, uyarı sicili ve 3 aktif uyarıda otomatik hesap askıya alma (`sp_resolve_moderation_report`).
6. **Sistem Yönetim ve İstatistik Modülü:** Şehir, üniversite, bölüm, kategori ve rozet tanımları için CRUD ekranları ile üniversite yardımlaşma liderlik tablosu (`vw_university_help_leaderboard`).

### 2.2. Uygulama Mimarisi ve Arayüz Tasarımı
Uygulama, sorumlulukların ayrılığı (*Separation of Concerns*) ilkesine uygun **3 Katmanlı Mimari** (*Presentation Layer → Business Logic Layer → Data Access Layer*) ile geliştirilmiştir:

```mermaid
flowchart LR
    UI["Sunum Katmani (Razor Views + Bootstrap 5)"] --> CTRL["MVC Controllers (Yetki & Giris Denetimi)"]
    CTRL --> SVC["Is Katmani (Sifre Kontrolu & Is Akislari)"]
    SVC --> DAL["Veri Erisim Katmani (Npgsql Repositories)"]
    DAL --> DB[("PostgreSQL 16 (3NF Tablolar, View, Procedure, Trigger)")]
```

> **`[EKRAN GÖRÜNTÜLERİ ALANI]`:** *Buraya web uygulamasının (1) Giriş/Kayıt Paneli, (2) Ana Soru Akışı ve Arama Sayfası, (3) Soru Detay & En İyi Cevap Ekranı, (4) Moderatör/Admin Yönetim Paneli ekran görüntülerini ekleyiniz.*

### 2.3. Kullanılan Teknolojiler ve Seçim Gerekçeleri
| Katman | Teknoloji | Seçim Gerekçesi |
|---|---|---|
| **VTYS** | **PostgreSQL 16 (`PL/pgSQL`)** | Gelişmiş `CHECK` kısıtları, Kısmi Tekil İndeksler (*Partial Unique Index*), yerleşik Türkçe Tam Metin Arama (`GIN / tsvector`) ve güçlü `PROCEDURE`/`TRIGGER` desteği. |
| **Arka Uç Dili & Çatısı** | **C# (.NET 8 — ASP.NET Core MVC)** | Duyuru kısıtlarına tam uyum, güçlü tip güvenliği, yerleşik Cookie/Role kimlik doğrulama ve yüksek performans. |
| **Veri Erişim Sürücüsü** | **Npgsql (ADO.NET / Dapper)** | Parametreli SQL sorguları, `VIEW`, `FUNCTION` ve `CALL sp_...` saklı yordam çağrılarını doğrudan ve şeffaf biçimde çalıştırabilme. |
| **Güvenlik** | **BCrypt.Net + Rol Yetkilendirme** | Parolaların tuzlanmış (*salted*) tek yönlü özet olarak saklanması ve `[Authorize(Roles = "...")]` ile ekran bazlı erişim kontrolü. |
| **Ön Yüz** | **HTML5, CSS3, Bootstrap 5, JS** | Mobil ve masaüstü uyumlu (*responsive*), temiz ve erişilebilir kullanıcı deneyimi. |
| **Sürüm Kontrolü** | **Git & GitHub** | Ekip içi ortak geliştirme, şema/kod sürüm takibi ve yedekleme. |

---

## 3. VERİ TABANI TASARIM AŞAMALARI *(Toplam: 55 Puan)*

---

### 3.1. Kavramsal Veri Tabanı Tasarımı *(Rubrik Karşılığı: 20 Puan)*

#### 3.1.1. Varlıklar ve Öznitelikler
Sistemde toplam **19 ilişkisel yapı** (10 Güçlü Varlık, 2 Zayıf Varlık, 1 adet `1:1` Detay Varlığı, 3 adet `M:N` İlişki Tablosu ve 3 Hareket Varlığı) tanımlanmıştır:
- **Akademik Konum Varlıkları:** `cities` (`city_id`, `plate_code`, `city_name`, `region_name`), `universities` (`university_id`, `city_id`, `university_name`, `university_type`, `email_domain`), `departments` (`department_id`, `university_id`, `faculty_name`, `department_name`, `degree_level`).
- **Kullanıcı ve Yetki Varlıkları:** `roles` (`role_id`, `role_code`, `role_name`), `users` (`user_id`, `role_id`, `department_id`, `username`, `email`, `password_hash`, `is_edu_verified`, `reputation_points`, `account_status`), `user_profiles` (`user_id`, `full_name`, `grade_year`, `accommodation_type`, `bio`).
- **Soru-Cevap ve Sınıflandırma Varlıkları:** `categories` (`category_id`, `parent_category_id`, `category_name`, `slug`), `tags` (`tag_id`, `tag_name`, `slug`), `questions` (`question_id`, `author_id`, `category_id`, `scope_type`, `target_*`, `title`, `body`, `is_resolved`, `status`), `question_revisions` (`question_id`, `revision_no`, `old_title`, `old_body`), `answers` (`answer_id`, `question_id`, `author_id`, `parent_answer_id`, `body`, `is_accepted`, `status`), `question_tags`, `question_bookmarks`.
- **Oylama, Oyunlaştırma ve Moderasyon Varlıkları:** `votes` (`vote_id`, `voter_id`, `question_id`, `answer_id`, `vote_value`), `badges` (`badge_id`, `badge_code`, `badge_name`, `badge_tier`, `min_reputation`), `user_badges`, `reputation_logs`, `moderation_reports`, `user_warnings` (`user_id`, `warning_seq_no`, `warning_reason`, `penalty_points`).

#### 3.1.2. Kavramsal Varlık-İlişki (ER) Diyagramı

```mermaid
erDiagram
    CITIES ||--o{ UNIVERSITIES : "1:N"
    UNIVERSITIES ||--o{ DEPARTMENTS : "1:N"
    ROLES ||--o{ USERS : "1:N"
    DEPARTMENTS ||--o{ USERS : "1:N"
    USERS ||--|| USER_PROFILES : "1:1"
    CATEGORIES ||--o{ CATEGORIES : "Unary 1:N"
    CATEGORIES ||--o{ QUESTIONS : "1:N"
    USERS ||--o{ QUESTIONS : "1:N"
    QUESTIONS ||--o{ QUESTION_REVISIONS : "Zayif Varlik 1:N"
    QUESTIONS }o--o{ TAGS : "M:N (question_tags)"
    USERS }o--o{ QUESTIONS : "M:N (question_bookmarks)"
    QUESTIONS ||--o{ ANSWERS : "1:N"
    ANSWERS ||--o{ ANSWERS : "Unary 1:N"
    USERS ||--o{ ANSWERS : "1:N"
    USERS ||--o{ VOTES : "1:N"
    USERS }o--o{ BADGES : "M:N (user_badges)"
    USERS ||--o{ REPUTATION_LOGS : "1:N"
    USERS ||--o{ MODERATION_REPORTS : "1:N"
    USERS ||--o{ USER_WARNINGS : "Zayif Varlik 1:N"
```

#### 3.1.3. Veri Sözlüğü (*Data Dictionary*)
19 tablonun tüm sütunlarını, veri tiplerini, kısıtlarını ve açıklamalarını içeren tam Veri Sözlüğü [03_veritabani_tasarimi_ve_normalizasyon.md](03_veritabani_tasarimi_ve_normalizasyon.md) dokümanının **4. Bölümünde** yer almaktadır. *(Raporun PDF baskısında ilgili tablolar bu alt başlık altına doğrudan kopyalanacaktır.)*

---

### 3.2. Mantıksal Veri Tabanı Tasarımı *(Rubrik Karşılığı: 20 Puan)*

#### 3.2.1. Güçlü Varlıklar (*Strong Entities*)
Başka herhangi bir varlığa varoluşsal bağımlılığı bulunmayan ve kendi tekil `IDENTITY` birincil anahtarıyla tanımlanan 10 güçlü varlık: `roles`, `cities`, `universities`, `departments`, `users`, `categories`, `tags`, `questions`, `answers`, `badges`.

#### 3.2.2. Zayıf Varlıklar (*Weak Entities*)
Üst varlığı silindiğinde anlamını yitiren (`ON DELETE CASCADE`) ve birincil anahtarını **Sahip Varlığın PK'sı + Kısmi Anahtar (*Partial Key*)** ile oluşturan iki zayıf varlık modellenmiştir:
1. **`question_revisions (question_id, revision_no)`:** Sahip varlığı `questions`, kısmi anahtarı `revision_no` (`1, 2, 3...`). Sorunun düzenleme öncesi başlık ve metin sürümlerini tutar.
2. **`user_warnings (user_id, warning_seq_no)`:** Sahip varlığı `users`, kısmi anahtarı `warning_seq_no` (`1, 2, 3...`). Kullanıcının aldığı sıralı moderasyon uyarılarını tutar.

#### 3.2.3. İlişkiler ve Kardinalite Analizi
- **Bire-Bir (`1:1`):** `users (1) ↔ (1) user_profiles` (`user_id` hem `PK` hem `FK` olarak tanımlanmıştır).
- **Bire-Çok (`1:N`):** `cities → universities → departments → users`, `roles → users`, `users → questions → answers`.
- **Öz-İlişkili (`Unary 1:N`):** `categories.parent_category_id → categories.category_id` (üst-alt kategori ağacı) ve `answers.parent_answer_id → answers.answer_id` (cevaba alt yanıt).
- **Çoka-Çok (`M:N`):** `question_tags (question_id, tag_id)`, `question_bookmarks (user_id, question_id)` ve `user_badges (user_id, badge_id)` ara tablolarıyla `1:N` ikililerine indirgenmiştir.

#### 3.2.4. Normalizasyon Aşamaları (`UNF → 1NF → 2NF → 3NF`)
1. **UNF (Normalize Edilmemiş Form):** Soru, yazar, bölüm, üniversite, şehir, çoklu etiket listesi `[etiket1, etiket2]`, çoklu cevap listesi ve çoklu rozet bilgisinin tek satırda tutulduğu ham yapı.
2. **1NF (Birinci Normal Form):** Çok değerli hücreler ve tekrarlayan gruplar (`etiketler`, `cevaplar`, `rozetler`) ayrı satır/ilişkilere ayrıştırılarak tüm öznitelikler atomik yapılmış ve birincil anahtarlar atanmıştır.
3. **2NF (İkinci Normal Form):** Birleşik anahtarlı `(question_id, tag_id)` ve `(user_id, badge_id)` yapılarında anahtarın yalnızca bir parçasına bağımlı olan sütunlar (`tag_id -> tag_name`, `badge_id -> badge_name, min_reputation`) `tags` ve `badges` tablolarına ayrıştırılarak **kısmi bağımlılıklar** giderilmiştir.
4. **3NF (Üçüncü Normal Form):** Anahtar olmayan sütunlar arasındaki **geçişli bağımlılıklar** (`user_id -> department_id -> university_id -> city_id` ve `question_id -> category_id -> category_name`) ayrıştırılmıştır. Kullanıcı tablosunda yalnızca `department_id` tutulmuş; sorular tablosunda ise `chk_questions_scope_targets` kısıtı ile aynı anda birden fazla kapsam anahtarının doldurulması engellenerek geçişli bağımlılık tamamen ortadan kaldırılmıştır. *(Detaylı örnek veri tabloları için bkz. [03_veritabani_tasarimi_ve_normalizasyon.md](03_veritabani_tasarimi_ve_normalizasyon.md#3-normalizasyon-a%C5%9Famalar%C4%B1-unf--1nf--2nf--3nf)).*

---

### 3.3. Fiziksel Veri Tabanı Tasarımı *(Rubrik Karşılığı: 15 Puan)*

#### 3.3.1. Fiziksel Tablolar ve Veri Tipleri
PostgreSQL 16 üzerinde 19 tablo oluşturulmuştur ([01_schema_ddl.sql](../sql/01_schema_ddl.sql)). Otomatik artan anahtarlarda SQL standardı olan `GENERATED ALWAYS AS IDENTITY`, zaman damgalarında `TIMESTAMPTZ`, metin içeriklerde `VARCHAR(n)` ve `TEXT` kullanılmıştır.

#### 3.3.2. Bütünlük Kısıtları (`Constraints`)
- **Varlık ve Referans Bütünlüğü:** Tüm tablolarda `PRIMARY KEY` ve uygun silme davranışlı (`ON DELETE RESTRICT`, `ON DELETE CASCADE`, `ON DELETE SET NULL`) `FOREIGN KEY` kısıtları tanımlanmıştır.
- **İş Kuralı `CHECK` Kısıtları:** Plaka kodu aralığı (`1..81`), oy değeri (`IN (-1, 1)`), negatif olamayan itibar puanı (`>= 0`), `votes` ve `moderation_reports` tablolarında *Exclusive Arc* kısıtı ve `questions` tablosunda kapsam hedef tutarlılığı `CHECK` ile korunmuştur.
- **Kısmi Tekil İndeksler:** Soru başına en fazla bir kabul edilmiş cevap (`uq_answers_one_accepted_per_question`) ve tekil oy kuralları (`uq_votes_user_question`, `uq_votes_user_answer`) uygulanmıştır.

#### 3.3.3. İleri Düzey VTYS Nesneleri Özeti
Fiziksel şemada yer alan saklı yordam, tetikleyici, fonksiyon ve görünümler ([02_indexes_and_views.sql](../sql/02_indexes_and_views.sql), [03_functions_procedures_triggers.sql](../sql/03_functions_procedures_triggers.sql)):
- **Stored Procedures (3 adet):** `sp_create_question_with_tags`, `sp_accept_best_answer`, `sp_resolve_moderation_report`.
- **Triggers (4 adet):** `trg_validate_vote_rules`, `trg_vote_reputation_effect`, `trg_sync_user_reputation_and_badges`, `trg_log_question_revision`.
- **Functions (2 adet):** `fn_search_questions` (Türkçe `GIN` tam metin arama), `fn_calculate_user_trust_level`.
- **Views (3 adet):** `vw_question_feed_detailed`, `vw_university_help_leaderboard`, `vw_moderation_queue`.

#### 3.3.4. İlk Verilerin Yüklenmesi (*Seed Data*)
[04_seed_data.sql](../sql/04_seed_data.sql) betiği ile 3 rol, 8 şehir, 8 üniversite, 11 bölüm, 8 örnek kullanıcı ve `1:1` profilleri, 8 hiyerarşik kategori, 10 etiket, 3 rozet seviyesi, 4 kapsam türünün tamamını temsil eden 5 soru, 6 cevap, oylar, revizyon/uyarı zayıf varlık kayıtları yüklenmiş ve `setval(...)` ile sekanslar senkronize edilmiştir.

> **`[EKRAN GÖRÜNTÜSÜ ALANI]`:** *Buraya pgAdmin 4 / psql üzerinden `01`–`04` SQL betiklerinin başarıyla çalıştırıldığını ve `SELECT * FROM vw_question_feed_detailed;` sorgu çıktısını gösteren ekran görüntüsünü ekleyiniz.*

---

## 4. GÜNCEL VERİTABANI VE UML DİYAGRAMI *(Rubrik Karşılığı: 10 Puan)*

### 4.1. Güncel Fiziksel İlişkisel Veritabanı Şeması
> **`[EKRAN GÖRÜNTÜSÜ ALANI]`:** *PostgreSQL `pgAdmin 4 -> Tools -> ERD for Database` aracından alınan güncel 19 tabloluk fiziksel şema görselini yüksek çözünürlüklü olarak bu bölüme ekleyiniz.*

### 4.2. Yazılım Mimarisi UML Sınıf (*Class*) Diyagramı
C# ASP.NET Core uygulamasının katmanlı sınıf yapısını gösteren UML Sınıf Diyagramı:

```mermaid
classDiagram
    class AccountController {
        -IAuthService _authService
        +Login(LoginViewModel model) IActionResult
        +Register(RegisterViewModel model) IActionResult
        +ChangePassword(PasswordChangeDto dto) IActionResult
    }

    class QuestionController {
        -IQuestionService _questionService
        +Index(QuestionFilterDto filter) IActionResult
        +Search(QuestionSearchDto search) IActionResult
        +Create(CreateQuestionDto dto) IActionResult
        +Edit(long id, EditQuestionDto dto) IActionResult
        +Delete(long id) IActionResult
        +AcceptBestAnswer(long questionId, long answerId) IActionResult
    }

    class ModerationController {
        -IModerationService _moderationService
        +Queue() IActionResult
        +ResolveReport(ResolveReportDto dto) IActionResult
    }

    class AuthService {
        -IUserRepository _userRepo
        +ValidatePasswordPolicy(string rawPassword) bool
        +VerifyCredentialsAsync(string usernameOrEmail, string password) UserSessionDto
    }

    class QuestionService {
        -IQuestionRepository _questionRepo
        +SearchQuestionsAsync(QuestionSearchDto dto) List~QuestionFeedItem~
        +CreateWithTagsAsync(CreateQuestionDto dto) long
        +AcceptBestAnswerAsync(long qId, long aId, long actorId) void
    }

    class ModerationService {
        -IModerationRepository _modRepo
        +GetPendingQueueAsync() List~ModerationQueueItem~
        +ResolveReportAsync(ResolveReportDto dto) void
    }

    class NpgsqlQuestionRepository {
        -NpgsqlDataSource _dataSource
        +QueryFeedViewAsync() List~QuestionFeedItem~
        +CallFnSearchQuestionsAsync(QuestionSearchDto dto) List~QuestionFeedItem~
        +CallSpCreateQuestionWithTagsAsync(CreateQuestionDto dto) long
        +CallSpAcceptBestAnswerAsync(long qId, long aId, long actorId) void
    }

    AccountController --> AuthService
    QuestionController --> QuestionService
    ModerationController --> ModerationService
    QuestionService --> NpgsqlQuestionRepository
```

### 4.3. Kullanıcı Rolleri ve Yetkileri Diyagramı (*Use-Case Akışı*)

```mermaid
flowchart LR
    GUEST["Misafir Kullanici"] --> UC1["Soru Akisini Goruntuleme ve Arama"]
    GUEST --> UC2["Kayit Olma ve Giris Yapma"]

    STU["STUDENT (Ogrenci)"] --> UC1
    STU --> UC3["Kapsam Secerek Soru Sorma / Duzenleme / Silme"]
    STU --> UC4["Cevap Yazma ve En Iyi Cevap Secme"]
    STU --> UC5["Oylama (+1 / -1), Favoriye Ekleme ve Sikayet Bildirme"]
    STU --> UC6["1:1 Profil ve Barinma Bilgisi Guncelleme"]

    MOD["MODERATOR (Kampus Moderatoru)"] --> STU
    MOD --> UC7["Bekleyen Sikayet Kuyrugunu Inceleme"]
    MOD --> UC8["Icerik Gizleme ve Kullanici Uyarisi Verme"]

    ADM["ADMIN (Sistem Yoneticisi)"] --> MOD
    ADM --> UC9["Sehir, Universite, Bolum ve Kategori CRUD Yonetimi"]
    ADM --> UC10["Rozet Esiği ve Kullanici Rol/Durum Yonetimi"]
```

---

## 5. SONUÇ *(Rubrik Karşılığı: 10 Puan)*

Bu dönem projesi kapsamında üniversite öğrencilerinin bilgi paylaşımı ve dayanışma ihtiyaçlarını karşılayan **UniVerse** web platformu, **PostgreSQL 16** ve **C# ASP.NET Core** teknolojileri kullanılarak uçtan uca tasarlanmış ve gerçekleştirilmiştir.

Proje sürecinde elde edilen başlıca mühendislik kazanımları şunlardır:
1. **Veri Tutarlılığı ve 3NF Tasarım:** Şehir, üniversite ve akademik bölüm arasındaki geçişli bağımlılıkların mantıksal tasarım aşamasında ayrıştırılması ve kapsam hedeflerinin `CHECK` kısıtlarıyla denetlenmesi sayesinde veri tekrarı ve güncelleme anomalileri tamamen önlenmiştir.
2. **Veri Tabanı Katmanında İş Kuralı Güvencesi:** Öz-oylama engeli (`trg_validate_vote_rules`), soru düzenleme sürüm geçmişi (`trg_log_question_revision`), itibar puanı ve rozet otomasyonu (`trg_sync_user_reputation_and_badges`) ile satır kilitlemeli (`FOR UPDATE`) en iyi cevap ve moderasyon saklı yordamları sayesinde iş kuralları uygulama katmanından bağımsız olarak veri tabanı motoru düzeyinde güvenceye alınmıştır.
3. **Performans ve Arama Kalitesi:** Türkçe morfolojik tam metin arama (`GIN Index`) ve kısmi indeksler kullanılarak hem arama doğruluğu artırılmış hem de sorgu maliyetleri düşürülmüştür.

Gelecek çalışmalarda sisteme akademik takvim entegrasyonu, bölüm ders havuzu değerlendirmeleri ve e-posta bildirim kuyruğu eklenmesi planlanmaktadır.

---

## 6. KAYNAKÇA *(Rubrik Karşılığı: 10 Puan)*

1. R. Elmasri and S. B. Navathe, *Fundamentals of Database Systems*, 7th ed. Boston, MA, USA: Pearson, 2016.
2. A. Silberschatz, H. F. Korth, and S. Sudarshan, *Database System Concepts*, 7th ed. New York, NY, USA: McGraw-Hill, 2019.
3. T. M. Connolly and C. E. Begg, *Database Systems: A Practical Approach to Design, Implementation, and Management*, 6th ed. Harlow, UK: Pearson, 2015.
4. PostgreSQL Global Development Group, "PostgreSQL 16 Documentation — Chapter 43: PL/pgSQL SQL Procedural Language," 2026. [Çevrimiçi]. Erişim: https://www.postgresql.org/docs/16/plpgsql.html
5. PostgreSQL Global Development Group, "PostgreSQL 16 Documentation — Chapter 12: Full Text Search," 2026. [Çevrimiçi]. Erişim: https://www.postgresql.org/docs/16/textsearch.html
6. Microsoft Corporation, "ASP.NET Core MVC Overview (.NET 8)," Microsoft Learn, 2026. [Çevrimiçi]. Erişim: https://learn.microsoft.com/aspnet/core/mvc/overview
7. The Npgsql Development Team, "Npgsql — .NET Access to PostgreSQL Documentation," 2026. [Çevrimiçi]. Erişim: https://www.npgsql.org/doc/
8. OWASP Foundation, "Password Storage Cheat Sheet," OWASP Cheat Sheet Series, 2026. [Çevrimiçi]. Erişim: https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html

---

## EK-A: Uygulama Sunumu (%70 / 70 Puan) Jüri Demo Kontrol Listesi

Proje teslim sunumunda uygulama puanlarının tamamını eksiksiz göstermek için aşağıdaki sıra izlenebilir:

- [ ] **Kullanıcı Paneli ve Şifre Kontrolü (5p):** Eksik/zayıf şifreyle kayıt denemesi yapıp doğrulama uyarısını gösterin; ardından geçerli `.edu.tr` e-postası ve güçlü şifreyle kayıt olup giriş yapın.
- [ ] **Kullanıcı Yetkileri Sayısı (5p):** `STUDENT`, `MODERATOR` ve `ADMIN` hesaplarıyla giriş yaparak menü ve aksiyon farklarını gösterin.
- [ ] **Ekleme (5p) & Procedure (5p):** "Yeni Soru Sor" ekranından etiketlerle birlikte soru ekleyin (`sp_create_question_with_tags` çağrılır). Admin panelinden yeni bir kategori veya bölüm ekleyin.
- [ ] **Listeleme (5p):** Ana akış (`vw_question_feed_detailed`) ve Üniversite Liderlik Tablosu (`vw_university_help_leaderboard`) ekranlarını açın.
- [ ] **Arama (5p):** Gelişmiş Arama sayfasında anahtar kelime + üniversite/şehir + kategori filtresiyle `fn_search_questions` sonuçlarını gösterin.
- [ ] **Güncelleme (5p) & Trigger (5p):** Eklediğiniz sorunun başlığını/metnini düzenleyin ve Soru Geçmişi sekmesinde `trg_log_question_revision` tarafından otomatik oluşturulan `question_revisions` zayıf varlık kaydını gösterin.
- [ ] **Trigger & Öz-Oylama / Rozet Gösterimi:** Kendi sorunuza oy vermeyi deneyip Trigger engel mesajını gösterin; başka bir hesaptan cevap yazıp oy vererek ve *"En İyi Cevap Seç"* (`sp_accept_best_answer`) butonuna basarak itibar puanı artışını + otomatik rozet kazanımını gösterin.
- [ ] **Silme (5p):** Bir favori kaydını, cevabı veya test sorusunu arayüzden silerek listeden kalktığını gösterin.
- [ ] **Sorunsuz Çalışma (15p) & Tasarım (10p):** Moderatör hesabıyla bekleyen şikayeti `sp_resolve_moderation_report` üzerinden sonuçlandırıp uyumlu, hatasız çalışan arayüz akışını tamamlayın.
