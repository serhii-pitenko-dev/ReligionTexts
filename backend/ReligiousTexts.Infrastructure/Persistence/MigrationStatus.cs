using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ReligiousTexts.Infrastructure.Persistence;

public static class MigrationStatus
{
    /// <summary>
    /// The migrations not yet applied. On a database without a migrations history table every migration is pending.
    /// </summary>
    /// <remarks>
    /// Npgsql's history repository reports that the table always exists and swallows the failing query instead, which
    /// EF Core still logs as an error. <c>to_regclass</c> resolves the unqualified name through the same search_path as
    /// that query, so a fresh database is recognised without one.
    /// </remarks>
    public static async Task<IReadOnlyList<string>> GetPendingAsync(AppDbContext db, CancellationToken cancellationToken)
    {
        bool historyExists;
        await db.Database.OpenConnectionAsync(cancellationToken);
        try
        {
            await using var command = db.Database.GetDbConnection().CreateCommand();
            command.CommandText = $"SELECT to_regclass('\"{HistoryRepository.DefaultTableName}\"') IS NOT NULL";
            historyExists = await command.ExecuteScalarAsync(cancellationToken) is true;
        }
        finally
        {
            await db.Database.CloseConnectionAsync();
        }

        return historyExists
            ? (await db.Database.GetPendingMigrationsAsync(cancellationToken)).ToList()
            : db.Database.GetMigrations().ToList();
    }
}
