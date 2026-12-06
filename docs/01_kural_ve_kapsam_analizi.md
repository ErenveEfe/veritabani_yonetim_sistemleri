# Aşama 1.1: UniVerse Kural ve Kapsam Uygunluğu Analizi

Bu doküman, **BMT-311 Veri Tabanı Yönetim Sistemleri (Şube 2)** dersi kapsamında geliştirilecek olan **UniVerse** (*Üniversite Öğrencileri Soru-Cevap, Yardımlaşma ve Forum Platformu*) projesinin [2026 Proje duyuru metni Şube2.pdf](../2026%20Proje%20duyuru%20metni%20%C5%9Eube2.pdf) ve [Proje-RAPOR PUANLANDIRMA.pdf](../Proje-RAPOR%20PUANLANDIRMA.pdf) dokümanlarındaki kurallara, kısıtlara ve puanlama rubriğine uygunluğunu analiz eder.

---

## 1. Genel Kapsam Uygunluğu Değerlendirmesi

**Sonuç: TAM UYGUN.**

Duyuru metninin *"Proje Örnekleri"* listesinde yer alan **Forum Sitesi** ve **Son Kullanıcı Destek Sistemi** başlıkları, UniVerse projesinin doğrudan temelini oluşturmaktadır. Ayrıca duyuru metninde vurgulanan *"Projelerde teknik altyapının kalitesi ön plana çıkması gereken en önemli noktadır"* ilkesi açısından UniVerse şu avantajları sağlar:

1. **Doğal İlişkisel Zenginlik:** Şehir → Üniversite → Bölüm hiyerarşisi (`1:N`), Kullanıcı ↔ Kullanıcı Profili (`1:1`), Soru ↔ Etiket, Kullanıcı ↔ Rozet ve Kullanıcı ↔ Favori Soru (`M:N`) ilişkilerini zorlama senaryolara gerek kalmadan doğal biçimde barındırır.
2. **Normalizasyon Kanıtına Elverişlilik:** Öğrencinin bölümü üzerinden üniversite ve şehrinin belirlenmesi (`department_id -> university_id -> city_id`), raporda **3NF (Geçişli Bağımlılığın Giderilmesi)** adımını ders kitabı netliğinde göstermeyi sağlar.
3. **Otomasyon ve İleri VTYS Uyumu:** Oylama sonrası itibar puanı hesaplama, eşik aşılınca otomatik rozet verme, soru düzenlendiğinde eski sürümü yedekleme ve 3 uyarı alan hesabı askıya alma gibi süreçler **Trigger** ve **Stored Procedure** gereksinimleriyle birebir örtüşür.

---

## 2. Duyuru Metni Zorunlu İsterler ve Kısıtlar Matrisi

Aşağıdaki tablo, duyuru metnindeki 9 zorunlu kuralın UniVerse projesinde nasıl karşılandığını göstermektedir:

| # | Duyuru Metnindeki Zorunlu İster / Kısıt | Durum | UniVerse Mimari Karşılığı |
|---|---|---|---|
| 1 | Veri tabanı olarak **Oracle DB** veya **PostgreSQL** kullanılması zorunludur. | Karşılanıyor | **PostgreSQL 16+ (`PL/pgSQL`)** kullanılacaktır. |
| 2 | Proje yalnızca **Java** veya **C#** dilleri ile gerçekleştirilebilir; dışındaki diller kabul edilmez. | Karşılanıyor | Arka uç ve web katmanı **C# (ASP.NET Core MVC / .NET 8 + Npgsql)** ile geliştirilecektir. Python, PHP veya Node.js kesinlikle kullanılmayacaktır. |
| 3 | En az **3 nesne** için **CRUD** (Ekleme, Listeleme, Güncelleme, Silme) işlemleri yapılmalıdır. | Fazlasıyla Karşılanıyor | **6 ana nesne grubunda tam CRUD** sunulacaktır: (1) Sorular, (2) Cevaplar, (3) Kullanıcılar & Profiller, (4) Üniversiteler & Bölümler, (5) Kategoriler & Etiketler, (6) Şikayet/Moderasyon Kayıtları. |
| 4 | Proje **web tabanlı** veya masaüstü uygulaması olabilir. | Karşılanıyor | **Web Tabanlı Uygulama** (ASP.NET Core MVC, Razor Views + Bootstrap 5) olarak tasarlanmıştır. |
| 5 | Veri tabanı kısmında **Stored Procedure, Trigger ve Normalizasyon** zorunludur. | Karşılanıyor | Şema **3NF** kurallarına göre normalize edilecek; **3 Stored Procedure**, **4 Trigger**, **2 Function** ve **3 View** fiziksel veri tabanında yer alacaktır. |
| 6 | Bir **kullanıcı giriş paneli** olmalıdır. | Karşılanıyor | E-posta/kullanıcı adı ve parola doğrulamalı, şifre karmaşıklık kontrolü ve güvenli parola özeti (`BCrypt` / `PBKDF2`) içeren Giriş & Kayıt paneli bulunacaktır. |
| 7 | En az **2 adet kullanıcı tipi** bulunmalıdır. | Fazlasıyla Karşılanıyor | **3 farklı kullanıcı rolü** tanımlanmıştır: `STUDENT` (Öğrenci), `MODERATOR` (Kampüs Moderatörü) ve `ADMIN` (Sistem Yöneticisi). |
| 8 | **Sorgulara yazılım arayüzü** (sayfalar/ekranlar) aracılığı ile geçiş mümkün olmalıdır. | Karşılanıyor | Tüm Stored Procedure, Function ve View nesneleri doğrudan web arayüzündeki buton, form, arama çubuğu ve yönetim panellerine bağlanacaktır. |
| 9 | Bir grupta **en fazla 2 kişi** bulunabilir (tek kişi de yapabilir). | Karşılanıyor | Modüler yapı hem bireysel hem de 2 kişilik ekip çalışmasına (ör. 1 kişi Soru-Cevap/Arama/Oylama, 1 kişi Kullanıcı/Moderasyon/Yönetim) uygundur. |

---

## 3. Puanlama Rubriği Analizi (%30 Rapor + %70 Uygulama)

`Proje-RAPOR PUANLANDIRMA.pdf` incelendiğinde değerlendirmenin iki ana bölümden oluştuğu görülmektedir:
- **Bölüm A — Proje Raporu:** Kendi içinde 100 puan üzerinden değerlendirilip genel proje notuna **%30 (30 puan)** etki etmektedir.
- **Bölüm B — Uygulama ve Sunum:** Doğrudan **70 puan** üzerinden değerlendirilmekte olup genel proje notunun kalan %70'ini oluşturmaktadır (`30 + 70 = 100 Tam Puan`).

### 3.1. Rapor Kriterleri Eşleştirmesi (100 Puan → %30 Etki)

| Rapor Bölümü | Puan | Tam Puan İçin Tasarımda Alınan Önlem |
|---|---:|---|
| **İçindekiler** | 3 | Otomatik numaralandırılmış alt başlıklar, tablo ve şekil dizini şablona eklenecektir. |
| **Giriş:** Konu, Amaç, GitHub Adresi | 6 | Problem tanımı, UniVerse'ün kapsam bazlı yardımlaşma amacı ve kaynak kod/SQL betiklerini barındıran düzenli GitHub depo bağlantısı yer alacaktır. |
| **Proje İçeriği:** Tanıtım, Tasarım, Teknolojiler | 6 | Katmanlı mimari şeması, ekran akışları, PostgreSQL 16 + C# ASP.NET Core + Npgsql seçiminin teknik gerekçeleri yazılacaktır. |
| **Kavramsal Tasarım:** Varlıklar, Öznitelikler, ER Diyagramı, Veri Sözlüğü | 20 | Tüm varlıkların açıklamaları, Chen/Crow's Foot uyumlu ER diyagramı ve her sütunun tip/kısıt/açıklama bilgisini içeren **Veri Sözlüğü** hazırlanacaktır. |
| **Mantıksal Tasarım:** Güçlü Varlıklar, Zayıf Varlıklar, İlişkiler, Normalleştirmeler (`UNF, 1NF, 2NF, 3NF`) | 20 | **Güçlü varlıklar**, **2 adet Zayıf Varlık**, `1:1`, `1:N`, `M:N` ilişkiler ve örnek verilerle adım adım `UNF → 1NF → 2NF → 3NF` dönüşüm tabloları sunulacaktır. |
| **Fiziksel Tasarım:** Tablolar, Kısıtlar, İlk Verilerin Yüklenmesi | 15 | Tam PostgreSQL `CREATE TABLE` DDL kodları, `PK/FK/UNIQUE/CHECK/DEFAULT` kısıtları ve çalıştırılabilir başlangıç `INSERT` (`seed`) betikleri eklenecektir. |
| **Güncel Veritabanı ve UML Diyagramı** | 10 | Fiziksel ilişkisel şema diyagramı ile C# uygulamasının **UML Sınıf (Class)** ve **Use Case** diyagramları birlikte verilecektir. |
| **Sonuç** | 10 | Kazanımlar, performans/güvenlik değerlendirmesi ve gelecek geliştirmeler tartışılacaktır. |
| **Kaynakça** | 10 | Akademik VTYS ders kitapları (Elmasri & Navathe, Silberschatz) ve resmi PostgreSQL / Microsoft .NET dokümantasyonları IEEE formatında listelenecektir. |

### 3.2. Uygulama Kriterleri Eşleştirmesi (70 Puan)

| Uygulama Kriteri | Puan | UniVerse Web Arayüzündeki Karşılığı |
|---|---:|---|
| **Ekleme (Create)** | 5 | Yeni soru sorma (etiketleriyle), cevap yazma, şikayet oluşturma, admin panelinden üniversite/bölüm/kategori ekleme. |
| **Silme (Delete)** | 5 | Kullanıcının kendi sorusunu/cevabını veya favorisini silmesi, admin/moderatör kayıt silme işlemleri (`ON DELETE CASCADE` / `RESTRICT` davranışlarıyla). |
| **Listeleme (Read)** | 5 | Kampüs/şehir/genel soru akışı (`vw_question_feed_detailed`), üniversite yardımlaşma istatistikleri, moderasyon kuyruğu, kullanıcı profil geçmişi. |
| **Güncelleme (Update)** | 5 | Soru başlık/içerik düzenleme (otomatik revizyon kaydı üretir), kullanıcı profil/barınma güncelleme, en iyi cevap seçimi. |
| **Arama (Search)** | 5 | Anahtar kelime (Türkçe Tam Metin Arama) + Şehir + Üniversite + Bölüm + Kategori + Etiket + Çözüldü durumu filtreli gelişmiş arama sayfası (`fn_search_questions`). |
| **Uygulamanın Sorunsuz Çalışması** | 15 | İstisna yönetimi (`try-catch`), DB kısıt ihlallerinin kullanıcı dostu mesajlara çevrilmesi ve `Transaction` bütünlüğü. |
| **Uygulama Tasarım Puanı** | 10 | Duyarlı (responsive), temiz tipografili, rozet/kapsam etiketleri ve net navigasyon içeren modern öğrenci forum arayüzü. |
| **Kullanıcı Paneli ve Şifre Kontrolü** | 5 | Kayıt/Giriş/Şifre Değiştirme ekranları, şifre politikası kontrolü (en az 8 karakter, büyük/küçük harf, rakam), `BCrypt` hash kontrolü ve hesap durumu (`ACTIVE/SUSPENDED`) denetimi. |
| **Kullanıcı Yetkileri Sayısı** | 5 | `STUDENT`, `MODERATOR` ve `ADMIN` olmak üzere 3 ayrık rol ve rol bazlı menü/aksiyon yetkilendirmesi. |
| **Trigger** | 5 | Oylama doğrulama, itibar puanı güncelleme + otomatik rozet atama ve soru düzenleme geçmişi (revizyon) yedekleme tetikleyicilerinin arayüzden canlı gösterimi. |
| **Procedure** | 5 | Etiketli soru oluşturma (`sp_create_question_with_tags`), En İyi Cevap kabulü (`sp_accept_best_answer`) ve Moderasyon Kararı (`sp_resolve_moderation_report`) prosedürlerinin arayüz butonlarıyla çalıştırılması. |

---

## 4. Tam Puan İçin Projeye EKLENMESİ Gereken Özellikler

İlk proje fikrine ek olarak rubrikten sıfır puan kaybıyla çıkmak için tasarıma dahil edilen **8 kritik özellik**:

1. **Zayıf Varlıklar (Weak Entities):**
   Rubrikte *Mantıksal Tasarım (20 Puan)* altında açıkça **"Zayıf Varlıklar"** puanlanmaktadır. Bu doğrultuda kendi başına birincil anahtarı olmayan, üst varlığın anahtarı + kısmi anahtar (*partial key*) ile tanımlanan iki zayıf varlık eklenmiştir:
   - `question_revisions (question_id, revision_no)`: Soru düzenlendiğinde eski başlık ve gövdeyi tutar; soru silindiğinde varlığı sona erer.
   - `user_warnings (user_id, warning_seq_no)`: Kullanıcının aldığı moderasyon uyarılarını sıra numarasıyla tutar; kullanıcı silindiğinde varlığı sona erer.
2. **Bire-Bir (`1:1`) Kullanıcı Profil Ayrımı (`user_profiles`):**
   Kimlik doğrulama verileri (`users`) ile öğrencinin sosyal/kampüs yaşam bilgileri (`user_profiles`: sınıf düzeyi, barınma tipi [KYK, Özel Yurt, Öğrenci Evi, Aile Yanı], biyografi) `1:1` ilişkiyle ayrılarak tüm ilişki tipleri (`1:1`, `1:N`, `M:N`) eksiksiz tamamlanmıştır.
3. **Kapsam Hedefleme (Scope) Mekanizması:**
   UniVerse'ün temel amacı olan *"kendi şehrindeki, kendi üniversitesindeki, kendi bölümündeki veya tüm üniversitelerdeki öğrencilere soru sorma"* özelliği `questions.scope_type` (`GENERAL`, `CITY`, `UNIVERSITY`, `DEPARTMENT`) ve `CHECK` kısıtlarıyla doğrudan şema düzeyinde modellenmiştir.
4. **Gelişmiş Arama ve Filtreleme Sayfası:**
   Uygulama rubriğindeki **5 puanlık Arama** kriterini tam karşılamak için PostgreSQL `GIN` indeksli Türkçe tam metin araması ve çoklu filtre fonksiyonu (`fn_search_questions`) eklenmiştir.
5. **Üç Kademeli Rol Mimarisi (`STUDENT`, `MODERATOR`, `ADMIN`):**
   Duyurudaki *"en az 2 kullanıcı tipi"* alt sınırının üzerine çıkılarak rubrikteki *"Kullanıcı Yetkileri Sayısı (5p)"* kaleminden tam puan alınması güvenceye alınmıştır.
6. **`.edu.tr` Üniversite E-Posta Doğrulama Bayrağı:**
   Kayıt olan öğrencinin e-posta uzantısının bağlı olduğu üniversitenin `email_domain` bilgisiyle eşleşip eşleşmediğini denetleyen doğrulama alanı (`is_edu_verified`) eklenmiştir.
7. **İtibar Günlüğü (`reputation_logs`) ve Otomatik Rozet Kazanımı:**
   Oylama ve en iyi cevap seçimi sonucunda puan değişimlerinin izlenebilir olması ve eşik puanlara ulaşıldığında Trigger ile otomatik rozet verilmesi kurgulanmıştır.
8. **ASP.NET Core UML Diyagramları ve Hazır Tohum Verisi (`Seed Data`):**
   Rapordaki *Fiziksel Tasarım (15p)* ve *Güncel Veritabanı ve UML Diyagramı (10p)* başlıkları için zengin başlangıç verileri ve katmanlı mimari UML diyagramları kapsama alınmıştır.

---

## 5. Kapsamdan ÇIKARILMASI / EKLENMEMESİ Gereken Özellikler

Projenin süresini, kararlılığını ve *"Uygulamanın Sorunsuz Çalışması (15 Puan)"* kriterini korumak için aşağıdaki özellikler bilinçli olarak kapsam dışı bırakılmıştır:

1. **Anlık Birebir Mesajlaşma / Canlı Sohbet (WebSocket / SignalR):** İlişkisel VTYS değerlendirmesine ek puan sağlamaz; arayüz ve eşzamanlı bağlantı karmaşıklığını gereksiz büyütür.
2. **Video / Büyük Dosya Yükleme Sunucusu (Blob Storage):** Soru ve cevaplar zengin metin (Markdown) formatında tutulacak; görsel/ikon alanları hafif URL referansı olarak saklanacaktır.
3. **Dış Kaynaklı OAuth Girişi (Google / GitHub ile Giriş):** Rubrikte *"Kullanıcı Paneli ve Şifre Kontrolü (5p)"* açıkça yer aldığı için harici sağlayıcı yerine kendi veritabanı tabanlı parola doğrulama ve şifre politikası modülümüz kullanılacaktır.
4. **İkinci El Eşya Satışı / Ödeme / Sepet Modülü:** Projenin soru-cevap ve yardımlaşma forumu kimliğini dağıtır; barınma veya eşya yardımlaşması zaten ilgili kategoriler altında soru-cevap olarak yürütülebilir.
5. **NoSQL / Önbellek Sunucuları (MongoDB, Redis, Elasticsearch):** Duyuru metni yalnızca PostgreSQL veya Oracle DB kullanımını şart koşmaktadır; arama ve performans ihtiyaçları doğrudan PostgreSQL'in yerleşik `GIN Index`, `View` ve `Function` yetenekleriyle çözülecektir.
6. **Harici Yapay Zeka / LLM API Çağrıları:** Dış ağ bağımlılığı ve API anahtarı/kota sorunları jüri sunumu sırasında çalışma hatası riski doğurur.

---

## 6. Yazılım Mimarisi ve Ekran – VTYS Eşleştirme Özeti

Uygulama **C# (.NET 8) ASP.NET Core MVC** üzerinde 3 katmanlı mimariyle kurgulanacaktır:
- **Presentation Layer (Sunum Katmanı):** MVC Controllers + Razor Views (`.cshtml`), Rol Bazlı Yetkilendirme (`[Authorize(Roles = "...")]`).
- **Business Logic Layer (İş Katmanı):** Şifre karmaşıklık kontrolü, `BCrypt` doğrulama, giriş doğrulama (validation) ve iş akışı servisleri.
- **Data Access Layer (Veri Erişim Katmanı):** `Npgsql` üzerinden parametreli SQL sorguları, `VIEW` okumaları, `FUNCTION` çağrıları ve `CALL sp_...` Stored Procedure / Transaction yönetimi.

| Web Ekranı / Modül | Erişebilen Roller | Bağlı Olduğu Temel VTYS Nesneleri |
|---|---|---|
| **Giriş, Kayıt ve Şifre Değiştirme Paneli** | Misafir / Tüm Roller | `users`, `user_profiles`, `universities`, `departments` |
| **Ana Akış ve Kampüs Sekmeleri** | Tüm Roller | `vw_question_feed_detailed` (`VIEW`) |
| **Gelişmiş Soru Arama ve Filtreleme** | Tüm Roller | `fn_search_questions` (`FUNCTION` + `GIN Index`) |
| **Soru Sorma / Düzenleme / Detay Ekranı** | `STUDENT`, `MODERATOR`, `ADMIN` | `sp_create_question_with_tags` (`PROCEDURE`), `trg_log_question_revision` (`TRIGGER`), `question_revisions` |
| **Oylama ve En İyi Cevap Seçimi** | `STUDENT`, `MODERATOR`, `ADMIN` | `sp_accept_best_answer` (`PROCEDURE`), `trg_validate_vote_rules`, `trg_sync_user_reputation_and_badges` (`TRIGGER`) |
| **Öğrenci Profil, Rozet ve Favoriler Ekranı** | `STUDENT`, `MODERATOR`, `ADMIN` | `user_profiles`, `user_badges`, `reputation_logs`, `question_bookmarks`, `fn_calculate_user_trust_level` |
| **Moderasyon ve Şikayet Kuyruğu Paneli** | `MODERATOR`, `ADMIN` | `vw_moderation_queue` (`VIEW`), `sp_resolve_moderation_report` (`PROCEDURE`), `user_warnings` |
| **Sistem Yönetim ve İstatistik Paneli** | `ADMIN` | `cities`, `universities`, `departments`, `categories`, `badges` CRUD + `vw_university_help_leaderboard` (`VIEW`) |
