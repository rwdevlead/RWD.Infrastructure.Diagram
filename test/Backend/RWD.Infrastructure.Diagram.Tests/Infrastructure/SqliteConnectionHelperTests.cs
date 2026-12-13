using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RWD.Infrastructure.Diagram.Infrastructure.Persistence;

namespace RWD.Infrastructure.Diagram.Tests.Infrastructure;

public class SqliteConnectionHelperTests
{
    [Theory]
    [InlineData("sqlite:///data/homelab-hub.db", "/data/homelab-hub.db")]
    [InlineData("sqlite:////data/homelab-hub.db", "/data/homelab-hub.db")]
    [InlineData("sqlite://./data/homelab-hub.db", "./data/homelab-hub.db")]
    [InlineData("/mnt/share/infradraw/homelab-hub.db", "/mnt/share/infradraw/homelab-hub.db")]
    [InlineData("Data Source=/mnt/share/app.db", "/mnt/share/app.db")]
    public void ResolveConnectionString_NormalizesDataSourceAndDisablesPoolingByDefault(string input, string expectedDataSource)
    {
        var result = SqliteConnectionHelper.ResolveConnectionString(input);
        var builder = new SqliteConnectionStringBuilder(result);

        Assert.Equal(expectedDataSource, builder.DataSource);
        Assert.False(builder.Pooling);
        Assert.Equal(30, builder.DefaultTimeout);
    }

    [Fact]
    public void ResolveConnectionString_UsesEnvironmentAppropriateDefaultsWhenUnset()
    {
        var prod = new SqliteConnectionStringBuilder(
            SqliteConnectionHelper.ResolveConnectionString(null, isDevelopment: false));
        var dev = new SqliteConnectionStringBuilder(
            SqliteConnectionHelper.ResolveConnectionString(null, isDevelopment: true));

        Assert.Equal("/data/homelab-hub.db", prod.DataSource);
        Assert.Equal("data/homelab-hub.db", dev.DataSource);
    }

    [Fact]
    public void ResolveConnectionString_RespectsExplicitPoolingOverride()
    {
        var result = SqliteConnectionHelper.ResolveConnectionString("/data/test.db", pooling: true);
        var builder = new SqliteConnectionStringBuilder(result);

        Assert.True(builder.Pooling);
    }

    [Theory]
    [InlineData(null, "DELETE")]
    [InlineData("", "DELETE")]
    [InlineData("delete", "DELETE")]
    [InlineData("wal", "WAL")]
    [InlineData("TRUNCATE", "TRUNCATE")]
    public void NormalizeJournalMode_ReturnsAllowlistedMode(string? input, string expected)
    {
        Assert.Equal(expected, SqliteConnectionHelper.NormalizeJournalMode(input));
    }

    [Fact]
    public void NormalizeJournalMode_ThrowsForUnsupportedValue()
    {
        Assert.Throws<ArgumentException>(() => SqliteConnectionHelper.NormalizeJournalMode("INVALID; DROP TABLE"));
    }

    [Fact]
    public async Task SqlitePragmaInterceptor_AppliesBusyTimeoutAndForeignKeysOnOpen()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), $"infradraw-test-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
        var dbPath = Path.Combine(tempDir, "test.db");

        try
        {
            var connectionString = SqliteConnectionHelper.ResolveConnectionString(dbPath);
            var interceptor = new SqlitePragmaInterceptor(busyTimeoutMs: 7500);

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(connectionString)
                .AddInterceptors(interceptor)
                .Options;

            await using var context = new AppDbContext(options);
            await context.Database.OpenConnectionAsync();

            var conn = context.Database.GetDbConnection();
            await using var cmd = conn.CreateCommand();

            cmd.CommandText = "PRAGMA busy_timeout;";
            var busyTimeout = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            Assert.Equal(7500, busyTimeout);

            cmd.CommandText = "PRAGMA foreign_keys;";
            var foreignKeys = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            Assert.Equal(1, foreignKeys);
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }
    }
}
