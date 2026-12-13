using Microsoft.Data.Sqlite;

namespace RWD.Infrastructure.Diagram.Infrastructure.Persistence;

/// <summary>
/// Resolves SQLite connection strings and configures share-safe defaults for container and network mounts.
/// </summary>
public static class SqliteConnectionHelper
{
    private static readonly HashSet<string> AllowedJournalModes = new(StringComparer.OrdinalIgnoreCase)
    {
        "DELETE",
        "TRUNCATE",
        "PERSIST",
        "MEMORY",
        "WAL",
        "OFF"
    };

    /// <summary>
    /// Default SQLite journal mode (<c>DELETE</c>) to avoid <c>-shm</c>/<c>-wal</c> memory-mapped locking issues on NFS/SMB shares.
    /// </summary>
    public const string DefaultJournalMode = "DELETE";

    /// <summary>
    /// Default SQLite busy timeout in milliseconds to tolerate higher I/O latency on mounted shares.
    /// </summary>
    public const int DefaultBusyTimeoutMs = 10000;

    /// <summary>
    /// Resolves a configured <c>DATABASE_URL</c> or file path into a normalized SQLite connection string.
    /// </summary>
    /// <param name="databaseUrl">The raw <c>DATABASE_URL</c> value, or <c>null</c> to use the environment default.</param>
    /// <param name="isDevelopment">Whether the application is running in Development mode.</param>
    /// <param name="pooling">Optional connection pooling override; defaults to <c>false</c> to release share file locks promptly.</param>
    /// <param name="defaultTimeoutSeconds">Command/connection timeout in seconds.</param>
    /// <returns>A normalized SQLite connection string.</returns>
    public static string ResolveConnectionString(
        string? databaseUrl,
        bool isDevelopment = false,
        bool? pooling = null,
        int defaultTimeoutSeconds = 30)
    {
        var raw = string.IsNullOrWhiteSpace(databaseUrl)
            ? (isDevelopment ? "data/homelab-hub.db" : "/data/homelab-hub.db")
            : databaseUrl.Trim();

        string connectionString;
        if (raw.StartsWith("sqlite:///", StringComparison.OrdinalIgnoreCase))
        {
            var pathPart = raw.Substring(10);
            connectionString = pathPart.Equals(":memory:", StringComparison.OrdinalIgnoreCase)
                ? "Data Source=:memory:"
                : $"Data Source=/{pathPart.TrimStart('/')}";
        }
        else if (raw.StartsWith("sqlite://", StringComparison.OrdinalIgnoreCase))
        {
            connectionString = $"Data Source={raw.Substring(9)}";
        }
        else if (!raw.Contains("Data Source=", StringComparison.OrdinalIgnoreCase) &&
                 !raw.Contains("Filename=", StringComparison.OrdinalIgnoreCase))
        {
            connectionString = $"Data Source={raw}";
        }
        else
        {
            connectionString = raw;
        }

        var builder = new SqliteConnectionStringBuilder(connectionString)
        {
            DefaultTimeout = defaultTimeoutSeconds
        };

        // Disable pooling by default so connections close and release file locks on network shares immediately.
        if (pooling.HasValue)
        {
            builder.Pooling = pooling.Value;
        }
        else if (!connectionString.Contains("Pooling=", StringComparison.OrdinalIgnoreCase))
        {
            builder.Pooling = false;
        }

        return builder.ConnectionString;
    }

    /// <summary>
    /// Ensures the parent directory for a file-based SQLite connection string exists.
    /// </summary>
    /// <param name="connectionString">The normalized SQLite connection string.</param>
    public static void EnsureDatabaseDirectoryExists(string connectionString)
    {
        var csBuilder = new SqliteConnectionStringBuilder(connectionString);
        var dbPath = csBuilder.DataSource;
        if (string.IsNullOrEmpty(dbPath) || dbPath.Equals(":memory:", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var dbDirectory = Path.GetDirectoryName(dbPath);
        if (!string.IsNullOrEmpty(dbDirectory) && !Directory.Exists(dbDirectory))
        {
            Directory.CreateDirectory(dbDirectory);
        }
    }

    /// <summary>
    /// Validates and normalizes a SQLite journal mode name.
    /// </summary>
    /// <param name="journalMode">The requested journal mode, or <c>null</c> for the default.</param>
    /// <returns>An uppercase, allowlisted SQLite journal mode.</returns>
    public static string NormalizeJournalMode(string? journalMode)
    {
        if (string.IsNullOrWhiteSpace(journalMode))
        {
            return DefaultJournalMode;
        }

        var normalized = journalMode.Trim().ToUpperInvariant();
        if (!AllowedJournalModes.Contains(normalized))
        {
            throw new ArgumentException($"Unsupported SQLite journal mode '{journalMode}'.", nameof(journalMode));
        }

        return normalized;
    }

    /// <summary>
    /// Returns a constant <c>PRAGMA journal_mode</c> SQL statement for the given mode.
    /// </summary>
    /// <param name="journalMode">The requested journal mode, or <c>null</c> for the default.</param>
    /// <returns>A constant SQLite <c>PRAGMA</c> statement.</returns>
    public static string GetJournalModePragmaSql(string? journalMode)
    {
        return NormalizeJournalMode(journalMode) switch
        {
            "DELETE" => "PRAGMA journal_mode = DELETE;",
            "TRUNCATE" => "PRAGMA journal_mode = TRUNCATE;",
            "PERSIST" => "PRAGMA journal_mode = PERSIST;",
            "MEMORY" => "PRAGMA journal_mode = MEMORY;",
            "WAL" => "PRAGMA journal_mode = WAL;",
            "OFF" => "PRAGMA journal_mode = OFF;",
            _ => throw new ArgumentException($"Unsupported SQLite journal mode '{journalMode}'.", nameof(journalMode))
        };
    }
}
