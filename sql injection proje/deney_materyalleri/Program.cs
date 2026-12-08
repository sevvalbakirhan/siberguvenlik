using System.Diagnostics;
using System.Text;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

const string connectionString = @"Server=SEVVALBAKIRHAN\SQLEXPRESS01;Database=BlindSqliLab;Trusted_Connection=True;TrustServerCertificate=True;";
const string outDir = @"C:\BlindSqliLab\deney_materyalleri";
const string rawCsvPath = $@"{outDir}\olcum_ham_veriler.csv";
const string summaryCsvPath = $@"{outDir}\ozet_metrikler.csv";
const string logPath = $@"{outDir}\tespit_loglari.txt";

Directory.CreateDirectory(outDir);

var options = new DbContextOptionsBuilder<AppDbContext>()
    .UseSqlServer(connectionString)
    .Options;

using var db = new AppDbContext(options);
await db.Database.EnsureCreatedAsync();

(string Tip, string Girdi)[] scenarios =
{
    ("Normal_Var", "sevval"),
    ("Normal_Yok", "olmayan_kullanici"),
    ("Boolean_True", "sevval' AND 1=1 --"),
    ("Boolean_False", "sevval' AND 1=2 --"),
    ("Time_Delay_1s", "sevval'; WAITFOR DELAY '0:0:1'; --")
};

const int repeatCount = 10;
var rawRecords = new List<MeasurementRow>();
var logBuilder = new StringBuilder();
logBuilder.AppendLine("=== BLIND SQLI TESPIT EDILEBILIRLIK GUNLUGU ===");

string[] methods = { "DynamicSql", "ParameterizedSql", "EfCoreOrm" };

foreach (var (tip, girdi) in scenarios)
{
    foreach (var method in methods)
    {
        for (int i = 1; i <= repeatCount; i++)
        {
            var sw = Stopwatch.StartNew();
            int kayitSayisi = 0;
            string durum = "OK";
            string tespitSinyali = "TEMIZ";

            try
            {
                kayitSayisi = method switch
                {
                    "DynamicSql" => await RunDynamic(connectionString, girdi),
                    "ParameterizedSql" => await RunParameterized(connectionString, girdi),
                    "EfCoreOrm" => await RunEfCore(db, girdi),
                    _ => 0
                };
            }
            catch (Exception ex)
            {
                durum = $"HATA_{ex.GetType().Name}";
                tespitSinyali = "ISTISNA_KAYDI";
            }
            finally
            {
                sw.Stop();
            }

            long sureMs = sw.ElapsedMilliseconds;
            bool supheliKarakter = girdi.Contains('\'') || girdi.Contains("--") || girdi.Contains("WAITFOR", StringComparison.OrdinalIgnoreCase);
            bool gecikmeUyarisi = sureMs >= 900;

            if (gecikmeUyarisi && supheliKarakter)
                tespitSinyali = "YUKSEK_ALARM_GECIKME_VE_PAYLOAD";
            else if (gecikmeUyarisi)
                tespitSinyali = "UYARI_YUKSEK_GECIKME";
            else if (supheliKarakter && method == "DynamicSql")
                tespitSinyali = "UYARI_DINAMIK_SQL_PAYLOAD";
            else if (supheliKarakter)
                tespitSinyali = "GOZLEMLENDI_PARAMETRE_IZOLE";

            if (tespitSinyali != "TEMIZ")
            {
                logBuilder.AppendLine($"[{DateTime.Now:HH:mm:ss}] Yontem={method} | Senaryo={tip} | Tekrar={i} | Sure={sureMs}ms | Kayit={kayitSayisi} | Durum={durum} | Sinyal={tespitSinyali}");
            }

            rawRecords.Add(new MeasurementRow(
                method,
                tip,
                i,
                girdi.Replace(",", ";"),
                kayitSayisi,
                sureMs,
                durum,
                tespitSinyali
            ));
        }
    }
}

var rawSb = new StringBuilder();
rawSb.AppendLine("Yontem,SenaryoTipi,TekrarNo,Girdi,KayitSayisi,SureMs,Durum,TespitSinyali");
foreach (var r in rawRecords)
{
    rawSb.AppendLine($"{r.Yontem},{r.SenaryoTipi},{r.TekrarNo},{r.Girdi},{r.KayitSayisi},{r.SureMs},{r.Durum},{r.TespitSinyali}");
}
await File.WriteAllTextAsync(rawCsvPath, rawSb.ToString(), Encoding.UTF8);

var summarySb = new StringBuilder();
summarySb.AppendLine("Yontem,SenaryoTipi,OrtalamaSureMs,MaksimumSureMs,OrtalamaKayit,AlarmSayisi");

var grouped = rawRecords.GroupBy(x => new { x.Yontem, x.SenaryoTipi });
foreach (var g in grouped)
{
    double avgMs = g.Average(x => x.SureMs);
    long maxMs = g.Max(x => x.SureMs);
    double avgCount = g.Average(x => x.KayitSayisi);
    int alarmCount = g.Count(x => x.TespitSinyali.StartsWith("YUKSEK_ALARM") || x.TespitSinyali.StartsWith("UYARI") || x.TespitSinyali.StartsWith("ISTISNA"));

    summarySb.AppendLine($"{g.Key.Yontem},{g.Key.SenaryoTipi},{avgMs:F2},{maxMs},{avgCount:F2},{alarmCount}");
}
await File.WriteAllTextAsync(summaryCsvPath, summarySb.ToString(), Encoding.UTF8);
await File.WriteAllTextAsync(logPath, logBuilder.ToString(), Encoding.UTF8);

Console.WriteLine("DENEY TAMAMLANDI.");
Console.WriteLine($"Ham veri : {rawCsvPath}");
Console.WriteLine($"Ozet tablo: {summaryCsvPath}");
Console.WriteLine($"Log dosyasi: {logPath}");

static async Task<int> RunDynamic(string connStr, string input)
{
    using var conn = new SqlConnection(connStr);
    await conn.OpenAsync();
    string sql = $"SELECT Id, Username, Email, Role FROM dbo.Users WHERE Username = '{input}'";
    using var cmd = new SqlCommand(sql, conn);
    using var reader = await cmd.ExecuteReaderAsync();
    int count = 0;
    while (await reader.ReadAsync()) count++;
    return count;
}

static async Task<int> RunParameterized(string connStr, string input)
{
    using var conn = new SqlConnection(connStr);
    await conn.OpenAsync();
    string sql = "SELECT Id, Username, Email, Role FROM dbo.Users WHERE Username = @Username";
    using var cmd = new SqlCommand(sql, conn);
    cmd.Parameters.Add("@Username", System.Data.SqlDbType.NVarChar, 50).Value = input;
    using var reader = await cmd.ExecuteReaderAsync();
    int count = 0;
    while (await reader.ReadAsync()) count++;
    return count;
}

static async Task<int> RunEfCore(AppDbContext db, string input)
{
    var list = await db.Users
        .AsNoTracking()
        .Where(u => u.Username == input)
        .ToListAsync();
    return list.Count;
}

public record MeasurementRow(
    string Yontem,
    string SenaryoTipi,
    int TekrarNo,
    string Girdi,
    int KayitSayisi,
    long SureMs,
    string Durum,
    string TespitSinyali
);

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
}