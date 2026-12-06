# Aşama 1.2: UniVerse Sistem İş Kuralları (Business Rules)

Bu doküman, **UniVerse** veri tabanı şemasının temelini oluşturan tüm iş kurallarını; duyuru metnindeki teknik gereksinimleri ve puanlama rubriğindeki tüm ilişki türlerini (**`1:1`**, **`1:N`**, **Öz-İlişkili `1:N`**, **`M:N`**) ve varlık sınıflarını (**Güçlü Varlıklar** ve **Zayıf Varlıklar**) eksiksiz karşılayacak şekilde tanımlar.

---

## 1. Şehirler, Üniversiteler ve Bölümler (`1:N` Hiyerarşi Kuralları)

- **BR-01:** Sistemde Türkiye'deki her şehir benzersiz bir plaka kodu (`1`–`81` aralığında) ve benzersiz bir şehir adı ile tanımlanır.
- **BR-02:** Bir şehirde sıfır, bir veya birden fazla üniversite bulunabilir; ancak her üniversite yalnızca tek bir şehre aittir (**`cities` `1:N` `universities`**).
- **BR-03:** Her üniversite benzersiz bir ada, kurumsal türe (`DEVLET` veya `VAKIF`) ve öğrenci doğrulamasında kullanılan benzersiz bir kurumsal e-posta uzantısına (ör. `sakarya.edu.tr`, `itu.edu.tr`) sahiptir.
- **BR-04:** Bir üniversite bünyesinde birden fazla akademik bölüm yer alabilir; her bölüm yalnızca tek bir üniversiteye bağlıdır (**`universities` `1:N` `departments`**). Aynı üniversite altında aynı isim ve öğrenim düzeyinde (`ON_LISANS`, `LISANS`, `LISANSUSTU`) mükerrer bölüm açılamaz.
- **BR-05 (3NF Kuralı):** Bölüm zaten bir üniversiteye, üniversite de bir şehre bağlı olduğundan; bir öğrencinin bölümü bilindiğinde üniversitesi ve üniversitesinin bulunduğu şehir dolaylı olarak belirlenir. Veri tekrarını ve güncelleme anomalisini önlemek için kullanıcı tablosunda ayrıca şehir veya üniversite anahtarı tutulmaz.

---

## 2. Kullanıcılar, Kimlik Doğrulama ve Roller (`1:N` Yetki Kuralları)

- **BR-06:** Sistemde en az üç temel kullanıcı rolü tanımlıdır: **Öğrenci (`STUDENT`)**, **Kampüs Moderatörü (`MODERATOR`)** ve **Sistem Yöneticisi (`ADMIN`)**. Bir role birden fazla kullanıcı atanabilir; her kullanıcının tek bir ana rolü vardır (**`roles` `1:N` `users`**).
- **BR-07:** Her kullanıcı benzersiz bir kullanıcı adına (`username`) ve benzersiz bir e-posta adresine (`email`) sahip olmak zorundadır.
- **BR-08:** Kullanıcı parolaları veri tabanında hiçbir koşulda açık metin (*plain text*) olarak saklanamaz; uygulama katmanında en az 8 karakter, büyük harf, küçük harf ve rakam kontrolünden geçirilerek kriptografik özet (`password_hash`) biçiminde kaydedilir.
- **BR-09:** Her kullanıcı kayıt sırasında öğrenim gördüğü akademik bölümü seçer (**`departments` `1:N` `users`**). Kullanıcının e-posta uzantısı, bölümünün bağlı olduğu üniversitenin `email_domain` değeriyle eşleşiyorsa hesabı doğrulanmış öğrenci (`is_edu_verified = TRUE`) statüsü kazanır.
- **BR-10:** Kullanıcı hesaplarının yaşam döngüsü durumu `ACTIVE` (Aktif), `SUSPENDED` (Geçici Askıda) veya `BANNED` (Yasaklı) değerlerinden birini alır. `SUSPENDED` veya `BANNED` durumundaki kullanıcılar giriş panelinden oturum açamaz, soru veya cevap paylaşamaz.
- **BR-11:** Sistemde içerik üretmiş bir kullanıcının bağlı olduğu rol veya akademik bölüm, referans bütünlüğünü korumak amacıyla doğrudan silinemez (`ON DELETE RESTRICT`).

---

## 3. Kullanıcı Profilleri ve Kampüs Yaşam Bilgileri (`1:1` İlişki Kuralları)

- **BR-12:** Her kullanıcının kimlik/giriş hesabına karşılık gelen en fazla bir adet detaylı öğrenci profili vardır ve her profil yalnızca tek bir kullanıcıya aittir (**`users` `1:1` `user_profiles`**).
- **BR-13:** `user_profiles` tablosunun birincil anahtarı (`user_id`), aynı zamanda `users` tablosuna referans veren yabancı anahtardır; kullanıcı silindiğinde profili de otomatik silinir (`ON DELETE CASCADE`).
- **BR-14:** Öğrenci profilinde ad-soyad, sınıf düzeyi (`0`: Hazırlık, `1`–`6`: Sınıf/Lisansüstü), barınma türü (`KYK`, `OZEL_YURT`, `OGRENCI_EVI`, `AILE_YANI`, `DIGER`), kısa biyografi ve profil görseli adresi tutulur. Barınma ve sınıf bilgileri, özellikle yurt/ev ve ders sorularında cevaplayanın deneyimini göstermek için kullanılır.

---

## 4. Kategoriler ve Etiketler (Öz-İlişkili `1:N` ve `M:N` Kuralları)

- **BR-15:** Sorular; *Akademik & Dersler*, *Barınma & Yurt*, *Ulaşım*, *Burs & Staj*, *Sosyal Yaşam & Kulüpler*, *Yeme-İçme* gibi ana kategoriler altında sınıflandırılır.
- **BR-16:** Bir ana kategorinin altında birden fazla alt kategori bulunabilir; her alt kategori en fazla bir üst kategoriye bağlıdır (**Öz-İlişkili / Unary `1:N`: `categories.parent_category_id -> categories.category_id`**).
- **BR-17:** Her kategori benzersiz bir ada ve URL dostu benzersiz bir kısa ada (`slug`) sahiptir.
- **BR-18:** Etiketler (`tags`, ör. `kyk-nakil`, `vize-haftasi`, `kampus-ring`, `ev-arkadasi`) benzersiz ad ve `slug` ile tanımlanır.
- **BR-19:** Bir soruya konuyu detaylandırmak için birden fazla etiket eklenebilir; aynı etiket birden fazla soruda kullanılabilir (**`questions` `M:N` `tags`**, `question_tags` ara tablosu ile). Bir soruya aynı etiket birden fazla kez eklenemez.

---

## 5. Sorular, Kapsam Hedefleme ve Favoriler (`1:N` ve `M:N` Kuralları)

- **BR-20:** Aktif (`ACTIVE`) durumdaki her kayıtlı kullanıcı birden fazla soru sorabilir; her soru yalnızca tek bir yazar kullanıcıya ve tek bir kategoriye aittir (**`users` `1:N` `questions`**, **`categories` `1:N` `questions`**).
- **BR-21 (Kapsam Hedefleme ve 3NF Kısıtı):** Her soru sorulurken hedef kitle kapsamı (`scope_type`) belirlenir ve veri tekrarı olmaması için yalnızca ilgili kapsamın hedef anahtarı doldurulur:
  - `GENERAL`: Tüm Türkiye'deki üniversite öğrencilerine açıktır (`target_city_id`, `target_university_id`, `target_department_id` alanlarının tamamı `NULL` olmalıdır).
  - `CITY`: Belirli bir şehirdeki tüm üniversite öğrencilerine yöneliktir (yalnızca `target_city_id` dolu, diğer ikisi `NULL` olmalıdır).
  - `UNIVERSITY`: Belirli bir üniversitenin öğrencilerine yöneliktir (yalnızca `target_university_id` dolu, diğer ikisi `NULL` olmalıdır).
  - `DEPARTMENT`: Belirli bir üniversitenin belirli bir bölümündeki öğrencilere yöneliktir (yalnızca `target_department_id` dolu, diğer ikisi `NULL` olmalıdır).
- **BR-22:** Soru başlığı en az 10 karakter, soru açıklaması (`body`) en az 20 karakter olmalıdır.
- **BR-23:** Soruların yayın durumu `PUBLISHED` (Yayında), `HIDDEN` (Moderasyon tarafından gizlenmiş) veya `CLOSED` (Yeni cevaba kapatılmış) değerlerinden birini alır.
- **BR-24:** Bir kullanıcı daha sonra kolay erişmek istediği birden fazla soruyu favorilerine (yer imlerine) ekleyebilir ve bir soru birden fazla kullanıcı tarafından favoriye alınabilir (**`users` `M:N` `questions`**, `question_bookmarks` ara tablosu ile).

---

## 6. Soru Düzenleme Geçmişi (`Zayıf Varlık / Weak Entity #1`)

- **BR-25:** Bir sorunun başlığı veya metni güncellendiğinde, şeffaflık ve denetim amacıyla önceki başlık ve önceki metin `question_revisions` varlığında otomatik olarak arşivlenir.
- **BR-26 (Zayıf Varlık Kuralı):** Bir revizyon kaydı tek başına var olamaz; yalnızca bağlı olduğu soru (`question_id`) ile anlamlıdır ve soru içindeki ardışık revizyon numarası (`revision_no`: 1, 2, 3...) kısmi anahtar (*discriminator*) görevini görür. Birleşik birincil anahtar `(question_id, revision_no)` şeklindedir; soru silindiğinde tüm revizyon geçmişi de silinir (`ON DELETE CASCADE`).

---

## 7. Cevaplar ve Alt Yanıtlar (`1:N` ve Öz-İlişkili `1:N` Kuralları)

- **BR-27:** Yayındaki (`PUBLISHED`) bir soruya birden fazla cevap yazılabilir; her cevap yalnızca tek bir soruya ve tek bir yazara aittir (**`questions` `1:N` `answers`**, **`users` `1:N` `answers`**). `CLOSED` veya `HIDDEN` durumundaki sorulara yeni cevap eklenemez.
- **BR-28:** Bir cevaba açıklama veya ek bilgi amacıyla alt yanıtlar yazılabilir (**Öz-İlişkili `1:N`: `answers.parent_answer_id -> answers.answer_id`**).
- **BR-29:** Bir soru tamamen silindiğinde ona bağlı cevaplar da otomatik silinir (`ON DELETE CASCADE`).

---

## 8. Oylama / Beğeni Sistemi (`1:N` ve Ayrık Hedef Kuralları)

- **BR-30:** Kullanıcılar topluluğa faydalı buldukları sorulara veya cevaplara **Olumlu Oy (`+1`)** ya da **Olumsuz Oy (`-1`)** verebilir (`vote_value IN (-1, 1)`).
- **BR-31 (Exclusive Arc Kısıtı):** Her oy kaydı **ya** bir soruya **ya da** bir cevaba ait olmak zorundadır; aynı oy kaydında hem `question_id` hem `answer_id` aynı anda dolu veya aynı anda `NULL` olamaz.
- **BR-32 (Tekil Oy Kuralı):** Bir kullanıcı aynı soruya en fazla bir kez, aynı cevaba en fazla bir kez oy verebilir. Kullanıcı oyunu değiştirebilir (`+1` ↔ `-1`) veya geri çekebilir (silebilir).
- **BR-33 (Öz-Oylama Yasağı):** Hiçbir kullanıcı kendi sorduğu soruya veya kendi yazdığı cevaba oy veremez; bu kural veri tabanı katmanında **Trigger** ile zorunlu olarak engellenir.

---

## 9. Çözüldü İşaretleme ve En İyi Cevap Seçimi Kuralları

- **BR-34:** Bir soruyu soran kullanıcı (veya yetkili moderatör/admin), soruya gelen yayındaki cevaplardan sorunu çözen **en fazla bir tanesini** "En İyi Cevap" (`is_accepted = TRUE`) olarak seçebilir.
- **BR-35:** Bir cevap "En İyi Cevap" seçildiğinde ilgili sorunun `is_resolved` durumu otomatik olarak `TRUE` değerine güncellenir. Eğer daha önce seçilmiş başka bir en iyi cevap varsa, önceki cevabın kabul işareti kaldırılarak yeni cevaba aktarılır (atomik **Stored Procedure** işlemi).
- **BR-36:** Soru sahibi kendi sorusuna kendi yazdığı cevabı "En İyi Cevap" seçtiğinde kendisine ek itibar ödülü verilmez (suistimal önleme kuralı).

---

## 10. İtibar Puanı (Reputation) ve Rozet Sistemi (`1:N` ve `M:N` Kuralları)

- **BR-37:** Her kullanıcının başlangıç itibar puanı `0`'dır ve itibar puanı hiçbir zaman `0`'ın altına düşemez (`reputation_points >= 0`).
- **BR-38:** İtibar puanı değişimleri şu olaylarla gerçekleşir ve her değişim `reputation_logs` tablosuna gerekçesiyle kaydedilir (**`users` `1:N` `reputation_logs`**):
  - Sorusuna `+1` oy gelmesi: **`+5` puan** (Sorusuna `-1` oy gelmesi: **`-2` puan**)
  - Cevabına `+1` oy gelmesi: **`+10` puan** (Cevabına `-1` oy gelmesi: **`-2` puan**)
  - Cevabının "En İyi Cevap" seçilmesi: Cevap yazarına **`+15` puan**, en iyi cevabı seçen soru sahibine **`+2` puan**
  - Moderasyon uyarısı cezası: Ceza şiddetine göre negatif puan kesintisi.
- **BR-39:** Sistemde `BRONZE`, `SILVER` ve `GOLD` seviyelerinde rozetler (`badges`, ör. *İlk Yardım*, *Kampüs Rehberi*, *Bölüm Bilgesi*, *Çözüm Ortağı*) tanımlıdır ve her rozetin bir kazanım puan eşiği (`min_reputation`) vardır.
- **BR-40:** Bir kullanıcı birden fazla rozet kazanabilir ve aynı rozet birden fazla kullanıcıya verilebilir (**`users` `M:N` `badges`**, `user_badges` ara tablosu ile). Kullanıcının itibar puanı bir rozetin `min_reputation` eşiğini aştığında, henüz sahip olmadığı rozet **Trigger** aracılığıyla otomatik olarak hesabına tanımlanır.

---

## 11. Şikayet, Moderasyon ve Uyarı Sicili (`1:N` ve `Zayıf Varlık #2`)

- **BR-41:** Kullanıcılar topluluk kurallarına aykırı gördükleri bir soruyu veya cevabı; `SPAM`, `HAKARET`, `YANLIS_BILGI`, `KONU_DISI` veya `DIGER` gerekçelerinden biriyle şikayet edebilir (**`users` `1:N` `moderation_reports`**). Her şikayet kaydı yalnızca tek bir hedefi (soru veya cevap) işaret eder.
- **BR-42:** Şikayetler başlangıçta `PENDING` (Beklemede) durumundadır. Yalnızca `MODERATOR` veya `ADMIN` rolündeki kullanıcılar şikayetleri inceleyerek `APPROVED` (Haklı Şikayet / İçerik Gizlendi) veya `REJECTED` (Reddedildi) olarak sonuçlandırabilir.
- **BR-43:** Bir şikayet `APPROVED` olarak sonuçlandırıldığında (`sp_resolve_moderation_report`):
  1. Şikayet edilen soru veya cevabın durumu otomatik olarak `HIDDEN` yapılır.
  2. İçerik sahibine `user_warnings` tablosunda yeni bir uyarı kaydı açılır ve ceza puanı düşülür.
- **BR-44 (Zayıf Varlık Kuralı):** Kullanıcının aldığı uyarı kayıtları (`user_warnings`), kullanıcı varlığına bağımlı bir **Zayıf Varlık**tır. Birleşik birincil anahtarı `(user_id, warning_seq_no)` olup `warning_seq_no` o kullanıcıya ait 1'den başlayan ardışık uyarı sıra numarasıdır. Kullanıcı silindiğinde uyarı sicili de silinir (`ON DELETE CASCADE`).
- **BR-45 (Otomatik Askıya Alma Kuralı):** Süresi dolmamış aktif uyarı sayısı **3 veya üzerine** ulaşan bir kullanıcının `account_status` durumu otomatik olarak `SUSPENDED` (Askıya Alındı) statüsüne geçirilir.

---

## 12. İlişki Türleri ve Varlık Sınıfları Kontrol Özeti

Tasarlanan iş kurallarının veri tabanı modelleme gereksinimlerini karşılama tablosu:

| Modelleme Gereksinimi | UniVerse Şemasındaki Somut Karşılığı | İlgili İş Kuralları |
|---|---|---|
| **Bire-Bir (`1:1`) İlişki** | `users` ↔ `user_profiles` | BR-12, BR-13, BR-14 |
| **Bire-Çok (`1:N`) İlişki** | `cities` → `universities` → `departments` → `users`; `roles` → `users`; `users` → `questions` → `answers`; `users` → `votes`; `users` → `reputation_logs`; `users` → `moderation_reports` | BR-02, BR-04, BR-06, BR-09, BR-20, BR-27, BR-38, BR-41 |
| **Öz-İlişkili (`Unary 1:N`) İlişki** | `categories` → `categories` (üst-alt kategori); `answers` → `answers` (alt yanıt) | BR-16, BR-28 |
| **Çoka-Çok (`M:N`) İlişki** | `questions` ↔ `tags` (`question_tags`); `users` ↔ `badges` (`user_badges`); `users` ↔ `questions` (`question_bookmarks`) | BR-19, BR-24, BR-40 |
| **Zayıf Varlık (*Weak Entity*)** | `question_revisions (question_id, revision_no)`; `user_warnings (user_id, warning_seq_no)` | BR-25, BR-26, BR-44 |
| **Toplam Tablo Sayısı** | **17 Tablo** (10 Güçlü Varlık + 2 Zayıf Varlık + 1 adet `1:1` Profil + 3 adet `M:N` Ara Tablo + Hareket Tabloları) | Tüm Kurallar |
