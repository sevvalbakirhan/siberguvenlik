using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();
string connStr = builder.Configuration.GetConnectionString("Default")!;

static bool KaraListeEngel(string input)
{
    string upper = input.ToUpperInvariant();
    string[] yasakli = { "UNION", "SELECT", "OR ", "--", "/*", "*/", "WAITFOR", "DELAY", ";" };
    return yasakli.Any(k => upper.Contains(k));
}

app.MapGet("/api/dynamic", async ([FromQuery] string? username, AppDbContext db) =>
{
    string u = username ?? string.Empty;
    string sql = $"SELECT TOP 1 Id FROM dbo.Users WHERE Username = '{u}'";
    var rows = await db.Database.SqlQueryRaw<int>(sql).ToListAsync();
    return Results.Ok(new { bulundu = rows.Count > 0 });
});

app.MapGet("/api/filtered", async ([FromQuery] string? username, AppDbContext db) =>
{
    string u = username ?? string.Empty;
    if (KaraListeEngel(u))
        return Results.BadRequest(new { bulundu = false, engel = "KaraListe" });
    string sql = $"SELECT TOP 1 Id FROM dbo.Users WHERE Username = '{u}'";
    var rows = await db.Database.SqlQueryRaw<int>(sql).ToListAsync();
    return Results.Ok(new { bulundu = rows.Count > 0 });
});

app.MapGet("/api/parameterized", async ([FromQuery] string? username) =>
{
    string u = username ?? string.Empty;
    await using var conn = new SqlConnection(connStr);
    await conn.OpenAsync();
    await using var cmd = new SqlCommand("SELECT TOP 1 Id FROM dbo.Users WHERE Username = @Username", conn);
    cmd.Parameters.AddWithValue("@Username", u);
    var result = await cmd.ExecuteScalarAsync();
    return Results.Ok(new { bulundu = result != null && result != DBNull.Value });
});

app.MapGet("/api/efcore", async ([FromQuery] string? username, AppDbContext db) =>
{
    string u = username ?? string.Empty;
    bool exists = await db.Users.AnyAsync(x => x.Username == u);
    return Results.Ok(new { bulundu = exists });
});

app.MapGet("/api/efcore-raw", async ([FromQuery] string? username, AppDbContext db) =>
{
    string u = username ?? string.Empty;
    string sql = $"SELECT * FROM dbo.Users WHERE Username = '{u}'";
    var list = await db.Users.FromSqlRaw(sql).ToListAsync();
    return Results.Ok(new { bulundu = list.Count > 0 });
});

app.MapGet("/api/efcore-interp", async ([FromQuery] string? username, AppDbContext db) =>
{
    string u = username ?? string.Empty;
    var list = await db.Users.FromSqlInterpolated($"SELECT * FROM dbo.Users WHERE Username = {u}").ToListAsync();
    return Results.Ok(new { bulundu = list.Count > 0 });
});

app.MapGet("/api/dapper-param", async ([FromQuery] string? username) =>
{
    string u = username ?? string.Empty;
   using IDbConnection conn = new SqlConnection(connStr);
    var rows = await conn.QueryAsync<User>(
        "SELECT TOP 1 Id, Username FROM dbo.Users WHERE Username = @Username",
        new { Username = u });
    return Results.Ok(new { bulundu = rows.Any() });
});

app.MapGet("/api/sp-guvenli", async ([FromQuery] string? username) =>
{
    string u = username ?? string.Empty;
    await using var conn = new SqlConnection(connStr);
    await conn.OpenAsync();
    await using var cmd = new SqlCommand("dbo.sp_KullaniciBul_Guvenli", conn);
    cmd.CommandType = CommandType.StoredProcedure;
    cmd.Parameters.AddWithValue("@Username", u);
    var result = await cmd.ExecuteScalarAsync();
    return Results.Ok(new { bulundu = result != null && result != DBNull.Value });
});

app.MapGet("/api/sp-riskli", async ([FromQuery] string? username) =>
{
    string u = username ?? string.Empty;
    await using var conn = new SqlConnection(connStr);
    await conn.OpenAsync();
    await using var cmd = new SqlCommand("dbo.sp_KullaniciBul_Riskli", conn);
    cmd.CommandType = CommandType.StoredProcedure;
    cmd.Parameters.AddWithValue("@Username", u);
    var result = await cmd.ExecuteScalarAsync();
    return Results.Ok(new { bulundu = result != null && result != DBNull.Value });
});

app.Run();

public class User
{
    public int Id { get; set; }
    public string? Username { get; set; }
    public string? PasswordHash { get; set; }
    public string? Email { get; set; }
}

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
}