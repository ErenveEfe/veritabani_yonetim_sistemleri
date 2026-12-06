# UniVerse — Üniversite Öğrencileri Soru-Cevap ve Yardımlaşma Platformu

**BMT-311 Veri Tabanı Yönetim Sistemleri (Şube 2)** dönem projesi kapsamında geliştirilen **UniVerse**; üniversite öğrencilerinin **Genel**, **Şehir**, **Üniversite** veya **Bölüm** kapsamında akademik, barınma, ulaşım, burs/staj ve sosyal yaşam konularında soru sorup topluluk desteğiyle çözüm üretebildiği web tabanlı bir platformdur.

---

## Teknoloji Yığını

- **Veri Tabanı Yönetim Sistemi:** PostgreSQL 16+ (`PL/pgSQL`)
- **Uygulama Dili ve Çatısı:** C# — ASP.NET Core MVC (`.NET 8`) & `Npgsql`
- **Veri Tabanı Mimarisi:** 19 Tablo (3NF), `1:1` / `1:N` / Öz-İlişkili `1:N` / `M:N` ilişkiler, 2 Zayıf Varlık, 11 İndeks (`GIN` Türkçe Tam Metin Arama + Kısmi Tekil İndeksler), 3 Görünüm (`VIEW`), 2 Fonksiyon (`FUNCTION`), 3 Saklı Yordam (`PROCEDURE`), 4 Tetikleyici (`TRIGGER`).

---

## Klasör Yapısı

```text
├── UniVerse.sln                                  # .NET Çözüm Dosyası
├── src/
│   └── UniVerse.Web/                             # C# ASP.NET Core MVC + Npgsql Web Uygulaması
│       ├── Controllers/                          # 6 MVC Controller (Account, Questions, Profile, Moderation, Admin, Home)
│       ├── Data/                                 # Npgsql Veri Erişim Katmanı (View, Function, Procedure, ACID Tx)
│       ├── Models/                               # Domain DTO ve Form Doğrulama ViewModelleri
│       ├── Services/                             # BCrypt Şifre Politikası ve Rol/Claim Yardımcıları
│       └── Views/                                # Bootstrap 5 + Razor Arayüz Ekranları
├── docs/
│   ├── 01_kural_ve_kapsam_analizi.md             # Duyuru kısıtları ve rubrik tam puan analizi
│   ├── 02_is_kurallari.md                        # 45 maddelik resmi iş kuralları (BR-01 .. BR-45)
│   ├── 03_veritabani_tasarimi_ve_normalizasyon.md # Kavramsal ER, Veri Sözlüğü, Zayıf Varlıklar ve UNF->3NF
│   ├── 04_ileri_duzey_vtys_bilesenleri.md        # Procedure, Trigger, Function, View, Index ve ACID senaryoları
│   └── 05_proje_rapor_taslagi.md                 # Puanlama rubriğine birebir uyumlu dönem raporu şablonu
└── sql/
    ├── 01_schema_ddl.sql                         # 19 tablo ve bütünlük kısıtları (PK, FK, UNIQUE, CHECK)
    ├── 02_indexes_and_views.sql                  # GIN/Partial/B-Tree indeksler ve 3 arayüz/rapor görünümü
    ├── 03_functions_procedures_triggers.sql      # PL/pgSQL fonksiyonlar, saklı yordamlar ve tetikleyiciler
    └── 04_seed_data.sql                          # Zengin başlangıç verileri ve IDENTITY sekans senkronizasyonu
```

---

## Web Uygulamasını Çalıştırma (C# ASP.NET Core MVC)

1. `src/UniVerse.Web/appsettings.json` dosyasındaki `UniVerseDb` bağlantı cümlesinde PostgreSQL kullanıcı adı ve parolanızı kontrol edin.
2. Uygulamayı başlatın:

```powershell
dotnet run --project src/UniVerse.Web
```

3. Tarayıcıda `http://localhost:5180` adresini açın. Veritabanı henüz kurulmamışsa otomatik açılan **Kurulum Panelinden** tek tıkla tüm `01`–`04` SQL betiklerini ve demo hesaplarını yükleyebilirsiniz (Demo Şifresi: `UniVerse2026!`).

---

## Veri Tabanı Manuel Kurulum Sırası (PostgreSQL 16+)

Boş bir PostgreSQL veri tabanı (ör. `universe_db`) oluşturduktan sonra betikleri aşağıdaki sırayla çalıştırın:

```powershell
psql -U postgres -d universe_db -f sql/01_schema_ddl.sql
psql -U postgres -d universe_db -f sql/02_indexes_and_views.sql
psql -U postgres -d universe_db -f sql/03_functions_procedures_triggers.sql
psql -U postgres -d universe_db -f sql/04_seed_data.sql
```
