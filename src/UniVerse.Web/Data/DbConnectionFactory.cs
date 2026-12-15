using Npgsql;

namespace UniVerse.Web.Data;

public record DatabaseHealthResult(bool IsReady, string Message, int TableCount);

public class DbConnectionFactory : IDisposable
{
    private readonly string _connectionString;
    private readonly NpgsqlDataSource _dataSource;
    private readonly IWebHostEnvironment _env;

    public DbConnectionFactory(IConfiguration configuration, IWebHostEnvironment env)
    {
        _connectionString = configuration.GetConnectionString("UniVerseDb")
            ?? throw new InvalidOperationException("ConnectionStrings:UniVerseDb bulunamadı.");
        _dataSource = NpgsqlDataSource.Create(_connectionString);
        _env = env;
    }

    public ValueTask<NpgsqlConnection> OpenConnectionAsync(CancellationToken ct = default)
        => _dataSource.OpenConnectionAsync(ct);

    public string GetMaskedConnectionInfo()
    {
        var builder = new NpgsqlConnectionStringBuilder(_connectionString);
        return $"Host={builder.Host};Port={builder.Port};Database={builder.Database};Username={builder.Username}";
    }

    public async Task<DatabaseHealthResult> CheckDatabaseHealthAsync()
    {
        try
        {
            await using var conn = await OpenConnectionAsync();
            const string sql = @"
                SELECT COUNT(*)::INTEGER
                FROM information_schema.tables
                WHERE table_schema = 'public' AND table_type = 'BASE TABLE';";
            await using var cmd = new NpgsqlCommand(sql, conn);
            var count = Convert.ToInt32(await cmd.ExecuteScalarAsync());

            if (count < 15)
            {
                return new DatabaseHealthResult(
                    false,
                    $"Veri tabanına bağlanıldı ancak beklenen 15 tablodan yalnızca {count} tanesi mevcut.",
                    count);
            }

            return new DatabaseHealthResult(true, "PostgreSQL bağlantısı ve 15 tabloluk 3NF şema hazır.", count);
        }
        catch (Exception ex)
        {
            return new DatabaseHealthResult(false, ex.Message, 0);
        }
    }

    /// <summary>
    /// Geliştirme kolaylığı için veritabanı henüz kurulmamışsa sql/ klasöründeki 01..04 betiklerini sırayla çalıştırır.
    /// </summary>
    public async Task<(bool Success, string Message)> InitializeSchemaAndSeedAsync()
    {
        try
        {
            var builder = new NpgsqlConnectionStringBuilder(_connectionString);
            var targetDb = builder.Database ?? "universe_db";

            // 1. Hedef veritabanı yoksa postgres yönetim veritabanı üzerinden oluştur
            var adminBuilder = new NpgsqlConnectionStringBuilder(_connectionString) { Database = "postgres" };
            await using (var adminConn = new NpgsqlConnection(adminBuilder.ConnectionString))
            {
                await adminConn.OpenAsync();
                await using var checkCmd = new NpgsqlCommand(
                    "SELECT 1 FROM pg_database WHERE datname = @dbName;", adminConn);
                checkCmd.Parameters.AddWithValue("dbName", targetDb);
                var exists = await checkCmd.ExecuteScalarAsync();

                if (exists is null)
                {
                    await using var createDbCmd = new NpgsqlCommand($"CREATE DATABASE \"{targetDb}\";", adminConn);
                    await createDbCmd.ExecuteNonQueryAsync();
                }
            }

            // 2. sql/ klasörünü bul ve 01 -> 02 -> 03 -> 04 sırasıyla çalıştır
            var sqlCandidates = new[]
            {
                Path.Combine(AppContext.BaseDirectory, "sql"),
                Path.Combine(_env.ContentRootPath, "sql"),
                Path.GetFullPath(Path.Combine(_env.ContentRootPath, "..", "..", "sql"))
            };
            var sqlDir = sqlCandidates.FirstOrDefault(Directory.Exists);
            if (sqlDir is null)
            {
                return (false, $"SQL klasörü bulunamadı. Denenen konumlar: {string.Join(", ", sqlCandidates)}");
            }

            var scriptFiles = new[]
            {
                "01_schema_ddl.sql",
                "02_indexes_and_views.sql",
                "03_functions_procedures_triggers.sql",
                "04_seed_data.sql"
            };

            await using var conn = await OpenConnectionAsync();
            foreach (var file in scriptFiles)
            {
                var fullPath = Path.Combine(sqlDir, file);
                var sqlContent = await File.ReadAllTextAsync(fullPath);
                await using var scriptCmd = new NpgsqlCommand(sqlContent, conn);
                await scriptCmd.ExecuteNonQueryAsync();
            }

            // 3. Seed kullanıcılarının şifre özetini BCrypt.Net ile doğrulanabilir gerçek hash ile senkronize et
            var demoHash = BCrypt.Net.BCrypt.HashPassword("UniVerse2026!", workFactor: 11);
            await using (var syncHashCmd = new NpgsqlCommand(
                "UPDATE users SET password_hash = @hash WHERE password_hash LIKE '$2a$12$R9h%';", conn))
            {
                syncHashCmd.Parameters.AddWithValue("hash", demoHash);
                await syncHashCmd.ExecuteNonQueryAsync();
            }

            return (true, "Tüm tablolar (15 tablo), indeksler, görünümler, saklı yordamlar, tetikleyiciler ve başlangıç verileri başarıyla yüklendi!");
        }
        catch (Exception ex)
        {
            return (false, $"Kurulum hatası: {ex.Message}");
        }
    }

    public void Dispose() => _dataSource.Dispose();
}
