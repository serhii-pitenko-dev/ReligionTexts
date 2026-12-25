using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;
using NpgsqlTypes;
using ReligiousTexts.Application.Search;
using ReligiousTexts.Domain.Search;

namespace ReligiousTexts.Infrastructure.Persistence;

/// <summary>
/// PostgreSQL's built-in text search for <see cref="IFullTextSearch"/> (M10, SRCH-04): <c>to_tsvector</c>,
/// <c>plainto_tsquery</c>, <c>@@</c> over the GIN-indexed generated column <c>segment_search_data.full_text</c>, and
/// <c>ts_rank_cd</c>. Statements run on the request's own connection with positional parameters; the revisions are always
/// <c>$1</c> and every statement that reads search data restricts <c>revision_id = ANY($1)</c>. A preferred content language
/// (SRCH-07) changes only the order, through a subset of <c>$1</c>.
/// </summary>
internal sealed class PostgresFullTextSearch(AppDbContext db) : IFullTextSearch
{
    // The query of each configuration; only the configurations the caller passes, so only their languages are searched.
    private const string Queries = """
        WITH q AS (
            SELECT c.configuration, plainto_tsquery(c.configuration::regconfig, c.line) AS query
            FROM unnest($2::text[], $3::text[]) AS c(configuration, line)
        )
        """;

    private const string SearchSql = Queries + """

        , m AS (
            SELECT d.segment_id, d.revision_id, ts_rank_cd(d.full_text, q.query) AS relevance
            FROM public.segment_search_data d
            JOIN q ON q.configuration = d.text_search_config
            WHERE d.revision_id = ANY($1) AND d.full_text @@ q.query
        )
        SELECT m.segment_id, m.revision_id, m.relevance, count(*) OVER () AS total
        FROM m
        JOIN public.segment s ON s.id = m.segment_id AND s.revision_id = m.revision_id
        JOIN public.text_version t ON t.current_revision_id = m.revision_id
        ORDER BY m.relevance DESC, t.key, s.seq
        OFFSET $4 LIMIT $5
        """;

    // M10 (SRCH-07): the same passages and count; only the order differs. $6 = the preferred revisions (a subset of $1),
    // $7 = the factor their relevance is multiplied by for ordering. At an equal ordering value a preferred passage comes
    // first, then text version key and position as above, so the order stays total and stable.
    private const string PreferredSearchSql = Queries + """

        , m AS (
            SELECT d.segment_id, d.revision_id, ts_rank_cd(d.full_text, q.query) AS relevance
            FROM public.segment_search_data d
            JOIN q ON q.configuration = d.text_search_config
            WHERE d.revision_id = ANY($1) AND d.full_text @@ q.query
        )
        SELECT m.segment_id, m.revision_id, m.relevance, count(*) OVER () AS total
        FROM m
        JOIN public.segment s ON s.id = m.segment_id AND s.revision_id = m.revision_id
        JOIN public.text_version t ON t.current_revision_id = m.revision_id
        ORDER BY CASE WHEN m.revision_id = ANY($6) THEN m.relevance::float8 * $7 ELSE m.relevance::float8 END DESC,
                 (m.revision_id = ANY($6)) DESC, t.key, s.seq
        OFFSET $4 LIMIT $5
        """;

    private const string CountSql = Queries + """

        SELECT count(*)
        FROM public.segment_search_data d
        JOIN q ON q.configuration = d.text_search_config
        WHERE d.revision_id = ANY($1) AND d.full_text @@ q.query
        """;

    private const string TermsSql = """
        SELECT tsvector_to_array(to_tsvector(x.configuration::regconfig, x.line))
        FROM unnest($1::text[], $2::text[]) WITH ORDINALITY AS x(configuration, line, n)
        ORDER BY x.n
        """;

    public async Task<IReadOnlyList<IReadOnlyList<string>>> TermsAsync(IReadOnlyList<FullTextInput> inputs, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        if (inputs.Count == 0)
        {
            return [];
        }

        var (configurations, lines) = Split(inputs);
        var terms = new List<IReadOnlyList<string>>(inputs.Count);
        await RunAsync(TermsSql, [Text(configurations), Text(lines)], async reader =>
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                terms.Add(reader.GetFieldValue<string[]>(0));
            }
        }, cancellationToken);
        return terms;
    }

    public async Task<FullTextPage> SearchAsync(
        IReadOnlyList<Guid> revisionIds, IReadOnlyList<FullTextInput> queries, FullTextPreference? preferred, int skip, int take,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(revisionIds);
        ArgumentNullException.ThrowIfNull(queries);
        if (revisionIds.Count == 0 || queries.Count == 0)
        {
            return new FullTextPage(0, []);
        }

        var (configurations, lines) = Split(queries);
        var revisions = new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Array | NpgsqlDbType.Uuid, Value = revisionIds.ToArray() };
        var matches = new List<FullTextMatch>();
        long? total = null;
        var preferredIds = preferred?.RevisionIds.Where(revisionIds.Contains).ToArray() ?? [];
        if (preferred is not null && (!double.IsFinite(preferred.Boost) || preferred.Boost < 1))
        {
            throw new ArgumentOutOfRangeException(nameof(preferred), preferred.Boost, "The preferred-language factor is at least 1.");
        }

        var (sql, parameters) = preferredIds.Length == 0
            ? (SearchSql, new[] { revisions, Text(configurations), Text(lines), Integer(skip), Integer(take) })
            : (PreferredSearchSql, new[]
            {
                revisions, Text(configurations), Text(lines), Integer(skip), Integer(take),
                new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Array | NpgsqlDbType.Uuid, Value = preferredIds },
                new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = preferred!.Boost },
            });
        await RunAsync(sql, parameters, async reader =>
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                matches.Add(new FullTextMatch(reader.GetInt64(0), reader.GetGuid(1), reader.GetFloat(2)));
                total = reader.GetInt64(3);
            }
        }, cancellationToken);

        if (total is null)
        {
            // A page after the last one: the count alone.
            var count = new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Array | NpgsqlDbType.Uuid, Value = revisionIds.ToArray() };
            await RunAsync(CountSql, [count, Text(configurations), Text(lines)], async reader =>
            {
                if (await reader.ReadAsync(cancellationToken))
                {
                    total = reader.GetInt64(0);
                }
            }, cancellationToken);
        }

        return new FullTextPage(checked((int)(total ?? 0)), matches);
    }

    private static (string[] Configurations, string[] Lines) Split(IReadOnlyList<FullTextInput> inputs)
    {
        foreach (var input in inputs)
        {
            if (!FullTextForms.Configurations.Contains(input.Configuration))
            {
                throw new ArgumentException($"'{input.Configuration}' is not a full-text configuration.", nameof(inputs));
            }
        }

        return (inputs.Select(i => i.Configuration).ToArray(), inputs.Select(i => i.Line).ToArray());
    }

    private static NpgsqlParameter Text(string[] values) => new() { NpgsqlDbType = NpgsqlDbType.Array | NpgsqlDbType.Text, Value = values };

    private static NpgsqlParameter Integer(int value) => new() { NpgsqlDbType = NpgsqlDbType.Integer, Value = value };

    private async Task RunAsync(string sql, NpgsqlParameter[] parameters, Func<NpgsqlDataReader, Task> read, CancellationToken cancellationToken)
    {
        await db.Database.OpenConnectionAsync(cancellationToken);
        try
        {
            var connection = (NpgsqlConnection)db.Database.GetDbConnection();
            await using var command = new NpgsqlCommand(sql, connection);
            command.Transaction = db.Database.CurrentTransaction?.GetDbTransaction() as NpgsqlTransaction;
            command.Parameters.AddRange(parameters);
            await using var reader = await command.ExecuteReaderAsync(CommandBehavior.Default, cancellationToken);
            await read(reader);
        }
        finally
        {
            await db.Database.CloseConnectionAsync();
        }
    }
}
