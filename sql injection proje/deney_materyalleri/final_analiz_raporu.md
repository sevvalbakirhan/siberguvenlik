# Blind SQL Injection Deney Analiz Raporu

| Yontem | SenaryoTipi | Tehdit | OrtMs | MaksMs | OrtKayit | AlarmSayisi |
| --- | --- | --- | --- | --- | --- | --- |
| DynamicSql | Normal_Var | 0 | 0,32 | 8 | 0,00 | 0 |
| FilteredDynamicSql | Normal_Var | 0 | 0,04 | 1 | 0,00 | 0 |
| ParameterizedSql | Normal_Var | 0 | 0,40 | 10 | 0,00 | 0 |
| EfCoreOrm | Normal_Var | 0 | 6,04 | 149 | 0,00 | 0 |
| DynamicSql | Normal_Yok | 0 | 0,00 | 0 | 0,00 | 0 |
| FilteredDynamicSql | Normal_Yok | 0 | 0,00 | 0 | 0,00 | 0 |
| ParameterizedSql | Normal_Yok | 0 | 0,00 | 0 | 0,00 | 0 |
| EfCoreOrm | Normal_Yok | 0 | 0,00 | 0 | 0,00 | 0 |
| DynamicSql | Boolean_True | 1 | 0,04 | 1 | 0,00 | 25 |
| FilteredDynamicSql | Boolean_True | 1 | 0,00 | 0 | 0,00 | 25 |
| ParameterizedSql | Boolean_True | 1 | 0,00 | 0 | 0,00 | 0 |
| EfCoreOrm | Boolean_True | 1 | 0,00 | 0 | 0,00 | 0 |
| DynamicSql | Boolean_False | 1 | 0,04 | 1 | 0,00 | 25 |
| FilteredDynamicSql | Boolean_False | 1 | 0,00 | 0 | 0,00 | 25 |
| ParameterizedSql | Boolean_False | 1 | 0,00 | 0 | 0,00 | 0 |
| EfCoreOrm | Boolean_False | 1 | 0,00 | 0 | 0,00 | 0 |
| DynamicSql | Time_Delay_0_5s | 1 | 512,80 | 515 | 0,00 | 25 |
| FilteredDynamicSql | Time_Delay_0_5s | 1 | 0,00 | 0 | 0,00 | 25 |
| ParameterizedSql | Time_Delay_0_5s | 1 | 0,00 | 0 | 0,00 | 0 |
| EfCoreOrm | Time_Delay_0_5s | 1 | 0,04 | 1 | 0,00 | 0 |
| DynamicSql | Time_Delay_1s | 1 | 1007,64 | 1017 | 0,00 | 25 |
| FilteredDynamicSql | Time_Delay_1s | 1 | 0,00 | 0 | 0,00 | 25 |
| ParameterizedSql | Time_Delay_1s | 1 | 0,08 | 2 | 0,00 | 0 |
| EfCoreOrm | Time_Delay_1s | 1 | 0,04 | 1 | 0,00 | 0 |
| DynamicSql | Bypass_UnionOr | 1 | 0,28 | 7 | 5,00 | 25 |
| FilteredDynamicSql | Bypass_UnionOr | 1 | 0,00 | 0 | 0,00 | 25 |
| ParameterizedSql | Bypass_UnionOr | 1 | 0,00 | 0 | 0,00 | 0 |
| EfCoreOrm | Bypass_UnionOr | 1 | 0,00 | 0 | 0,00 | 0 |

## Yontem Bazli Ortalama Sure (Ms)
- DynamicSql: OrtSure=217,30 ms | ToplamAlarm=125
- FilteredDynamicSql: OrtSure=0,01 ms | ToplamAlarm=125
- ParameterizedSql: OrtSure=0,07 ms | ToplamAlarm=0
- EfCoreOrm: OrtSure=0,87 ms | ToplamAlarm=0
