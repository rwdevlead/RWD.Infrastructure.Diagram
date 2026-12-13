using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace RWD.Infrastructure.Diagram.Infrastructure.Persistence;

/// <summary>
/// Applies per-connection SQLite PRAGMA settings (<c>busy_timeout</c> and <c>foreign_keys</c>)
/// whenever a database connection is opened.
/// </summary>
public sealed class SqlitePragmaInterceptor : DbConnectionInterceptor
{
    private readonly int _busyTimeoutMs;

    /// <summary>
    /// Initializes a new instance of the <see cref="SqlitePragmaInterceptor"/> class.
    /// </summary>
    /// <param name="busyTimeoutMs">The SQLite <c>busy_timeout</c> in milliseconds.</param>
    public SqlitePragmaInterceptor(int busyTimeoutMs = SqliteConnectionHelper.DefaultBusyTimeoutMs)
    {
        _busyTimeoutMs = busyTimeoutMs >= 0
            ? busyTimeoutMs
            : throw new ArgumentOutOfRangeException(nameof(busyTimeoutMs), "Busy timeout must be non-negative.");
    }

    /// <inheritdoc />
    public override void ConnectionOpened(DbConnection connection, ConnectionEndEventData eventData)
    {
        ApplyPragmas(connection);
        base.ConnectionOpened(connection, eventData);
    }

    /// <inheritdoc />
    public override async Task ConnectionOpenedAsync(
        DbConnection connection,
        ConnectionEndEventData eventData,
        CancellationToken cancellationToken = default)
    {
        await ApplyPragmasAsync(connection, cancellationToken);
        await base.ConnectionOpenedAsync(connection, eventData, cancellationToken);
    }

    private void ApplyPragmas(DbConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = $"PRAGMA busy_timeout = {_busyTimeoutMs}; PRAGMA foreign_keys = ON;";
        command.ExecuteNonQuery();
    }

    private async Task ApplyPragmasAsync(DbConnection connection, CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = $"PRAGMA busy_timeout = {_busyTimeoutMs}; PRAGMA foreign_keys = ON;";
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
