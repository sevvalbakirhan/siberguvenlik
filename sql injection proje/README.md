# Blind SQL Injection Lab (`sql injection proje`)

Docker uzerinde calisan Microsoft SQL Server ve ASP.NET Core Web API (.NET 9) ortaminda Blind SQL Injection (Boolean ve Time-based), filtreleme davranisi, parametreli sorgu savunmalari ve tespit edilebilirlik telemetrisi uzerine yapilan uygulamali laboratuvar calismasi.

## 1. Bulgular ve Cikarim Sonuclari
- **Kor Cikarim (`exploit/kor_cikart.py`):** `/api/dynamic` uzerinden `user1` kullanicisinin 64 karakterlik `PasswordHash` degeri (`6B86B273FF34FCE19D6B804EFF5A3F5747ADA4EAA22F1D49C01E52DDB7875B4B`) **376 istek** ve **19.12 saniyede** cikarildi; zaman tabanli testte `1=1` `True`, `1=2` `False` dogrulandi.
- **sqlmap Dogrulamasi:** `/api/dynamic` icin **boolean-based blind** ve **time-based blind** (`Microsoft SQL Server 2022`) dogrulandi; `/api/parameterized` zafiyetsiz bulundu.
- **Filtre Testi (`exploit/filtre_test.py`):** Atlatma orani **0/6 (%0.0)** (tum 6 enjeksiyon girdisi `HTTP 400` ile engellendi), yanlis pozitif orani **2/4 (%50.0)** olculdu.

## 2. Uc Nokta Karsilastirmasi
- `/api/dynamic`: Zafiyetli (Boolean ve Time-based Blind SQLi)
- `/api/filtered`: Kara liste filtreli; atlatma `%0.0`, yanlis pozitif `%50.0`
- `/api/parameterized`: Guvenli (parametreli sorgu)
- `/api/efcore`: Guvenli (parametreli LINQ sorgusu)
- `/api/efcore-raw`: Zafiyetli (`FromSqlRaw` string birlestirme)
- `/api/efcore-interp`: Guvenli (`FromSqlInterpolated` parametreli calistirma)
- `/api/dapper-param`: Guvenli (Dapper parametreli sorgu)
- `/api/sp-guvenli`: Guvenli (sakli yordam parametresi)
- `/api/sp-riskli`: Zafiyetli (sakli yordam icinde dinamik `sp_executesql`)

## 3. Tespit Edilebilirlik Olcumleri (`exploit/tespit_olcum.py`)
- `dynamic_normal`: `HTTP 200` | `13.4 ms`
- `dynamic_boolean`: `HTTP 200` | `15.9 ms`
- `dynamic_time`: `HTTP 200` | `329.4 ms`
- `filtered_engel`: `HTTP 400` | `30.1 ms`
- `param_enjeksiyon`: `HTTP 200` | `36.8 ms`
- `efcore_raw_inj`: `HTTP 200` | `683.7 ms`
- `dapper_param_inj`: `HTTP 200` | `45.1 ms`
