# Web Uygulama Güvenliği ve Zafiyet Analizi Laboratuvarı

Bu çalışmada hedef web uygulaması (`http://172.16.107.45:9005`) üzerinde temel web güvenlik zafiyetleri test edilmiş, zafiyetlerin sömürülme adımları ekran görüntüleriyle belgelenmiş ve çözüm önerileri sunulmuştur.

---

## 1. SQL Injection
**Nedir:** Kullanıcıdan alınan verilerin doğrulanmadan ve parametrelendirilmeden doğrudan veritabanı sorgularına eklenmesi sonucu, saldırganın SQL sorgu yapısını manipüle ederek veritabanından yetkisiz veri çekmesi veya kimlik doğrulamayı atlamasıdır.

**Adım adım:**
1. SQL Injection endpoint'indeki `username` parametresine tırnak işaretini kapatıp koşulu her zaman doğru (True) yapacak bir payload girdim:
   `http://172.16.107.45:9005/sql/?username=%27%20OR%20%271%27=%271` (`' OR '1'='1`)
2. Uygulama enjekte edilen SQL mantığını doğrudan çalıştırarak veritabanı satırını ekrana döndürdü.
3. Dönen çıktıda kullanıcıya ait parola hash değeri (`pbkdf2_sha256$1000000$...`), kullanıcı adı (`nimda`), e-posta adresi (`sametgumusaydin@gmail.com`) ve yetki durumları açıkça görüntülendi.

**Kanıt:**
* `1-sql-injection.png`

**Çözüm:** Veritabanı sorgularında kullanıcı girdileri asla metin birleştirme (string concatenation) ile eklenmemeli; **Prepared Statements (Parametreli Sorgular)** ve güvenli ORM yapıları kullanılmalıdır.

---

## 2. Reflected Cross-Site Scripting (XSS)
**Nedir:** Kullanıcıdan gelen girdilerin (URL parametresi, form alanı vb.) herhangi bir filtreleme veya HTML karakter kodlaması (encoding) uygulanmadan doğrudan web sayfasına yansıtılmasıdır. Saldırgan bu sayede kurbanın tarayıcısında zararlı JavaScript kodları çalıştırabilir.

**Adım adım:**
1. XSS endpoint'ine `comment` parametresi ile bir değer gönderdim:
   `http://172.16.107.45:9005/xss/?comment=Merhaba`
2. Uygulama, URL'den aldığı parametreyi hiçbir işlemden geçirmeden sayfaya **`Yorum: Merhaba`** şeklinde yansıttı.
3. Girdinin doğrudan DOM üzerine basılması, bu alana `<script>alert(1)</script>` gibi zararlı JavaScript payload'larının enjekte edilebileceğini ve Reflected XSS zafiyetinin bulunduğunu doğruladı.

**Kanıt:**
* `2-xss-merhaba.png`

**Çözüm:** Kullanıcıdan gelen tüm girdiler ekrana basılmadan önce bağlama uygun şekilde **HTML Encode** edilmeli ve tarayıcı tarafında **Content-Security-Policy (CSP)** başlıkları uygulanmalıdır.

---

## 3. Cross-Site Request Forgery (CSRF)
**Nedir:** Kurbanın hedef sitede aktif bir oturumu varken, saldırganın hazırladığı harici bir sayfa üzerinden kurbanın haberi ve rızası olmadan hedef uygulamaya yetkili istek (POST/GET) gönderilmesidir. Sunucu isteğin kaynağını ve kullanıcı niyetini doğrulamadığı için işlemi gerçekleştirir.

**Adım adım:**
1. Hedef uygulamadan bağımsız harici bir HTML dosyası (`csrf.html`) oluşturdum.
2. Sayfa içerisine hedef endpoint'e (`http://172.16.107.45:9005/csrf/`) gizli bir parametre (`name="test" value="harici_istek"`) ile POST isteği gönderen bir form ekledim.
3. Hazırladığım harici sayfayı tarayıcıda açıp **"Laboratuvar isteğini gönder"** butonuna tıkladım.
4. Farklı bir kaynaktan (origin) gönderilen POST isteğinin herhangi bir token doğrulaması olmadan sunucu tarafından kabul edilmesi CSRF zafiyetini kanıtladı.

**Kanıtlar:**
* `3-csrf-kod.png` (`csrf.html` kaynak kodu)
* `3-csrf-sayfa.png` (Harici test sayfası arayüzü)

**Çözüm:** Her form işleminde sunucu taraflı üretilen, tahmin edilemez ve tekil **CSRF Token** kullanılmalı; oturum çerezlerinde `SameSite=Strict` veya `SameSite=Lax` bayrağı aktif edilmelidir.

---

## 4. Session Yönetimi ve Sabit Admin Girişi
**Nedir:** Uygulamanın, kullanıcı giriş yaptıktan sonra mevcut oturum kimliğini (Session ID) yenilememesi (Session Fixation) ve yönetim panelinin zayıf/varsayılan kimlik bilgileriyle korunması sonucu saldırganın oturumu devralıp yönetimsel yetkiler elde etmesidir.

**Adım adım:**
1. Oturum test endpoint'ine (`http://172.16.107.45:9005/session/`) istek göndererek giriş işlemini gerçekleştirdim.
2. Uygulama oturum kimliğini yenilemek yerine **`Giriş başarılı, session fixation açık`** uyarısını döndürerek zafiyeti doğruladı.
3. Zayıf erişim kontrolleri ve sabit yönetici bilgileri üzerinden Django yönetim paneline (`http://172.16.107.45:9005/admin/auth/user/`) erişim sağlandı.
4. Yönetim paneli üzerinden **`sevvalbakirhan`** (`sevvalbakirhan@gmail.com`) adlı yeni bir kullanıcı hesabı oluşturuldu ve sistemdeki tüm kayıtlı kullanıcıların kullanıcı adı, ad-soyad ve e-posta listesi görüntülendi.

**Kanıtlar:**
* `4-session-fixation.png` (Session Fixation doğrulama çıktısı)
* `4-admin-kullanici-ekleme.png` (Yönetim panelinden yeni kullanıcı eklenmesi)
* `4-admin-kullanici-listesi.png` (Sistemdeki tüm kullanıcıların listelenmesi)

**Çözüm:** Kullanıcı kimlik doğrulaması (login) gerçekleştiği anda sunucu taraflı eski oturum sonlandırılmalı ve kullanıcıya **yeni bir Session ID** atanmalıdır. Varsayılan/sabit yönetici hesapları kaldırılmalı, yönetim panelleri güçlü parola politikaları ve çok faktörlü kimlik doğrulama (MFA) ile korunmalıdır.

---

## 5. Insecure Direct Object Reference (IDOR)
**Nedir:** Uygulamanın veritabanı nesnelerine (kullanıcı kaydı, dosya vb.) URL üzerindeki doğrudan bir referans (`id`) ile erişim sağlarken, isteği yapan kullanıcının bu veriye erişim yetkisi olup olmadığını kontrol etmemesidir.

**Adım adım:**
1. Tarayıcı adres çubuğundan IDOR test endpoint'ine `user_id` parametresi ile istek gönderdim:
   `http://172.16.107.45:9005/idor/?user_id=1`
2. Sunucu hiçbir yetki doğrulaması yapmadan 1 numaralı ID'ye sahip kullanıcının bilgilerini ekrana döndürdü: **`Kullanıcı: nimda, Email: sametgumusaydin@gmail.com`**.
3. URL üzerindeki `user_id` değerini değiştirerek diğer kullanıcılara ait hassas verilere yetkisiz şekilde erişilebildiği doğrulandı.

**Kanıt:**
* `5-idor-user1.png`

**Çözüm:** Her veri erişim isteğinde sunucu tarafında oturum sahibi kullanıcının yetkisi (Access Control) doğrulanmalı ve sıralı ID'ler yerine tahmin edilemeyen **UUID** yapıları tercih edilmelidir.

---

## 6. Clickjacking
**Nedir:** Hedef web sayfasının, saldırganın kontrolündeki başka bir sayfada görünmez veya yarı saydam bir `<iframe>` içerisine gömülerek kullanıcının farkında olmadan hedef sayfadaki butonlara veya bağlantılara tıklamaya yönlendirilmesidir.

**Adım adım:**
1. Hedef uygulamayı (`http://172.16.107.45:9005/clickjacking/`) `800x400` boyutlarında bir `<iframe>` içerisine gömen harici bir HTML test sayfası (`clickjacking.html`) oluşturdum.
2. CSS ile `iframe` katmanını yarı saydam (`opacity: 0.40`) hale getirerek arka plandaki hedef sayfanın görünürlüğünü test ettim (gerçek bir saldırı senaryosunda bu değer `0`'a yaklaştırılarak kurbanın çerçeveyi fark etmesi engellenir).
3. Hazırladığım harici test sayfasını tarayıcıda açtığımda hedef uygulamanın `<iframe>` içerisinde engellenmeden yüklendiği ve çerçeveleme (framing) korumasının bulunmadığı doğrulandı.

**Dosya ve Kanıt:**
* `clickjacking.html`
* `6-clickjacking-sayfa.png`

**Çözüm:** Sunucu HTTP yanıt başlıklarına `X-Frame-Options: DENY` (veya `SAMEORIGIN`) ya da modern tarayıcılar için `Content-Security-Policy: frame-ancestors 'self'` direktifi eklenmelidir.
