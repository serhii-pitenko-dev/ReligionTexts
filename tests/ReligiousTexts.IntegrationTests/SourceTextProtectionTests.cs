using Npgsql;

namespace ReligiousTexts.IntegrationTests;

/// <summary>
/// Risk: an authentic source text is changed after its import. The database itself must refuse it, whatever code or tool
/// sends the command. All rows are placeholders.
/// </summary>
[TestClass]
public sealed class SourceTextProtectionTests
{
    /// <summary>
    /// Two text versions with one division and one segment each: 'published' has the published revision ...31, and 'importing'
    /// has the revision ...32, whose import is still running.
    /// </summary>
    private const string Rows = """
        INSERT INTO dataset (id, key, title, kind)
        VALUES ('00000000-0000-7000-8000-000000000001', 'test-dataset', 'Test dataset', 'source');
        INSERT INTO rights_evaluation (id, dataset_id, classification, licence, terms_url, terms_verbatim, evaluated_on, evaluator, recorded_at)
        VALUES ('00000000-0000-7000-8000-000000000002', '00000000-0000-7000-8000-000000000001', 'verified_suitable', 'Test licence',
                'https://example.invalid/terms', 'Test terms', '2026-01-01', 'Test evaluator', '2026-01-01T00:00:00Z');
        INSERT INTO usage_verdict (dataset_id, use, outcome, reason, rights_evaluation_id, computed_at)
        VALUES ('00000000-0000-7000-8000-000000000001', 'local_storage', 'allowed', 'Test reason',
                '00000000-0000-7000-8000-000000000002', '2026-01-01T00:00:00Z');
        INSERT INTO dataset_version (id, dataset_id, anchor_kind, anchor_value, recorded_at, rights_evaluation_id, terms_verified_at)
        VALUES ('00000000-0000-7000-8000-000000000003', '00000000-0000-7000-8000-000000000001', 'release', 'test-1',
                '2026-01-01T00:00:00Z', '00000000-0000-7000-8000-000000000002', '2026-01-01T00:00:00Z');
        INSERT INTO publication (id, key, kind, title_as_published)
        VALUES ('00000000-0000-7000-8000-000000000004', 'test-publication', 'critical_edition', 'Test publication');
        INSERT INTO work (id, key) VALUES ('00000000-0000-7000-8000-000000000005', 'test-work');
        INSERT INTO text_version (id, key, work_id, publication_id, kind, language_tag) VALUES
            ('00000000-0000-7000-8000-000000000011', 'published', '00000000-0000-7000-8000-000000000005',
             '00000000-0000-7000-8000-000000000004', 'edition', 'en'),
            ('00000000-0000-7000-8000-000000000012', 'importing', '00000000-0000-7000-8000-000000000005',
             '00000000-0000-7000-8000-000000000004', 'edition', 'en');
        INSERT INTO import_run (id, dataset_version_id, configuration_key, configuration, adapter_id, adapter_version, status, started_at) VALUES
            ('00000000-0000-7000-8000-000000000021', '00000000-0000-7000-8000-000000000003', 'test-1', '{}', 'test', '1', 'running', '2026-01-01T00:00:00Z'),
            ('00000000-0000-7000-8000-000000000022', '00000000-0000-7000-8000-000000000003', 'test-2', '{}', 'test', '1', 'running', '2026-01-01T00:00:00Z');
        INSERT INTO text_version_revision (id, text_version_id, dataset_version_id, import_run_id, status) VALUES
            ('00000000-0000-7000-8000-000000000031', '00000000-0000-7000-8000-000000000011',
             '00000000-0000-7000-8000-000000000003', '00000000-0000-7000-8000-000000000021', 'importing'),
            ('00000000-0000-7000-8000-000000000032', '00000000-0000-7000-8000-000000000012',
             '00000000-0000-7000-8000-000000000003', '00000000-0000-7000-8000-000000000022', 'importing');
        INSERT INTO division (id, revision_id, ordinal, label) VALUES
            (1, '00000000-0000-7000-8000-000000000031', 1, '1'),
            (2, '00000000-0000-7000-8000-000000000032', 1, '1');
        INSERT INTO segment (id, revision_id, division_id, seq, segment_key, label, text) VALUES
            (1, '00000000-0000-7000-8000-000000000031', 1, 1, 'Test.1.1', '1', 'Placeholder one.'),
            (2, '00000000-0000-7000-8000-000000000032', 2, 1, 'Test.1.1', '1', 'Placeholder two.');
        UPDATE text_version_revision
        SET status = 'published', published_at = '2026-01-01T01:00:00Z', content_digest = repeat('0', 64)
        WHERE id = '00000000-0000-7000-8000-000000000031';
        """;

    /// <summary>Everything the protection covers, as one value to compare before and after.</summary>
    private const string PublishedContent = """
        SELECT jsonb_build_array(
            (SELECT to_jsonb(r) FROM text_version_revision r WHERE id = '00000000-0000-7000-8000-000000000031'),
            (SELECT jsonb_agg(d ORDER BY id) FROM division d WHERE revision_id = '00000000-0000-7000-8000-000000000031'),
            (SELECT jsonb_agg(s ORDER BY id) FROM segment s WHERE revision_id = '00000000-0000-7000-8000-000000000031'))::text
        """;

    public required TestContext TestContext { get; init; }

    [TestMethod]
    [DataRow("UPDATE segment SET text = 'Changed.' WHERE id = 1", DisplayName = "change a segment")]
    [DataRow("DELETE FROM segment WHERE id = 1", DisplayName = "delete a segment")]
    [DataRow("INSERT INTO segment (id, revision_id, division_id, seq, segment_key, label, text) VALUES (3, '00000000-0000-7000-8000-000000000031', 1, 2, 'Test.1.2', '2', 'Added.')", DisplayName = "add a segment")]
    [DataRow("UPDATE segment SET revision_id = '00000000-0000-7000-8000-000000000032', division_id = 2, seq = 2, segment_key = 'Test.1.2' WHERE id = 1", DisplayName = "move a segment out")]
    [DataRow("UPDATE segment SET revision_id = '00000000-0000-7000-8000-000000000031', division_id = 1, seq = 2, segment_key = 'Test.1.2' WHERE id = 2", DisplayName = "move a segment in")]
    [DataRow("UPDATE division SET label = '2' WHERE id = 1", DisplayName = "change a division")]
    [DataRow("DELETE FROM division WHERE id = 1", DisplayName = "delete a division")]
    [DataRow("UPDATE text_version_revision SET status = 'importing', published_at = NULL, content_digest = NULL WHERE id = '00000000-0000-7000-8000-000000000031'", DisplayName = "reopen the revision")]
    [DataRow("UPDATE text_version_revision SET content_digest = repeat('1', 64) WHERE id = '00000000-0000-7000-8000-000000000031'", DisplayName = "change the digest")]
    [DataRow("UPDATE text_version_revision SET status = 'superseded', superseded_at = '2026-01-02T00:00:00Z', content_digest = repeat('1', 64) WHERE id = '00000000-0000-7000-8000-000000000031'", DisplayName = "supersede and change the digest")]
    [DataRow("DELETE FROM text_version_revision WHERE id = '00000000-0000-7000-8000-000000000031'", DisplayName = "delete the revision")]
    public async Task PublishedTextCannotBeChanged(string command)
    {
        var database = await CreateDatabaseWithRowsAsync();
        var before = await ScalarAsync(database, PublishedContent);

        await AssertRejectedByTriggerAsync(database, command);

        Assert.AreEqual(before, await ScalarAsync(database, PublishedContent));
    }

    [TestMethod]
    public async Task TextCanBeChangedWhileItIsImported()
    {
        var database = await CreateDatabaseWithRowsAsync();

        await ExecuteAsync(database, "UPDATE segment SET text = 'Changed.' WHERE id = 2");
        Assert.AreEqual("Changed.", await ScalarAsync(database, "SELECT text FROM segment WHERE id = 2"));

        await ExecuteAsync(database, "DELETE FROM segment WHERE id = 2");
        Assert.AreEqual("0", await ScalarAsync(database, "SELECT count(*) FROM segment WHERE id = 2"));
    }

    [TestMethod]
    public async Task PublishedRevisionCanBeSupersededAndStaysProtected()
    {
        var database = await CreateDatabaseWithRowsAsync();

        await ExecuteAsync(
            database,
            "UPDATE text_version_revision SET status = 'superseded', superseded_at = '2026-01-02T00:00:00Z' WHERE id = '00000000-0000-7000-8000-000000000031'");

        await AssertRejectedByTriggerAsync(database, "UPDATE segment SET text = 'Changed.' WHERE id = 1");
        await AssertRejectedByTriggerAsync(database, "DELETE FROM text_version_revision WHERE id = '00000000-0000-7000-8000-000000000031'");
    }

    [TestMethod]
    public async Task OnlyAPublishedRevisionCanBeShown()
    {
        var database = await CreateDatabaseWithRowsAsync();

        await ExecuteAsync(database, "UPDATE text_version SET current_revision_id = '00000000-0000-7000-8000-000000000031' WHERE key = 'published'");
        await AssertRejectedByTriggerAsync(
            database, "UPDATE text_version SET current_revision_id = '00000000-0000-7000-8000-000000000032' WHERE key = 'importing'");
    }

    [TestMethod]
    public async Task RevisionWithoutAnAllowedStorageVerdictCannotBeShown()
    {
        var database = await CreateDatabaseWithRowsAsync();
        await ExecuteAsync(database, "UPDATE usage_verdict SET outcome = 'denied' WHERE use = 'local_storage'");

        await AssertRejectedByTriggerAsync(
            database, "UPDATE text_version SET current_revision_id = '00000000-0000-7000-8000-000000000031' WHERE key = 'published'");
    }

    /// <summary>
    /// The triggers raise check_violation without a constraint name; a real CHECK constraint has one, so a test cannot pass
    /// because of an unrelated constraint.
    /// </summary>
    private async Task AssertRejectedByTriggerAsync(string database, string command)
    {
        var exception = await Assert.ThrowsExactlyAsync<PostgresException>(() => ExecuteAsync(database, command));

        Assert.AreEqual(PostgresErrorCodes.CheckViolation, exception.SqlState, exception.MessageText);
        Assert.IsNull(exception.ConstraintName, exception.MessageText);
    }

    private async Task<string> CreateDatabaseWithRowsAsync()
    {
        var database = await PostgresServer.CreateMigratedDatabaseAsync(TestContext.CancellationToken);
        await ExecuteAsync(database, Rows);
        return database;
    }

    private Task ExecuteAsync(string database, string sql) =>
        PostgresServer.ExecuteAsync(database, sql, TestContext.CancellationToken);

    private Task<string?> ScalarAsync(string database, string sql) =>
        PostgresServer.ScalarAsync(database, sql, TestContext.CancellationToken);
}
