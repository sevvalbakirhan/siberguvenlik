# Ağ Güvenliği ve Veri İletimi Laboratuvar Notları

Bu depo, ağ iletişiminin üst katmanlarında (Sunum ve Uygulama Katmanları) veri güvenliği, şifreleme, güvenli veri sıkıştırma ve web tabanlı veri serileştirme/kodlama pratiklerini içermektedir.

## 1. TLS Protokolü ve Wireshark ile Ağ Trafiği Analizi
**TLS (Transport Layer Security)**, internet üzerindeki iletişimi şifreleyerek veri gizliliğini ve bütünlüğünü sağlayan güvenlik protokolüdür.
* **TLS 1.2 / 1.3 & TCP 443:** HTTPS bağlantılarında güvenli iletişimi ve port yönetimini ifade eder.
* **Application Data:** El sıkışma (Handshake) aşamasından sonra TLS üzerinden şifreli olarak taşınan uygulama verileridir.
* **Wireshark Analizi:** Ağ paketleri yakalandığında, TLS şifrelemesi sayesinde paket içeriğindeki uygulama verilerinin doğrudan okunamadığı doğrulanmıştır.

## 2. Python Zlib ile Güvenli Veri Açma (Decompression)
Sıkıştırılmış verilerin kontrolsüz açılması, küçük boyutlu zararlı dosyaların bellekte devasa boyutlara ulaşarak sistemi kilitlemesine (**Decompression Bomb / Zip Bomb**) yol açabilir. 

Bu riski önlemek için `zlib.decompressobj()` kullanılarak boyut kontrollü açma işlemi uygulanmıştır:
* `MAX_OUTPUT`: Açılabilecek maksimum veri boyutunu sınırlar.
* `eof`: Veri açma işleminin eksiksiz tamamlanıp tamamlanmadığını kontrol eder.
* `unused_data`: Sıkıştırılmış veri bloğunun dışında kalan beklenmeyen ek verileri tespit eder.

## 3. Web Tarayıcı Konsolu: Serileştirme, Encoding ve API İstekleri
Tarayıcı geliştirici araçları (DevTools Console) üzerinde veri dönüşümü ve HTTP iletişimi pratikleri yapılmıştır:
* **JSON Serileştirme:** `JSON.stringify()` ve `JSON.parse()` metotları ile nesne-metin dönüşümleri.
* **HTTP İstekleri:** `fetch()` API kullanılarak `GET` ve `POST` isteklerinin gönderilmesi ve yanıtların işlenmesi.
* **Karakter ve Veri Kodlama (Encoding):** 
  * `TextEncoder` & `TextDecoder` ile UTF-8 bayt dizisi (`Uint8Array`) dönüşümleri.
  * `btoa()` & `atob()` fonksiyonları ile Base64 kodlama ve çözme işlemleri.
