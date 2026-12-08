# Blind SQL Injection ve Savunma Mekanizmalarinin Uygulamali Analizi

## Ozeti
Bu calismada Docker tabanli Microsoft SQL Server 2022 ve .NET 9 ASP.NET Core Web API uzerinde Boolean ve Time-based Blind SQL Injection zafiyetleri, kara liste filtrelemenin yanlis pozitif etkisi, parametreli sorgu ve sakli yordam savunmalari ile tespit telemetrisi incelenmistir.

## 1. Zafiyetli ve Guvenli Uc Noktalar
- `/api/dynamic`: Dinamik SQL birlestirme nedeniyle Boolean ve Time-based Blind SQLi acigi barindirir.
- `/api/filtered`: Kara liste filtresi ile 6/6 (%0.0) atlatma engellenmis ancak 2/4 (%50.0) yanlis pozitif uretmistir.
- `/api/parameterized`, `/api/efcore`, `/api/efcore-interp`, `/api/dapper-param`, `/api/sp-guvenli`: Parametreli calistirma ile enjeksiyona karsi guvenlidir.
- `/api/efcore-raw` ve `/api/sp-riskli`: Ham string birlestirme ve dinamik `sp_executesql` nedeniyle zafiyetlidir.

## 2. Cikarim ve Tespit Bulgulari
- `kor_cikart.py` ile `user1` icin 64 karakterlik `PasswordHash` (`6B86B273FF34FCE19D6B804EFF5A3F5747ADA4EAA22F1D49C01E52DDB7875B4B`) 376 istekte 19.12 saniyede cikarilmistir.
- `sqlmap` taramasi `/api/dynamic` icin Boolean ve Time-based Blind (`Microsoft SQL Server 2022`) bulgularini dogrulamistir.
- `tespit_olcum.py` olcumlerinde `dynamic_time` 329.4 ms, `efcore_raw_inj` 683.7 ms, `filtered_engel` ise HTTP 400 (30.1 ms) olarak kaydedilmistir.
