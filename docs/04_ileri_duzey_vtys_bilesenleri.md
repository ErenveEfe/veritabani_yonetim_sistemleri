# Aşama 3: UniVerse İleri Düzey VTYS Bileşenleri (PL/pgSQL)

Bu doküman, duyuru metninde zorunlu tutulan (**Stored Procedure, Trigger**) ve puanlama rubriğinde doğrudan değerlendirilen (**Trigger: 5p**, **Procedure: 5p**, **Arama: 5p**, **Sorunsuz Çalışma & Bütünlük: 15p**) tüm ileri düzey PostgreSQL 16 bileşenlerinin kullanım senaryolarını, teknik mimarisini ve **C# ASP.NET Core** arayüz entegrasyonlarını açıklar.

Çalıştırılabilir SQL kaynak dosyaları:
- [02_indexes_and_views.sql](../sql/02_indexes_and_views.sql)
- [03_functions_procedures_triggers.sql](../sql/03_functions_procedures_triggers.sql)

---

## 1. İndeksleme Stratejisi (Indexes)

| İndeks Adı | Türü | Hedef Tablo / Sütunlar | UniVerse Kullanım Senaryosu |
|---|---|---|---|
| `uq_answers_one_accepted_per_question` | **Partial Unique Index** | `answers (question_id) WHERE is_accepted = TRUE` | Döngüsel yabancı anahtar (circular FK) oluşturmadan bir soruda en fazla 1 "En İyi Cevap" seçilebilmesini veri tabanı motoru düzeyinde garanti eder. |
| `uq_votes_user_question` / `uq_votes_user_answer` | **Partial Unique Index** | `votes (voter_id, question_id)` / `(voter_id, answer_id)` | `NULL` sütunların tekillik ihlalini bozmasını önleyerek bir kullanıcının aynı soruya veya cevaba mükerrer oy vermesini engeller. |
| `idx_questions_fts_tr` | **GIN Index** | `to_tsvector('turkish', title \|\| ' ' \|\| body)` | Uygulama rubriğindeki **Arama (5p)** ekranında Türkçe kök/ek duyarlı tam metin aramasını milisaniyeler içinde çalıştırır. |
| `idx_questions_status_scope_created` | **Composite B-Tree** | `questions (status, scope_type, created_at DESC)` | Ana sayfadaki *Genel / Şehrim / Üniversitem / Bölümüm* sekmelerinde en yeni soruları sıralarken tam tablo taramasını (*Seq Scan*) önler. |
| `idx_moderation_reports_pending` | **Partial B-Tree** | `moderation_reports (created_at ASC) WHERE status = 'PENDING'` | Yalnızca incelenmemiş şikayetleri indeksleyerek moderatör paneli sorgusunu minimum disk alanında tutar. |

---

## 2. Görünümler (Views)

### 2.1. `vw_question_feed_detailed` (Ana Akış Görünümü)
- **Senaryo:** 3NF uyumlu `questions`, `users`, `departments`, `universities`, `cities`, `categories`, `votes`, `answers` ve `question_tags` tablolarını tek bir sanal tabloda birleştirir; net oy puanı (`vote_score`) ve yayındaki cevap sayısını (`answer_count`) türetilmiş olarak sunar.
- **Arayüz Bağlantısı:** ASP.NET Core `HomeController.Index()` ve `QuestionController.List()`.

### 2.2. `vw_university_help_leaderboard` (Üniversite Yardımlaşma Liderlik Tablosu)
- **Senaryo:** Üniversite ve şehirlere göre kayıtlı öğrenci sayısı, sorulan soru sayısı, çözülmüş soru oranı (`resolution_rate_pct`) ve toplam itibar puanını join çoğalması (*fan-out*) olmadan alt sorgularla hesaplar.
- **Arayüz Bağlantısı:** `AdminController.Dashboard()` ve herkese açık *"Kampüs İstatistikleri"* sayfası.

### 2.3. `vw_moderation_queue` (Moderatör Şikayet Kuyruğu)
- **Senaryo:** Yalnızca `PENDING` durumundaki şikayetleri, şikayet edilen soru/cevabın özetini ve ilgili kullanıcının `user_warnings` tablosundaki aktif uyarı sayısını tek ekranda sunar.
- **Arayüz Bağlantısı:** `ModerationController.Queue()` (Yalnızca `MODERATOR` ve `ADMIN` rollerine açık).

---

## 3. Fonksiyonlar (Functions)

### 3.1. `fn_search_questions(...)` — Çok Kriterli Türkçe Arama
- **Amaç:** Uygulama değerlendirmesindeki **Arama (5 Puan)** kriterini tek başına karşılar. Anahtar kelime (`websearch_to_tsquery('turkish', ...)`), kapsam (`scope_type`), şehir, üniversite, bölüm, kategori, etiket (`slug`) ve çözüldü durumuna göre alaka düzeyi (`ts_rank`) + oy skoru sıralı sonuç döndürür.
- **Örnek SQL Çağrısı:**
```sql
SELECT question_id, title, scope_label, vote_score, answer_count, relevance_rank
FROM fn_search_questions(
    p_query         => 'Esentepe ulaşım',
    p_scope_type    => 'UNIVERSITY',
    p_university_id => 1,
    p_only_resolved => TRUE
);
```

### 3.2. `fn_calculate_user_trust_level(p_user_id)` — Öğrenci Güven Seviyesi
- **Amaç:** Kullanıcının `.edu.tr` doğrulamasını, itibar puanını, kabul edilen cevap sayısını ve aktif uyarı sicilini birleştirerek dinamik güven etiketi (`KAMPUS_ELCISI`, `GUVENILIR_REHBER`, `DOGRULANMIS_OGRENCI`, `DIKKAT_GEREKTIREN`, `KISITLI_HESAP`) döndürür.
- **Örnek SQL Çağrısı:**
```sql
SELECT username, reputation_points, fn_calculate_user_trust_level(user_id) AS trust_level
FROM users
ORDER BY reputation_points DESC;
```

---

## 4. Tetikleyiciler (Triggers — Rubrik: 5 Puan)

| # | Trigger Adı | Tablo & Zamanlama | İş Kuralı & Jüri Sunumu Gösterimi |
|---|---|---|---|
| 1 | `trg_validate_vote_rules` | `BEFORE INSERT OR UPDATE ON votes` | Kendi sorusuna/cevabına oy vermeye veya askıdaki hesapla oy kullanmaya çalışıldığında işlemi `RAISE EXCEPTION` ile anında engeller. |
| 2 | `trg_vote_reputation_effect` | `AFTER INSERT OR UPDATE OR DELETE ON votes` | Bir oy eklendiğinde, `+1 ↔ -1` değiştirildiğinde veya geri çekildiğinde içerik sahibinin puan farkını (`+5`, `+10`, `-2`, telafi farkları) `reputation_logs` tablosuna işler. |
| 3 | `trg_sync_user_reputation_and_badges` | `AFTER INSERT ON reputation_logs` | Zincirleme tetiklenir: `users.reputation_points` değerini `>= 0` koruyarak günceller ve puan eşiği aşılan yeni rozetleri (`İlk Kıvılcım`, `Kampüs Rehberi`, `Üniversite Bilgesi`) `user_badges` tablosuna otomatik ekler. |
| 4 | `trg_log_question_revision` | `BEFORE UPDATE ON questions` | Kullanıcı sorusunun başlığını veya metnini güncellediğinde eski sürümü otomatik `revision_no + 1` ile `question_revisions` (**Zayıf Varlık**) tablosuna yedekler. |

---

## 5. Saklı Yordamlar (Stored Procedures — Rubrik: 5 Puan)

### 5.1. `sp_create_question_with_tags`
- **Senaryo:** "Yeni Soru Sor" formundan gelen soru metnini ve serbest etiket listesini (`TEXT[]`) tek işlemde kaydeder; sistemde olmayan etiketleri otomatik `tags` tablosuna açıp `question_tags` ile eşleştirir.
```sql
CALL sp_create_question_with_tags(
    p_author_id            => 4,
    p_category_id          => 2::SMALLINT,
    p_scope_type           => 'CITY',
    p_target_city_id       => 5::SMALLINT,
    p_target_university_id => NULL,
    p_target_department_id => NULL,
    p_title                => 'Serdivan civarında tek kişilik uygun özel yurt önerisi olan var mı?',
    p_body                 => 'Önümüzdeki güz dönemi için kampüse tek vasıtayla gidebileceğim, çalışma odası bulunan temiz özel yurt arıyorum.',
    p_tag_names            => ARRAY['serdivan', 'ozel-yurt', 'barinma'],
    p_new_question_id      => NULL
);
```

### 5.2. `sp_accept_best_answer`
- **Senaryo:** Soru sahibi (veya Moderatör/Admin) bir cevabın yanındaki *"En İyi Cevap Olarak İşaretle"* butonuna bastığında çalışır. `SELECT ... FOR UPDATE` ile soruyu kilitler, eski kabulü temizler, yeni cevabı işaretler, `questions.is_resolved = TRUE` yapar ve öz-kabul değilse cevap yazarına `+15`, soru sahibine `+2` puan yazar (bu da otomatik olarak rozet Trigger'ını tetikler).
```sql
CALL sp_accept_best_answer(
    p_question_id   => 3,
    p_answer_id     => 4,
    p_actor_user_id => 7
);
```

### 5.3. `sp_resolve_moderation_report`
- **Senaryo:** Moderatör panelinde bekleyen bir şikayet *"Onayla ve İçeriği Gizle"* butonuyla sonuçlandırıldığında çalışır. İçeriği `HIDDEN` yapar, içerik sahibine `user_warnings` (**Zayıf Varlık**) tablosunda ardışık `warning_seq_no` ile uyarı açar, ceza puanı düşer ve aktif uyarı sayısı **3'e** ulaşmışsa hesabı otomatik `SUSPENDED` durumuna geçirir.
```sql
CALL sp_resolve_moderation_report(
    p_report_id       => 2,
    p_moderator_id    => 2,
    p_decision        => 'REJECTED',
    p_resolution_note => 'Soru Barınma ve Yurt kategorisine tamamen uygundur, şikayet reddedildi.',
    p_penalty_points  => 0,
    p_warning_days    => 90
);
```

---

## 6. ACID Transaction Yönetimi (PostgreSQL & C# Npgsql)

### 6.1. SQL Düzeyinde `SAVEPOINT` ve `ROLLBACK` Senaryosu
Kullanıcı kaydı sırasında hem `users` hem `1:1` `user_profiles` kaydının atomik açılması ve herhangi bir kısıt hatasında tüm işlemin geri alınması (*Atomicity & Consistency*):

```sql
BEGIN TRANSACTION ISOLATION LEVEL READ COMMITTED;

INSERT INTO users (role_id, department_id, username, email, password_hash, is_edu_verified)
VALUES (3, 1, 'yeni_ogrenci', 'yeni@ogr.sakarya.edu.tr', '$2a$12$HashOrnegi...', TRUE);

SAVEPOINT sp_profile_step;

-- Profil eklenirken geçersiz grade_year (ör. 9) gelirse CHECK kısıtı tetiklenir:
-- Hata durumunda yalnızca profil adımına veya tüm transaction'a ROLLBACK yapılır.
INSERT INTO user_profiles (user_id, full_name, grade_year, accommodation_type)
VALUES (currval(pg_get_serial_sequence('users', 'user_id')), 'Yeni Öğrenci', 2, 'KYK');

COMMIT;
```

### 6.2. C# ASP.NET Core (`Npgsql`) Üzerinden Stored Procedure + Transaction Çağrısı
Arayüzdeki *"En İyi Cevap Seç"* aksiyonunun C# servis katmanında güvenli `NpgsqlTransaction` ile çağrılma örneği:

```csharp
await using var conn = new NpgsqlConnection(_connectionString);
await conn.OpenAsync();
await using var tx = await conn.BeginTransactionAsync();

try
{
    await using var cmd = new NpgsqlCommand(
        "CALL sp_accept_best_answer(@qId, @aId, @actorId);", conn, tx);
    cmd.Parameters.AddWithValue("qId", questionId);
    cmd.Parameters.AddWithValue("aId", answerId);
    cmd.Parameters.AddWithValue("actorId", currentUserId);

    await cmd.ExecuteNonQueryAsync();
    await tx.CommitAsync();
}
catch (PostgresException ex)
{
    await tx.RollbackAsync();
    // Veritabanı Trigger/Procedure iş kuralı mesajı kullanıcıya temiz bildirim olarak döner
    throw new InvalidOperationException(ex.MessageText, ex);
}
```
