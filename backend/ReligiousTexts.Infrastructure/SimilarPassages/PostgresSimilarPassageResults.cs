using System.Data.Common;
using System.Net.Sockets;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Npgsql;
using ReligiousTexts.Application.SimilarPassages;

namespace ReligiousTexts.Infrastructure.SimilarPassages;

/// <summary>
/// Reads the prepared M11 text-similarity results from one store (<see cref="SimilarResultsStore"/>): the units, the
/// relation method (contexts, fusion, NLI checks), each model's relation source record and its similar and opposite groups,
/// and the context ranges of the passage and of every group member. Only plain SQL over stored rows, in one read-only
/// repeatable-read transaction: no vector operator runs here, so the API needs no pgvector client support and no model.
/// </summary>
/// <remarks>
/// Two stores: the separate M11 analysis database with its read-only role (D-122), configured with
/// <c>ConnectionStrings:Analysis</c>, or the analysis schemas of the application database (D-127, M12.1), read through the
/// application's data source. When the store cannot be reached or answers with an error, the lookup says so and the reader
/// shows that state; nothing else in the reader depends on it (INF-07). The log entry holds only the exception types and
/// SQLSTATE (INF-11), never a message, which could name the database user or quote values. The verse-only candidates of
/// the first run (task 001) stay as the baseline for comparison; the reader serves the latest relation method with
/// results.
/// </remarks>
internal sealed partial class PostgresSimilarPassageResults(
    NpgsqlDataSource dataSource, SimilarResultsStore store, ILogger<PostgresSimilarPassageResults> logger)
    : ISimilarPassageResults
{
    public async Task<SimilarResultsLookup> FindAsync(long segmentId, CancellationToken cancellationToken)
    {
        try
        {
            await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
            await using var transaction = await connection.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead, cancellationToken);
            // The application's data source may write; this reader never does.
            await using (var readOnly = new NpgsqlCommand("SET TRANSACTION READ ONLY", connection, transaction))
            {
                await readOnly.ExecuteNonQueryAsync(cancellationToken);
            }

            var scope = new List<Guid>();
            await using (var command = new NpgsqlCommand(store.ScopeSql, connection, transaction))
            await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
            {
                while (await reader.ReadAsync(cancellationToken))
                {
                    scope.Add(reader.GetGuid(0));
                }
            }

            if (scope.Count == 0 && store.EmptyScopeIsNotConfigured)
            {
                await transaction.CommitAsync(cancellationToken);
                return SimilarResultsLookup.Unavailable(SimilarResultsAvailability.NotConfigured);
            }

            short methodId = 0, contextMethodId = 0;
            SimilarMethod? method = null;
            await using (var command = new NpgsqlCommand(store.MethodSql, connection, transaction))
            await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
            {
                if (await reader.ReadAsync(cancellationToken))
                {
                    methodId = reader.GetInt16(0);
                    contextMethodId = reader.GetInt16(2);
                    method = new SimilarMethod(reader.GetString(1), reader.GetString(3), reader.GetInt32(4), reader.GetDouble(5),
                        reader.GetInt32(6), reader.GetInt32(7), reader.GetInt32(8),
                        reader.GetFieldValue<string[]>(9).Zip(reader.GetFieldValue<string[]>(10), (repository, revision) => new SimilarClassifier(repository, revision)).ToList());
                }
            }

            Guid? sourceRevision = null;
            SimilarContextRange? sourceContext = null;
            await using (var command = new NpgsqlCommand(store.SourceSql, connection, transaction)
                { Parameters = { new() { Value = segmentId }, new() { Value = contextMethodId } } })
            await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
            {
                if (await reader.ReadAsync(cancellationToken))
                {
                    sourceRevision = reader.GetGuid(0);
                    sourceContext = reader.IsDBNull(1) ? null : new SimilarContextRange(reader.GetInt64(1), reader.GetInt64(2));
                }
            }

            if (method is null)
            {
                await transaction.CommitAsync(cancellationToken);
                return new SimilarResultsLookup(SimilarResultsAvailability.Available, sourceRevision, scope, null, null, []);
            }

            var relations = new Dictionary<short, List<SimilarRelation>>();
            await using (var command = new NpgsqlCommand(store.RelationsSql, connection, transaction)
                { Parameters = { new() { Value = segmentId }, new() { Value = methodId }, new() { Value = contextMethodId } } })
            await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
            {
                while (await reader.ReadAsync(cancellationToken))
                {
                    var config = reader.GetInt16(0);
                    if (!relations.TryGetValue(config, out var list))
                    {
                        relations[config] = list = [];
                    }

                    list.Add(new SimilarRelation(
                        reader.GetString(1), reader.GetInt16(2), reader.GetInt16(3), reader.GetDouble(4), reader.GetDouble(5), reader.GetDouble(6),
                        reader.GetInt64(7), reader.IsDBNull(8) ? null : new SimilarContextRange(reader.GetInt64(8), reader.GetInt64(9)),
                        reader.IsDBNull(10) ? [] : Checks(reader.GetString(10))));
                }
            }

            var models = new List<SimilarModelResult>();
            await using (var command = new NpgsqlCommand(store.ModelsSql, connection, transaction)
                { Parameters = { new() { Value = segmentId }, new() { Value = methodId } } })
            await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
            {
                while (await reader.ReadAsync(cancellationToken))
                {
                    models.Add(new SimilarModelResult(
                        reader.GetString(1), reader.GetString(2), reader.GetString(3), reader.GetInt32(4), reader.GetString(5),
                        reader.GetString(6), reader.GetString(7), reader.GetInt32(8), reader.GetBoolean(9),
                        reader.IsDBNull(10) ? null : reader.GetFieldValue<DateTimeOffset>(10),
                        reader.IsDBNull(11) ? null : reader.GetGuid(11),
                        reader.GetInt32(12), reader.GetInt32(13),
                        relations.GetValueOrDefault(reader.GetInt16(0)) ?? []));
                }
            }

            await transaction.CommitAsync(cancellationToken);
            return new SimilarResultsLookup(SimilarResultsAvailability.Available, sourceRevision, scope, method, sourceContext, models);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested
            && exception is NpgsqlException or SocketException or TimeoutException)
        {
            var availability = exception is PostgresException ? SimilarResultsAvailability.Failed : SimilarResultsAvailability.Unreachable;
            AnalysisReadFailed(logger, store.Name, availability.ToString(), TypeChain(exception),
                (exception as DbException)?.SqlState is { Length: 5 } state ? state : null);
            return SimilarResultsLookup.Unavailable(availability);
        }
    }

    /// <summary>The check codes of a relation's evidence (a JSON array of strings); anything else is ignored.</summary>
    private static List<string> Checks(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.ValueKind == JsonValueKind.Array
            ? document.RootElement.EnumerateArray().Where(e => e.ValueKind == JsonValueKind.String).Select(e => e.GetString()!).ToList()
            : [];
    }

    private static string TypeChain(Exception exception)
    {
        var names = new List<string>();
        for (Exception? current = exception; current is not null; current = current.InnerException)
        {
            names.Add(current.GetType().FullName ?? current.GetType().Name);
        }

        return string.Join(" > ", names);
    }

    [LoggerMessage(EventId = 50, EventName = "SimilarityResultsUnavailable", Level = LogLevel.Warning,
        Message = "The similarity results ({Store}) could not be read ({Availability}): {ExceptionTypes}; SQLSTATE {SqlState}")]
    private static partial void AnalysisReadFailed(ILogger logger, string store, string availability, string exceptionTypes, string? sqlState);
}
