# Aşama 2: UniVerse Veri Tabanı Tasarımı ve Normalizasyon (Kavramsal, Mantıksal ve Fiziksel Şema)

Bu doküman, [Proje-RAPOR PUANLANDIRMA.pdf](../Proje-RAPOR%20PUANLANDIRMA.pdf) içerisindeki **Veri Tabanı Tasarım Aşamaları (Kavramsal: 20p + Mantıksal: 20p + Fiziksel: 15p = 55 Puan)** kriterlerinin tamamını karşılayacak şekilde **UniVerse** veri tabanının kavramsal, mantıksal, normalizasyon (`UNF → 1NF → 2NF → 3NF`) ve fiziksel PostgreSQL şema tasarımını içerir.

---

## 1. Kavramsal Veri Tabanı Tasarımı

Kavramsal tasarımda sistemdeki tüm bilgi gereksinimleri; uygulama dilinden ve fiziksel VTYS detaylarından bağımsız olarak varlıklar, öznitelikler ve varlıklar arası ilişkiler düzeyinde modellenmiştir.

### 1.1. Varlık Sınıflarının Özeti (Toplam 19 Tablo)

| Grup | Tablo Adı | Varlık / Tablo Türü | Temel Rolü |
|---|---|---|---|
| **Akademik Konum** | `cities` | Güçlü Varlık | Türkiye'deki 81 ili ve coğrafi bölgeleri tutar. |
| **Akademik Konum** | `universities` | Güçlü Varlık | Üniversiteleri, türlerini (`DEVLET`/`VAKIF`) ve `.edu.tr` alan adlarını tutar. |
| **Akademik Konum** | `departments` | Güçlü Varlık | Üniversitelere bağlı fakülte ve akademik bölümleri tutar. |
| **Kimlik & Yetki** | `roles` | Güçlü Varlık | Kullanıcı yetki gruplarını (`STUDENT`, `MODERATOR`, `ADMIN`) tanımlar. |
| **Kimlik & Yetki** | `users` | Güçlü Varlık | Kullanıcı giriş bilgilerini, bağlı bölümü, itibar puanını ve hesap durumunu tutar. |
| **Kimlik & Yetki** | `user_profiles` | `1:1` Detay Varlığı | Öğrencinin ad-soyad, sınıf, barınma tipi ve biyografi bilgilerini tutar. |
| **Taksonomi** | `categories` | Güçlü Varlık (Öz-İlişkili) | Ana ve alt soru kategorilerini hiyerarşik olarak sınıflandırır. |
| **Taksonomi** | `tags` | Güçlü Varlık | Soruları etiketlemek için kullanılan anahtar kavramları tutar. |
| **Soru-Cevap** | `questions` | Güçlü Varlık | Kapsam hedefli (`GENERAL`, `CITY`, `UNIVERSITY`, `DEPARTMENT`) soruları tutar. |
| **Soru-Cevap** | `question_revisions` | **Zayıf Varlık (#1)** | Düzenlenen soruların önceki başlık/metin sürümlerini sıra numarasıyla tutar. |
| **Soru-Cevap** | `question_tags` | `M:N` Ara Tablo | Sorular ile etiketler arasındaki çoka-çok ilişkiyi çözer. |
| **Soru-Cevap** | `question_bookmarks` | `M:N` Ara Tablo | Kullanıcıların favoriye aldığı soruları tutar. |
| **Soru-Cevap** | `answers` | Güçlü Varlık (Öz-İlişkili) | Sorulara verilen cevapları, alt yanıtları ve en iyi cevap durumunu tutar. |
| **Etkileşim & Oyunlaştırma** | `votes` | Hareket Varlığı | Soru ve cevaplara verilen `+1` / `-1` oyları tutar. |
| **Etkileşim & Oyunlaştırma** | `badges` | Güçlü Varlık | Kazanılabilir rozet tanımlarını ve puan eşiklerini tutar. |
| **Etkileşim & Oyunlaştırma** | `user_badges` | `M:N` Ara Tablo | Kullanıcıların kazandığı rozetleri ve kazanım tarihini tutar. |
| **Etkileşim & Oyunlaştırma** | `reputation_logs` | Hareket Varlığı | İtibar puanı artış/azalış hareketlerinin denetim izini tutar. |
| **Moderasyon** | `moderation_reports` | Hareket Varlığı | Uygunsuz soru/cevap şikayetlerini ve moderatör kararlarını tutar. |
| **Moderasyon** | `user_warnings` | **Zayıf Varlık (#2)** | Kural ihlali yapan kullanıcılara verilen sıralı uyarı sicilini tutar. |

### 1.2. Varlık-İlişki (ER) Diyagramı

```mermaid
erDiagram
    CITIES ||--o{ UNIVERSITIES : "barindirir (1:N)"
    UNIVERSITIES ||--o{ DEPARTMENTS : "icerir (1:N)"
    ROLES ||--o{ USERS : "yetkilendirir (1:N)"
    DEPARTMENTS ||--o{ USERS : "kayitlidir (1:N)"
    USERS ||--|| USER_PROFILES : "sahiptir (1:1)"

    CATEGORIES ||--o{ CATEGORIES : "ust_kategori (1:N)"
    CATEGORIES ||--o{ QUESTIONS : "kategorize_eder (1:N)"
    CITIES ||--o{ QUESTIONS : "sehir_kapsami (1:N)"
    UNIVERSITIES ||--o{ QUESTIONS : "universite_kapsami (1:N)"
    DEPARTMENTS ||--o{ QUESTIONS : "bolum_kapsami (1:N)"

    USERS ||--o{ QUESTIONS : "sorar (1:N)"
    QUESTIONS ||--o{ QUESTION_REVISIONS : "surum_gecmisi (Zayif 1:N)"
    QUESTIONS ||--o{ QUESTION_TAGS : "etiketlenir"
    TAGS ||--o{ QUESTION_TAGS : "kullanilir"
    USERS ||--o{ QUESTION_BOOKMARKS : "favoriler"
    QUESTIONS ||--o{ QUESTION_BOOKMARKS : "favorilenir"

    QUESTIONS ||--o{ ANSWERS : "cevaplanir (1:N)"
    USERS ||--o{ ANSWERS : "cevap_yazar (1:N)"
    ANSWERS ||--o{ ANSWERS : "alt_yanit (1:N)"

    USERS ||--o{ VOTES : "oy_verir (1:N)"
    QUESTIONS ||--o{ VOTES : "soru_oyu (0..N)"
    ANSWERS ||--o{ VOTES : "cevap_oyu (0..N)"

    USERS ||--o{ REPUTATION_LOGS : "puan_kaydi (1:N)"
    USERS ||--o{ USER_BADGES : "kazanir"
    BADGES ||--o{ USER_BADGES : "verilir"

    USERS ||--o{ MODERATION_REPORTS : "sikayet_eder (1:N)"
    QUESTIONS ||--o{ MODERATION_REPORTS : "sikayet_konusu_soru"
    ANSWERS ||--o{ MODERATION_REPORTS : "sikayet_konusu_cevap"
    USERS ||--o{ USER_WARNINGS : "uyari_alir (Zayif 1:N)"
```

---

## 2. Mantıksal Veri Tabanı Tasarımı

### 2.1. Güçlü Varlıklar (Strong Entities)
Varlığı başka bir varlığa bağımlı olmayan ve kendi bağımsız birincil anahtarına (`PRIMARY KEY`) sahip olan varlıklardır:
- `roles (role_id)`
- `cities (city_id)`
- `universities (university_id)`
- `departments (department_id)`
- `users (user_id)`
- `categories (category_id)`
- `tags (tag_id)`
- `questions (question_id)`
- `answers (answer_id)`
- `badges (badge_id)`

### 2.2. Zayıf Varlıklar (Weak Entities)
Kendi öznitelikleri tek başına benzersiz tanımlama sağlamayan, varlığı üst (sahip / *owner*) varlığa bağımlı olan ve birincil anahtarını **Sahip Varlığın PK'sı + Kısmi Anahtar (*Partial Key / Discriminator*)** birleşimiyle oluşturan iki zayıf varlık tasarlanmıştır:

1. **`question_revisions` (Soru Revizyon Geçmişi):**
   - **Sahip Varlık (*Owner Entity*):** `questions`
   - **Tanımlayıcı İlişki:** `ON DELETE CASCADE` (Soru silindiğinde revizyon geçmişi anlamını yitirir ve silinir).
   - **Kısmi Anahtar (*Discriminator*):** `revision_no` (`1, 2, 3...` — yalnızca ilgili soru içinde benzersizdir).
   - **Birleşik Birincil Anahtar:** `PRIMARY KEY (question_id, revision_no)`

2. **`user_warnings` (Kullanıcı Uyarı Sicili):**
   - **Sahip Varlık (*Owner Entity*):** `users`
   - **Tanımlayıcı İlişki:** `ON DELETE CASCADE` (Kullanıcı silindiğinde uyarı sicili de silinir).
   - **Kısmi Anahtar (*Discriminator*):** `warning_seq_no` (`1, 2, 3...` — kullanıcının kaçıncı uyarısı olduğunu gösterir).
   - **Birleşik Birincil Anahtar:** `PRIMARY KEY (user_id, warning_seq_no)`

### 2.3. İlişki Türlerinin Mantıksal Eşleştirilmesi

1. **Bire-Bir (`1:1`) İlişki — `users` ↔ `user_profiles`:**
   - Kimlik doğrulama ve oturum sorgularında sürekli okunan hafif `users` tablosu ile yalnızca profil sayfasında/detay kartında okunan geniş metin ve kampüs yaşam alanları (`bio`, `avatar_url`, `accommodation_type`, `grade_year`) ayrılmıştır.
   - `user_profiles.user_id` hem `PRIMARY KEY` hem de `users(user_id)` tablosuna `FOREIGN KEY` olarak tanımlanarak gerçek `1:1` kardinalite veri tabanı düzeyinde garanti altına alınmıştır.

2. **Bire-Çok (`1:N`) İlişkiler:**
   - `cities (1) ─── (N) universities (1) ─── (N) departments (1) ─── (N) users`
   - `roles (1) ─── (N) users`
   - `users (1) ─── (N) questions (1) ─── (N) answers`
   - **Öz-İlişkili (`Unary 1:N`):** `categories.parent_category_id -> categories.category_id` ve `answers.parent_answer_id -> answers.answer_id`.

3. **Çoka-Çok (`M:N`) İlişkiler (Ara Tablolarla Çözümlenmiş):**
   - `questions (M) ─── (N) tags` → **`question_tags (question_id, tag_id)`**
   - `users (M) ─── (N) questions` → **`question_bookmarks (user_id, question_id)`**
   - `users (M) ─── (N) badges` → **`user_badges (user_id, badge_id, awarded_at)`**

4. **Ayrık Yay (*Exclusive Arc*) Kısıtları:**
   - `votes` ve `moderation_reports` tablolarında bir kaydın aynı anda hem soruya hem cevaba bağlanmasını önlemek için `CHECK ((question_id IS NOT NULL AND answer_id IS NULL) OR (question_id IS NULL AND answer_id IS NOT NULL))` kısıtı uygulanmıştır.

---

## 3. Normalizasyon Aşamaları (`UNF → 1NF → 2NF → 3NF`)

Aşağıda UniVerse sistemindeki verilerin normalize edilmemiş ham forum formundan (**UNF**) başlayarak adım adım **Üçüncü Normal Form (3NF)** düzeyine nasıl taşındığı gösterilmektedir.

### 3.1. Normalize Edilmemiş Form (UNF — Unnormalized Form)
Ham sistemde bir sorunun, soruyu soran öğrencinin üniversite/şehir bilgisinin, çoklu etiketlerinin, kazandığı rozetlerin ve soruya gelen çoklu cevapların tek bir tabloda tutulduğunu varsayalım:

`UNF_FORUM_KAYDI`:
| soru_id | soru_baslik | kategori_adi | yazar_id | yazar_kadi | bolum_id | bolum_adi | uni_id | uni_adi | sehir_plaka | sehir_adi | yazar_rozetleri *(Çok Değerli)* | etiketler *(Tekrarlayan Grup)* | cevaplar *(Tekrarlayan Grup)* |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 101 | Esentepe ulaşım saatleri? | Ulaşım | 5 | ali_sau | 12 | Bilgisayar Müh. | 3 | Sakarya Üni. | 54 | Sakarya | `[İlk Yardım (Bronz, 10p), Kampüs Rehberi (Gümüş, 50p)]` | `[kampus-ring, ulasim]` | `[(Cevap1: mert_sau, "Ring 15 dk bir kalkar", +10), (Cevap2: zeynep_sau, "Belediye 29 numara da gider", +5)]` |

**UNF Sorunları:**
- Hücrelerde atomik olmayan listeler ve iç içe kayıt grupları (`yazar_rozetleri`, `etiketler`, `cevaplar`) bulunmaktadır.
- Ekleme, silme ve güncelleme anomalileri (*insertion, deletion, update anomalies*) mevcuttur (örneğin henüz soru sormamış bir üniversite veya bölüm sisteme kaydedilemez; Sakarya Üniversitesi'nin adı değişirse binlerce satır güncellenmelidir).

---

### 3.2. Birinci Normal Form (1NF — First Normal Form)
**Kural:** Tüm öznitelikler atomik (bölünemez) değerler içermeli, tekrarlayan gruplar kaldırılmalı ve her satırı benzersiz tanımlayan bir birincil anahtar belirlenmelidir.

Tekrarlayan gruplar satırlara/alt ilişkilere açılarak atomik yapı elde edilir:

1. **`SORU_ETIKET_1NF`** — Birleşik Anahtar: `(soru_id, etiket_id)`
   `(soru_id, etiket_id, soru_baslik, kategori_id, kategori_adi, yazar_id, yazar_kadi, bolum_id, bolum_adi, uni_id, uni_adi, sehir_id, sehir_adi, etiket_adi)`
2. **`CEVAP_1NF`** — Anahtar: `(cevap_id)`
   `(cevap_id, soru_id, cevap_yazar_id, cevap_metni, kabul_edildi_mi)`
3. **`KULLANICI_ROZET_1NF`** — Birleşik Anahtar: `(yazar_id, rozet_id)`
   `(yazar_id, rozet_id, rozet_adi, rozet_seviyesi, min_itibar_puani, kazanilma_tarihi)`

**1NF Sonrası Devam Eden Sorun:** `SORU_ETIKET_1NF` ve `KULLANICI_ROZET_1NF` tablolarında birleşik birincil anahtar vardır ve anahtar olmayan sütunların bir kısmı anahtarın yalnızca bir parçasına bağımlıdır (**Kısmi Bağımlılık**).

---

### 3.3. İkinci Normal Form (2NF — Second Normal Form)
**Kural:** Tablo 1NF'de olmalı ve anahtar olmayan hiçbir öznitelik, birleşik birincil anahtarın bir alt kümesine **kısmi fonksiyonel bağımlılık (*Partial Dependency*)** göstermemelidir.

Tespit edilen kısmi bağımlılıklar:
- `{soru_id, etiket_id}` anahtarında:
  - `soru_id -> soru_baslik, kategori_id, kategori_adi, yazar_id, yazar_kadi, bolum_id, bolum_adi, uni_id, uni_adi, sehir_id, sehir_adi` *(Yalnızca `soru_id`'ye bağımlı!)*
  - `etiket_id -> etiket_adi` *(Yalnızca `etiket_id`'ye bağımlı!)*
- `{yazar_id, rozet_id}` anahtarında:
  - `rozet_id -> rozet_adi, rozet_seviyesi, min_itibar_puani` *(Yalnızca `rozet_id`'ye bağımlı!)*
  - `{yazar_id, rozet_id} -> kazanilma_tarihi` *(Tam bağımlı — ara tabloda kalır!)*

**2NF Ayrıştırması:**
- `TAGS (tag_id PK, tag_name, slug)`
- `QUESTION_TAGS (question_id PK/FK, tag_id PK/FK, created_at)` — *Tam fonksiyonel bağımlı!*
- `BADGES (badge_id PK, badge_name, badge_tier, min_reputation)`
- `USER_BADGES (user_id PK/FK, badge_id PK/FK, awarded_at)` — *Tam fonksiyonel bağımlı!*
- `SORU_2NF (question_id PK, title, category_id, category_name, author_id, username, department_id, department_name, university_id, university_name, city_id, city_name)`

**2NF Sonrası Devam Eden Sorun:** `SORU_2NF` tablosunda birincil anahtar tek sütunludur (`question_id`), dolayısıyla 2NF sağlanmıştır; ancak anahtar olmayan sütunlar birbirlerini belirlemektedir (**Geçişli Bağımlılık**).

---

### 3.4. Üçüncü Normal Form (3NF — Third Normal Form)
**Kural:** Tablo 2NF'de olmalı ve anahtar olmayan hiçbir öznitelik, birincil anahtara başka bir anahtar olmayan öznitelik üzerinden **geçişli bağımlılık (*Transitive Dependency*: $X \to Y \to Z$)** göstermemelidir.

`SORU_2NF` ve kullanıcı yapısında tespit edilen geçişli bağımlılık zincirleri:
1. `question_id -> category_id -> category_name`
2. `question_id -> author_id -> username, department_id`
3. `author_id -> department_id -> department_name, university_id`
4. `department_id -> university_id -> university_name, email_domain, city_id`
5. `university_id -> city_id -> city_name, plate_code`

**3NF Ayrıştırması (Nihai Şema):**
Geçişli bağımlılığa yol açan her belirleyici (*determinant*) kendi tablosuna birincil anahtar olarak taşınmıştır:
- `cities (city_id PK, plate_code, city_name, region_name)`
- `universities (university_id PK, city_id FK, university_name, university_type, email_domain, ...)`
- `departments (department_id PK, university_id FK, faculty_name, department_name, degree_level)`
- `users (user_id PK, role_id FK, department_id FK, username, email, password_hash, ...)`
  *(Dikkat: `users` tablosunda `university_id` veya `city_id` **tutulmamıştır**; aksi halde `department_id -> university_id -> city_id` geçişli bağımlılığı oluşurdu!)*
- `categories (category_id PK, parent_category_id FK, category_name, slug, ...)`
- `questions (question_id PK, author_id FK, category_id FK, scope_type, target_city_id FK, target_university_id FK, target_department_id FK, title, body, ...)`
  *(Dikkat: `CHECK` kısıtı ile `target_city_id`, `target_university_id` ve `target_department_id` alanlarından en fazla birinin dolu olmasına izin verilerek `target_department_id -> target_university_id -> target_city_id` geçişli bağımlılığı kesin olarak engellenmiştir!)*

> **Fiziksel Tasarım Notu (Türetilmiş Durum Özniteliği):**
> Soruların net oy toplamı ve cevap sayısı 3NF gereği `questions` tablosunda sütun olarak tutulmayıp `VIEW` üzerinden hesaplanmaktadır. Yalnızca `users.reputation_points` alanı, rozet eşik kontrollerinin her oy işleminde tüm geçmiş tabloyu taramadan $O(1)$ sürede çalışabilmesi için `reputation_logs` tablosuna bağlı `Trigger` tarafından senkronize edilen denetimli fiziksel durum alanı olarak konumlandırılmıştır.

---

## 4. Fiziksel Tasarım ve Veri Sözlüğü (Data Dictionary)

Fiziksel şema **PostgreSQL 16+** üzerinde tasarlanmıştır. Tüm birincil anahtarlarda SQL standardı olan `GENERATED ALWAYS AS IDENTITY` ve tüm zaman damgalarında saat dilimi duyarlı `TIMESTAMPTZ` tercih edilmiştir.

### Tablo 1: `roles` (Kullanıcı Rolleri)
| Sütun Adı | Veri Tipi | Kısıtlar | Açıklama |
|---|---|---|---|
| `role_id` | `SMALLINT` | `PK, IDENTITY` | Rol benzersiz kimlik numarası |
| `role_code` | `VARCHAR(30)` | `NOT NULL, UNIQUE` | Sistem içi rol kodu (`ADMIN`, `MODERATOR`, `STUDENT`) |
| `role_name` | `VARCHAR(60)` | `NOT NULL` | Arayüzde gösterilen Türkçe rol adı |
| `description` | `VARCHAR(255)` | `NULL` | Rolün yetki kapsamı açıklaması |
| `created_at` | `TIMESTAMPTZ` | `NOT NULL, DEFAULT NOW()` | Kayıt oluşturulma zamanı |

### Tablo 2: `cities` (Şehirler)
| Sütun Adı | Veri Tipi | Kısıtlar | Açıklama |
|---|---|---|---|
| `city_id` | `SMALLINT` | `PK, IDENTITY` | Şehir benzersiz kimlik numarası |
| `plate_code` | `SMALLINT` | `NOT NULL, UNIQUE, CHECK (1..81)` | Türkiye il plaka kodu |
| `city_name` | `VARCHAR(60)` | `NOT NULL, UNIQUE` | Şehir adı |
| `region_name` | `VARCHAR(40)` | `NOT NULL` | Coğrafi bölge adı (Marmara, İç Anadolu vb.) |

### Tablo 3: `universities` (Üniversiteler)
| Sütun Adı | Veri Tipi | Kısıtlar | Açıklama |
|---|---|---|---|
| `university_id` | `INTEGER` | `PK, IDENTITY` | Üniversite benzersiz kimliği |
| `city_id` | `SMALLINT` | `NOT NULL, FK -> cities(city_id) ON DELETE RESTRICT` | Üniversitenin bulunduğu şehir |
| `university_name` | `VARCHAR(150)` | `NOT NULL, UNIQUE` | Üniversite resmi adı |
| `university_type` | `VARCHAR(15)` | `NOT NULL, CHECK ('DEVLET', 'VAKIF')` | Üniversite statüsü |
| `email_domain` | `VARCHAR(100)` | `NOT NULL, UNIQUE` | Kurumsal öğrenci e-posta uzantısı (`sakarya.edu.tr` vb.) |
| `website_url` | `VARCHAR(200)` | `NULL` | Resmi web adresi |
| `founded_year` | `SMALLINT` | `NULL, CHECK (1453..2100)` | Kuruluş yılı |
| `is_active` | `BOOLEAN` | `NOT NULL, DEFAULT TRUE` | Aktiflik durumu |

### Tablo 4: `departments` (Akademik Bölümler)
| Sütun Adı | Veri Tipi | Kısıtlar | Açıklama |
|---|---|---|---|
| `department_id` | `INTEGER` | `PK, IDENTITY` | Bölüm benzersiz kimliği |
| `university_id` | `INTEGER` | `NOT NULL, FK -> universities(university_id) ON DELETE RESTRICT` | Bağlı olduğu üniversite |
| `faculty_name` | `VARCHAR(150)` | `NOT NULL` | Fakülte veya yüksekokul adı |
| `department_name` | `VARCHAR(150)` | `NOT NULL` | Bölüm/program adı (`UNIQUE(university_id, department_name, degree_level)`) |
| `degree_level` | `VARCHAR(20)` | `NOT NULL, CHECK ('ON_LISANS', 'LISANS', 'LISANSUSTU')` | Öğrenim düzeyi |
| `is_active` | `BOOLEAN` | `NOT NULL, DEFAULT TRUE` | Aktiflik durumu |

### Tablo 5: `users` (Kullanıcı Hesapları)
| Sütun Adı | Veri Tipi | Kısıtlar | Açıklama |
|---|---|---|---|
| `user_id` | `BIGINT` | `PK, IDENTITY` | Kullanıcı benzersiz kimliği |
| `role_id` | `SMALLINT` | `NOT NULL, FK -> roles(role_id) ON DELETE RESTRICT` | Kullanıcının yetki rolü |
| `department_id` | `INTEGER` | `NOT NULL, FK -> departments(department_id) ON DELETE RESTRICT` | Öğrencinin kayıtlı olduğu bölüm |
| `username` | `VARCHAR(40)` | `NOT NULL, UNIQUE, CHECK (LENGTH >= 3)` | Benzersiz kullanıcı adı |
| `email` | `VARCHAR(150)` | `NOT NULL, UNIQUE` | E-posta adresi |
| `password_hash` | `VARCHAR(255)` | `NOT NULL` | `BCrypt`/`PBKDF2` ile özetlenmiş parola |
| `is_edu_verified` | `BOOLEAN` | `NOT NULL, DEFAULT FALSE` | `.edu.tr` kurumsal e-posta doğrulama durumu |
| `reputation_points` | `INTEGER` | `NOT NULL, DEFAULT 0, CHECK (>= 0)` | Toplam itibar puanı |
| `account_status` | `VARCHAR(20)` | `NOT NULL, DEFAULT 'ACTIVE', CHECK ('ACTIVE','SUSPENDED','BANNED')` | Hesap erişim durumu |
| `created_at` | `TIMESTAMPTZ` | `NOT NULL, DEFAULT NOW()` | Kayıt tarihi |
| `last_login_at` | `TIMESTAMPTZ` | `NULL` | Son başarılı giriş zamanı |

### Tablo 6: `user_profiles` (`1:1` Öğrenci Profil Detayı)
| Sütun Adı | Veri Tipi | Kısıtlar | Açıklama |
|---|---|---|---|
| `user_id` | `BIGINT` | `PK, FK -> users(user_id) ON DELETE CASCADE` | `1:1` bağlı kullanıcı kimliği |
| `full_name` | `VARCHAR(100)` | `NOT NULL` | Ad ve soyad |
| `grade_year` | `SMALLINT` | `NULL, CHECK (0..6)` | Sınıf düzeyi (`0`: Hazırlık, `1-6`: Sınıf) |
| `accommodation_type` | `VARCHAR(25)` | `NULL, CHECK ('KYK','OZEL_YURT','OGRENCI_EVI','AILE_YANI','DIGER')` | Öğrencinin barınma türü |
| `bio` | `VARCHAR(500)` | `NULL` | Kısa özgeçmiş ve ilgi alanları |
| `avatar_url` | `VARCHAR(255)` | `NULL` | Profil fotoğrafı bağlantısı |
| `updated_at` | `TIMESTAMPTZ` | `NOT NULL, DEFAULT NOW()` | Son profil güncelleme zamanı |

### Tablo 7: `categories` (Kategoriler — Öz-İlişkili `1:N`)
| Sütun Adı | Veri Tipi | Kısıtlar | Açıklama |
|---|---|---|---|
| `category_id` | `SMALLINT` | `PK, IDENTITY` | Kategori kimliği |
| `parent_category_id` | `SMALLINT` | `NULL, FK -> categories(category_id) ON DELETE SET NULL` | Üst kategori referansı |
| `category_name` | `VARCHAR(80)` | `NOT NULL, UNIQUE` | Kategori adı |
| `slug` | `VARCHAR(90)` | `NOT NULL, UNIQUE` | URL uyumlu kısa ad |
| `icon_name` | `VARCHAR(50)` | `NULL` | Arayüz ikon kodu |
| `description` | `VARCHAR(255)` | `NULL` | Kategori açıklaması |
| `display_order` | `SMALLINT` | `NOT NULL, DEFAULT 0` | Menü sıralama önceliği |
| `is_active` | `BOOLEAN` | `NOT NULL, DEFAULT TRUE` | Aktiflik durumu |

### Tablo 8: `tags` (Etiketler)
| Sütun Adı | Veri Tipi | Kısıtlar | Açıklama |
|---|---|---|---|
| `tag_id` | `INTEGER` | `PK, IDENTITY` | Etiket kimliği |
| `tag_name` | `VARCHAR(50)` | `NOT NULL, UNIQUE` | Etiket görünen adı |
| `slug` | `VARCHAR(60)` | `NOT NULL, UNIQUE` | Küçük harfli URL kısa adı |
| `created_at` | `TIMESTAMPTZ` | `NOT NULL, DEFAULT NOW()` | Oluşturulma zamanı |

### Tablo 9: `questions` (Sorular)
| Sütun Adı | Veri Tipi | Kısıtlar | Açıklama |
|---|---|---|---|
| `question_id` | `BIGINT` | `PK, IDENTITY` | Soru benzersiz kimliği |
| `author_id` | `BIGINT` | `NOT NULL, FK -> users(user_id) ON DELETE RESTRICT` | Soruyu soran kullanıcı |
| `category_id` | `SMALLINT` | `NOT NULL, FK -> categories(category_id) ON DELETE RESTRICT` | Sorunun ait olduğu kategori |
| `scope_type` | `VARCHAR(15)` | `NOT NULL, CHECK ('GENERAL','CITY','UNIVERSITY','DEPARTMENT')` | Sorunun hedef kapsam türü |
| `target_city_id` | `SMALLINT` | `NULL, FK -> cities(city_id) ON DELETE RESTRICT` | Yalnızca `CITY` kapsamında dolu |
| `target_university_id` | `INTEGER` | `NULL, FK -> universities(university_id) ON DELETE RESTRICT` | Yalnızca `UNIVERSITY` kapsamında dolu |
| `target_department_id` | `INTEGER` | `NULL, FK -> departments(department_id) ON DELETE RESTRICT` | Yalnızca `DEPARTMENT` kapsamında dolu |
| `title` | `VARCHAR(200)` | `NOT NULL, CHECK (LENGTH >= 10)` | Soru başlığı |
| `body` | `TEXT` | `NOT NULL, CHECK (LENGTH >= 20)` | Soru detay metni |
| `view_count` | `INTEGER` | `NOT NULL, DEFAULT 0, CHECK (>= 0)` | Görüntülenme sayısı |
| `is_resolved` | `BOOLEAN` | `NOT NULL, DEFAULT FALSE` | Çözüldü / En iyi cevap seçildi durumu |
| `status` | `VARCHAR(15)` | `NOT NULL, DEFAULT 'PUBLISHED', CHECK ('PUBLISHED','HIDDEN','CLOSED')` | Yayın durumu |
| `created_at` | `TIMESTAMPTZ` | `NOT NULL, DEFAULT NOW()` | Sorulma zamanı |
| `updated_at` | `TIMESTAMPTZ` | `NOT NULL, DEFAULT NOW()` | Son düzenlenme zamanı |

### Tablo 10: `question_revisions` (Zayıf Varlık #1 — Soru Düzenleme Geçmişi)
| Sütun Adı | Veri Tipi | Kısıtlar | Açıklama |
|---|---|---|---|
| `question_id` | `BIGINT` | `PK (1/2), FK -> questions(question_id) ON DELETE CASCADE` | Ait olduğu soru |
| `revision_no` | `INTEGER` | `PK (2/2), CHECK (> 0)` | Kısmi anahtar: Soru içi revizyon sıra numarası |
| `editor_id` | `BIGINT` | `NOT NULL, FK -> users(user_id) ON DELETE RESTRICT` | Düzenlemeyi yapan kullanıcı |
| `old_title` | `VARCHAR(200)` | `NOT NULL` | Düzenleme öncesi eski başlık |
| `old_body` | `TEXT` | `NOT NULL` | Düzenleme öncesi eski soru metni |
| `edit_reason` | `VARCHAR(200)` | `NULL` | Düzenleme açıklaması |
| `edited_at` | `TIMESTAMPTZ` | `NOT NULL, DEFAULT NOW()` | Düzenlenme zamanı |

### Tablo 11: `question_tags` (`M:N` Soru – Etiket İlişkisi)
| Sütun Adı | Veri Tipi | Kısıtlar | Açıklama |
|---|---|---|---|
| `question_id` | `BIGINT` | `PK (1/2), FK -> questions(question_id) ON DELETE CASCADE` | Soru kimliği |
| `tag_id` | `INTEGER` | `PK (2/2), FK -> tags(tag_id) ON DELETE CASCADE` | Etiket kimliği |
| `created_at` | `TIMESTAMPTZ` | `NOT NULL, DEFAULT NOW()` | Eşleştirilme zamanı |

### Tablo 12: `question_bookmarks` (`M:N` Kullanıcı Favori Soruları)
| Sütun Adı | Veri Tipi | Kısıtlar | Açıklama |
|---|---|---|---|
| `user_id` | `BIGINT` | `PK (1/2), FK -> users(user_id) ON DELETE CASCADE` | Favoriye ekleyen kullanıcı |
| `question_id` | `BIGINT` | `PK (2/2), FK -> questions(question_id) ON DELETE CASCADE` | Favoriye eklenen soru |
| `created_at` | `TIMESTAMPTZ` | `NOT NULL, DEFAULT NOW()` | Favoriye alınma zamanı |

### Tablo 13: `answers` (Cevaplar ve Alt Yanıtlar)
| Sütun Adı | Veri Tipi | Kısıtlar | Açıklama |
|---|---|---|---|
| `answer_id` | `BIGINT` | `PK, IDENTITY` | Cevap benzersiz kimliği |
| `question_id` | `BIGINT` | `NOT NULL, FK -> questions(question_id) ON DELETE CASCADE` | Yanıtlanan soru |
| `author_id` | `BIGINT` | `NOT NULL, FK -> users(user_id) ON DELETE RESTRICT` | Cevabı yazan kullanıcı |
| `parent_answer_id` | `BIGINT` | `NULL, FK -> answers(answer_id) ON DELETE CASCADE` | Alt yanıtsa üst cevap kimliği |
| `body` | `TEXT` | `NOT NULL, CHECK (LENGTH >= 5)` | Cevap içeriği |
| `is_accepted` | `BOOLEAN` | `NOT NULL, DEFAULT FALSE` | En iyi cevap seçilme durumu (Soru başına tekil kısmi indeksli) |
| `status` | `VARCHAR(15)` | `NOT NULL, DEFAULT 'PUBLISHED', CHECK ('PUBLISHED','HIDDEN')` | Yayın durumu |
| `created_at` | `TIMESTAMPTZ` | `NOT NULL, DEFAULT NOW()` | Yazılma zamanı |
| `updated_at` | `TIMESTAMPTZ` | `NOT NULL, DEFAULT NOW()` | Güncellenme zamanı |

### Tablo 14: `votes` (Soru ve Cevap Oyları)
| Sütun Adı | Veri Tipi | Kısıtlar | Açıklama |
|---|---|---|---|
| `vote_id` | `BIGINT` | `PK, IDENTITY` | Oy benzersiz kimliği |
| `voter_id` | `BIGINT` | `NOT NULL, FK -> users(user_id) ON DELETE CASCADE` | Oyu kullanan kullanıcı |
| `question_id` | `BIGINT` | `NULL, FK -> questions(question_id) ON DELETE CASCADE` | Oylanan soru (Cevap oyuysa `NULL`) |
| `answer_id` | `BIGINT` | `NULL, FK -> answers(answer_id) ON DELETE CASCADE` | Oylanan cevap (Soru oyuysa `NULL`) |
| `vote_value` | `SMALLINT` | `NOT NULL, CHECK (vote_value IN (-1, 1))` | Oy yönü (`+1` Beğeni / `-1` Eksi oy) |
| `created_at` | `TIMESTAMPTZ` | `NOT NULL, DEFAULT NOW()` | Oy verilme zamanı |

### Tablo 15: `badges` (Rozet Tanımları)
| Sütun Adı | Veri Tipi | Kısıtlar | Açıklama |
|---|---|---|---|
| `badge_id` | `SMALLINT` | `PK, IDENTITY` | Rozet kimliği |
| `badge_code` | `VARCHAR(40)` | `NOT NULL, UNIQUE` | Sistem içi rozet kodu |
| `badge_name` | `VARCHAR(80)` | `NOT NULL, UNIQUE` | Rozet görünen adı |
| `badge_tier` | `VARCHAR(15)` | `NOT NULL, CHECK ('BRONZE','SILVER','GOLD')` | Rozet derecesi |
| `min_reputation` | `INTEGER` | `NOT NULL, CHECK (>= 0)` | Otomatik kazanım için gereken minimum itibar puanı |
| `description` | `VARCHAR(255)` | `NOT NULL` | Kazanım koşulu açıklaması |
| `icon_url` | `VARCHAR(255)` | `NULL` | Rozet görsel yolu |

### Tablo 16: `user_badges` (`M:N` Kazanılan Rozetler)
| Sütun Adı | Veri Tipi | Kısıtlar | Açıklama |
|---|---|---|---|
| `user_id` | `BIGINT` | `PK (1/2), FK -> users(user_id) ON DELETE CASCADE` | Rozeti kazanan kullanıcı |
| `badge_id` | `SMALLINT` | `PK (2/2), FK -> badges(badge_id) ON DELETE RESTRICT` | Kazanılan rozet |
| `awarded_at` | `TIMESTAMPTZ` | `NOT NULL, DEFAULT NOW()` | Rozetin kazanıldığı tarih |

### Tablo 17: `reputation_logs` (İtibar Puanı Hareket Günlüğü)
| Sütun Adı | Veri Tipi | Kısıtlar | Açıklama |
|---|---|---|---|
| `log_id` | `BIGINT` | `PK, IDENTITY` | Hareket kimliği |
| `user_id` | `BIGINT` | `NOT NULL, FK -> users(user_id) ON DELETE CASCADE` | Puanı değişen kullanıcı |
| `points_delta` | `INTEGER` | `NOT NULL, CHECK (points_delta <> 0)` | Puan değişim miktarı (`+15`, `+10`, `-2` vb.) |
| `reason_code` | `VARCHAR(40)` | `NOT NULL` | İşlem nedeni (`QUESTION_UPVOTE`, `BEST_ANSWER` vb.) |
| `source_question_id` | `BIGINT` | `NULL, FK -> questions(question_id) ON DELETE SET NULL` | İlgili soru referansı |
| `source_answer_id` | `BIGINT` | `NULL, FK -> answers(answer_id) ON DELETE SET NULL` | İlgili cevap referansı |
| `created_at` | `TIMESTAMPTZ` | `NOT NULL, DEFAULT NOW()` | İşlem zamanı |

### Tablo 18: `moderation_reports` (Şikayet ve Moderasyon Kuyruğu)
| Sütun Adı | Veri Tipi | Kısıtlar | Açıklama |
|---|---|---|---|
| `report_id` | `BIGINT` | `PK, IDENTITY` | Şikayet kimliği |
| `reporter_id` | `BIGINT` | `NOT NULL, FK -> users(user_id) ON DELETE RESTRICT` | Şikayeti oluşturan kullanıcı |
| `target_question_id` | `BIGINT` | `NULL, FK -> questions(question_id) ON DELETE CASCADE` | Şikayet edilen soru |
| `target_answer_id` | `BIGINT` | `NULL, FK -> answers(answer_id) ON DELETE CASCADE` | Şikayet edilen cevap |
| `reason_category` | `VARCHAR(25)` | `NOT NULL, CHECK ('SPAM','HAKARET','YANLIS_BILGI','KONU_DISI','DIGER')` | Şikayet nedeni kategorisi |
| `description` | `VARCHAR(500)` | `NOT NULL` | Şikayet detay açıklaması |
| `status` | `VARCHAR(15)` | `NOT NULL, DEFAULT 'PENDING', CHECK ('PENDING','APPROVED','REJECTED')` | İnceleme durumu |
| `reviewed_by` | `BIGINT` | `NULL, FK -> users(user_id) ON DELETE SET NULL` | Kararı veren moderatör/admin |
| `resolution_note` | `VARCHAR(500)` | `NULL` | Moderatör karar açıklaması |
| `created_at` | `TIMESTAMPTZ` | `NOT NULL, DEFAULT NOW()` | Şikayet zamanı |
| `resolved_at` | `TIMESTAMPTZ` | `NULL` | Karara bağlanma zamanı |

### Tablo 19: `user_warnings` (Zayıf Varlık #2 — Kullanıcı Uyarı Sicili)
| Sütun Adı | Veri Tipi | Kısıtlar | Açıklama |
|---|---|---|---|
| `user_id` | `BIGINT` | `PK (1/2), FK -> users(user_id) ON DELETE CASCADE` | Uyarı alan kullanıcı |
| `warning_seq_no` | `SMALLINT` | `PK (2/2), CHECK (> 0)` | Kısmi anahtar: Kullanıcı içi uyarı sıra numarası |
| `moderator_id` | `BIGINT` | `NOT NULL, FK -> users(user_id) ON DELETE RESTRICT` | Uyarıyı veren moderatör/admin |
| `report_id` | `BIGINT` | `NULL, FK -> moderation_reports(report_id) ON DELETE SET NULL` | Dayanak şikayet kaydı |
| `warning_reason` | `VARCHAR(300)` | `NOT NULL` | Uyarı gerekçesi |
| `penalty_points` | `INTEGER` | `NOT NULL, DEFAULT 0, CHECK (>= 0)` | Kesilen itibar ceza puanı |
| `expires_at` | `TIMESTAMPTZ` | `NULL` | Uyarının geçerlilik bitiş tarihi (`NULL` ise kalıcı/aktif) |
| `created_at` | `TIMESTAMPTZ` | `NOT NULL, DEFAULT NOW()` | Uyarı verilme zamanı |
