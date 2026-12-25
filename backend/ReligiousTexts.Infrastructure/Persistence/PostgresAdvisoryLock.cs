using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using Npgsql;
using ReligiousTexts.Application.Common.Locking;

namespace ReligiousTexts.Infrastructure.Persistence;

/// <summary>
/// <see cref="IExclusiveLock"/> with a PostgreSQL session advisory lock on a dedicated connection, so the lock does
/// not depend on when the DbContext opens or closes its own connection. The lock ends with the connection, also when
/// the process is killed.
/// </summary>
internal sealed class PostgresAdvisoryLock(NpgsqlDataSource dataSource) : IExclusiveLock
{
    public async Task<IAsyncDisposable?> TryAcquireAsync(string name, CancellationToken cancellationToken)
    {
        var key = BinaryPrimitives.ReadInt64BigEndian(SHA256.HashData(Encoding.UTF8.GetBytes($"religiontexts:{name}")));
        var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        try
        {
            await using var command = new NpgsqlCommand("SELECT pg_try_advisory_lock($1)", connection);
            command.Parameters.Add(new NpgsqlParameter<long> { TypedValue = key });
            if (await command.ExecuteScalarAsync(cancellationToken) is true)
            {
                return new Held(connection, key);
            }
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }

        await connection.DisposeAsync();
        return null;
    }

    private sealed class Held(NpgsqlConnection connection, long key) : IAsyncDisposable
    {
        public async ValueTask DisposeAsync()
        {
            try
            {
                await using var command = new NpgsqlCommand("SELECT pg_advisory_unlock($1)", connection);
                command.Parameters.Add(new NpgsqlParameter<long> { TypedValue = key });
                await command.ExecuteScalarAsync();
            }
            finally
            {
                await connection.DisposeAsync();
            }
        }
    }
}
