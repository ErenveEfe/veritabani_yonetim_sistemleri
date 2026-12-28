# UniVerse - Üniversite Öğrencileri Soru-Cevap ve Yardımlaşma Platformu

**BMT-311 Veri Tabanı Yönetim Sistemleri (Şube 2)** dönem projesi kapsamında geliştirilen UniVerse, üniversite öğrencilerinin akademik dersler, barınma, ulaşım, burs/staj ve sosyal yaşam konularında soru sorup cevaplaşabildiği bir web uygulamasıdır. Sorular tüm üniversitelere açık (genel) ya da belirli bir üniversiteye yönelik olarak paylaşılabilir.

## Ekran Görüntüleri

### Soru Akışı
![Soru Akışı](docs/screenshots/soru-akisi.png)

### Soru Detayı ve Cevaplar
![Soru Detayı](docs/screenshots/soru-detay.png)

### Gelişmiş Arama
![Gelişmiş Arama](docs/screenshots/gelismis-arama.png)

### Üniversite Sıralaması
![Üniversite Sıralaması](docs/screenshots/universite-siralamasi.png)

### Sistem Yönetim Paneli
![Sistem Yönetim Paneli](docs/screenshots/yonetim-paneli.png)

## Özellikler

- **Üç Kullanıcı Rolü:** Öğrenci (`STUDENT`), Moderatör (`MODERATOR`) ve Yönetici (`ADMIN`) yetkilendirmesi.
- **Kapsam ve Kategori Filtreleme:** Genel veya üniversite bazlı soru paylaşımı ve kategoriye göre listeleme.
- **Oylama, İtibar ve Çözüm Seçimi:** Soru ve cevaplara oy verme, en iyi cevabı işaretleme, otomatik itibar puanı hesaplama ve soru düzenleme geçmişi.
- **Türkçe Tam Metin Arama:** PostgreSQL `GIN` indeksi ile başlık, içerik, kategori, üniversite ve çözüm durumuna göre arama.
- **Üniversite Sıralaması:** Üniversite bazlı aktif öğrenci sayısı, çözüm oranı ve toplam itibar tablosu.
- **Yönetim Paneli:** Üniversite, bölüm, kategori ve kullanıcı rol/hesap durumu yönetimi.

## Kullanılan Teknolojiler

- **Veri Tabanı:** PostgreSQL 16+ (`PL/pgSQL`)
- **Backend ve Arayüz:** C#, ASP.NET Core MVC (`.NET 8`), `Npgsql`, Bootstrap 5
- **Veri Tabanı Yapısı:** 10 tablo (3NF, 1 zayıf varlık: `question_revisions`), 7 indeks (`GIN` Türkçe tam metin arama, kısmi tekil ve B-Tree indeksler), 2 görünüm (`VIEW`), 2 fonksiyon (`FUNCTION`), 2 saklı yordam (`PROCEDURE`) ve 3 tetikleyici (`TRIGGER`).

## Proje Yapısı

```text
├── UniVerse.sln
├── docs/
│   ├── PROJE_RAPORU.md                        # Dönem projesi raporu, ER ve UML diyagramları
│   └── screenshots/                           # Uygulama ekran görüntüleri
├── sql/
│   ├── 01_schema_ddl.sql                      # 10 tablo ve bütünlük kısıtları
│   ├── 02_indexes_and_views.sql               # İndeksler ve görünümler
│   ├── 03_functions_procedures_triggers.sql   # Fonksiyonlar, saklı yordamlar ve tetikleyiciler
│   └── 04_seed_data.sql                       # Başlangıç verileri ve sekans senkronizasyonu
└── src/
    └── UniVerse.Web/
        ├── Controllers/                       # Account, Admin, Home, Profile, Questions
        ├── Data/                              # Npgsql veri erişim katmanı
        ├── Models/                            # Domain ve görünüm modelleri
        ├── Services/                          # BCrypt şifre politikası ve rol yardımcıları
        └── Views/                             # Razor arayüz ekranları
```

## Kurulum ve Çalıştırma

### 1. Uygulama Üzerinden Kurulum

1. `src/UniVerse.Web/appsettings.json` dosyasındaki `UniVerseDb` bağlantı cümlesinde PostgreSQL kullanıcı adı ve şifrenizi kendi ortamınıza göre düzenleyin.
2. Projeyi çalıştırın:

```bash
dotnet run --project src/UniVerse.Web
```

3. Tarayıcıda `http://localhost:5180` adresini açın. Veritabanı henüz oluşturulmadıysa açılan kurulum ekranından tek tıkla şemayı ve örnek verileri yükleyebilirsiniz.

### 2. Manuel Veritabanı Kurulumu (PostgreSQL 16+)

Boş bir `universe_db` veritabanı oluşturduktan sonra SQL dosyalarını sırayla çalıştırabilirsiniz:

```bash
psql -U postgres -d universe_db -f sql/01_schema_ddl.sql
psql -U postgres -d universe_db -f sql/02_indexes_and_views.sql
psql -U postgres -d universe_db -f sql/03_functions_procedures_triggers.sql
psql -U postgres -d universe_db -f sql/04_seed_data.sql
```

### Örnek Giriş Hesapları

Tüm örnek hesapların varsayılan şifresi `UniVerse2026!` şeklindedir:

| Kullanıcı Adı | Rol |
| :--- | :--- |
| `universe_admin` | Sistem Yöneticisi (`ADMIN`) |
| `mehmet_mod` | Kampüs Moderatörü (`MODERATOR`) |
| `ali_yazilim` | Öğrenci (`STUDENT`) |
| `elif_odtu` | Öğrenci (`STUDENT`) |
