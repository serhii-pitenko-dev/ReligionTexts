using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.EntityFrameworkCore;
using ReligionTexts.Application.Common.Exceptions;
using ReligionTexts.Application.Common.Files;
using ReligionTexts.Application.Common.Locking;
using ReligionTexts.Application.Common.Mediator;
using ReligionTexts.Application.Common.Persistence;
using ReligionTexts.Application.Sources;
using ReligionTexts.Application.Sources.Curation;
using ReligionTexts.Domain.Common;
using ReligionTexts.Domain.Corpus;
using ReligionTexts.Domain.Ingestion;
using ReligionTexts.Domain.Library;
using ReligionTexts.Domain.Sources;

namespace ReligionTexts.Application.Ingestion.Commands;

/// <summary>
/// Imports one work from the acquired package of a curated source and publishes it (TEXT_STORAGE_STRATEGY §9):
/// verify the stored file, parse, validate, write the revision's content and publish it in one transaction.
/// </summary>
/// <remarks>
/// <para>
/// <b>Idempotent:</b> when the text version's published revision came from the same dataset version, adapter version
/// and configuration, nothing is written except an <see cref="ImportRunStatus.Unchanged"/> run. Any other existing
/// published revision is never replaced: superseding is not implemented, so the import is refused.
/// </para>
/// <para>
/// <b>No partial publication, truthful runs:</b> the content, the publication and the run's
/// <see cref="ImportRunStatus.Succeeded"/> status with its revision and counts share one transaction. A published
/// revision therefore always has a succeeded run, and a failure or an interrupted process leaves no revision rows. The
/// attempt itself is recorded first, in its own transaction. After an error the stored run decides the outcome, not the
/// error: a run still <see cref="ImportRunStatus.Running"/> means the transaction rolled back, and it is marked
/// <see cref="ImportRunStatus.Failed"/> with the reason; a succeeded run means the commit reached the database although
/// its response did not, and the import is reported as succeeded.
/// </para>
/// <para>
/// <b>Recovery:</b> before it starts, a run settles the earlier runs of its profile from what is stored. A run left
/// running by a stopped process is marked <see cref="ImportRunStatus.Abandoned"/> after checking that none of its
/// revisions was published. A run whose revision is published but that is not recorded as succeeded (possible before
/// 2026-10-26, when success was recorded after the publication's commit) is reconciled to succeeded.
/// </para>
/// <para>
/// <b>Concurrency:</b> a named lock admits one run per profile; the database admits one running import run per profile,
/// one revision in progress and one published revision per text version.
/// </para>
/// </remarks>
public sealed record ImportTextVersion(string ProfileKey) : ICommand<ImportTextVersionResult>;

/// <param name="Outcome"><c>Succeeded</c> or <c>Unchanged</c>. Failures throw.</param>
public sealed record ImportTextVersionResult(
    string Outcome,
    Guid ImportRunId,
    Guid RevisionId,
    string TextVersionKey,
    int DivisionCount,
    int SegmentCount,
    string ContentDigest,
    string SourceFileSha256,
    string Message);

internal sealed class ImportTextVersionHandler(
    IAppDbContext db,
    ICuratedSourceCatalog catalog,
    IFileStore files,
    IUsfxSourceAdapter adapter,
    IExclusiveLock exclusiveLock,
    TimeProvider clock) : IRequestHandler<ImportTextVersion, ImportTextVersionResult>
{
    public async Task<ImportTextVersionResult> Handle(ImportTextVersion request, CancellationToken cancellationToken)
    {
        var (source, profile) = catalog.FindImportProfile(request.ProfileKey)
            ?? throw new NotFoundException($"Import profile '{request.ProfileKey}' is not defined in the curated sources.");
        if (profile.AdapterId != adapter.AdapterId)
        {
            throw new DomainRuleException($"Profile '{profile.Key}' needs adapter '{profile.AdapterId}', which is not available.");
        }

        await using var held = await exclusiveLock.TryAcquireAsync($"import:{profile.Key}", cancellationToken)
            ?? throw new DomainRuleException($"Another import of '{profile.Key}' is running. Nothing was changed.");

        var dataset = await db.LoadAggregateAsync(source.Key, cancellationToken)
            ?? throw new DomainRuleException($"Dataset '{source.Key}' is not registered. Run 'acquire {source.Key}' first.");
        dataset.EnsureAllowed(UsageType.LocalStorage);

        var version = dataset.Versions.SingleOrDefault()
            ?? throw new DomainRuleException($"Dataset '{source.Key}' has no acquired version. Run 'acquire {source.Key}' first.");
        var file = version.Files.Single();
        await VerifyStoredFileAsync(file, cancellationToken);

        var configuration = JsonSerializer.Serialize(new
        {
            profile = profile.Key,
            adapter = adapter.AdapterId,
            adapterVersion = adapter.AdapterVersion,
            contentDigestMethod = ContentDigest.Method,
            bookCode = profile.BookCode,
            sourceBookTitle = profile.SourceBookTitle,
            work = profile.WorkKey,
            publication = profile.PublicationKey,
            textVersion = profile.TextVersionKey,
            language = profile.Language,
            segmentKeyPrefix = profile.SegmentKeyPrefix,
            datasetVersion = version.Id,
            sourceFileSha256 = file.Sha256,
        });

        await SettleEarlierRunsAsync(profile.Key, cancellationToken);

        var existing = await FindPublishedAsync(profile.TextVersionKey, cancellationToken);
        if (existing is { } published)
        {
            var sameInput = published.Revision.DatasetVersionId == version.Id
                && published.Run.AdapterId == adapter.AdapterId
                && published.Run.AdapterVersion == adapter.AdapterVersion
                && JsonNode.DeepEquals(JsonNode.Parse(published.Run.Configuration), JsonNode.Parse(configuration));
            var check = ImportRun.Start(version.Id, profile.Key, configuration, adapter.AdapterId, adapter.AdapterVersion, clock.GetUtcNow());
            db.ImportRuns.Add(check);

            if (!sameInput)
            {
                check.Fail(
                    $"Refused: text version '{profile.TextVersionKey}' already has published revision {published.Revision.Id} from " +
                    "another dataset version, adapter version or configuration. Published content is immutable and " +
                    "superseding is not implemented; nothing was imported.",
                    clock.GetUtcNow());
                await db.SaveChangesAsync(cancellationToken);
                throw new DomainRuleException(check.Message!);
            }

            check.CompleteUnchanged(
                published.Revision.Id,
                $"Revision {published.Revision.Id} is already published from the same dataset version, adapter version " +
                "and configuration; nothing was imported.",
                clock.GetUtcNow());
            await db.SaveChangesAsync(cancellationToken);

            var counts = await CountAsync(published.Revision.Id, cancellationToken);
            return new ImportTextVersionResult(
                check.Status.ToString(), check.Id, published.Revision.Id, profile.TextVersionKey, counts.Divisions, counts.Segments,
                published.Revision.ContentDigest!, file.Sha256, check.Message!);
        }

        // The attempt is recorded in its own transaction first, so a failure stays visible after the rollback.
        var run = ImportRun.Start(version.Id, profile.Key, configuration, adapter.AdapterId, adapter.AdapterVersion, clock.GetUtcNow());
        db.ImportRuns.Add(run);
        await db.SaveChangesAsync(cancellationToken);

        try
        {
            ParsedBook book;
            await using (var stream = files.OpenRead(file.StorageKey))
            {
                book = adapter.ReadBook(stream, profile.BookCode);
            }

            Validate(book, profile);
            var revision = await WriteAndPublishAsync(dataset, version, run, profile, book, cancellationToken);
            return Succeeded(run, revision.ContentDigest!, profile, file, note: null);
        }
        catch (Exception exception)
        {
            ImportRun stored;
            try
            {
                stored = await RecordFailureAsync(run.Id, exception);
            }
            catch (Exception recordError)
            {
                throw new AggregateException(
                    $"Import run {run.Id} failed, and its outcome could not be read back or recorded. The run stays " +
                    $"running in the database; the next import of '{profile.Key}' settles it from the stored revisions.",
                    exception, recordError);
            }

            if (stored.Status != ImportRunStatus.Succeeded)
            {
                throw;
            }

            // The error came after the commit (for example a lost commit response). The stored run and its publication
            // were committed together, so the import succeeded.
            var digest = await db.Revisions
                .Where(r => r.Id == stored.RevisionId)
                .Select(r => r.ContentDigest)
                .SingleAsync(CancellationToken.None);
            return Succeeded(
                stored, digest!, profile, file,
                note: $" The commit reported an error ({Describe(exception)}), but the stored run shows it committed.");
        }
    }

    private static ImportTextVersionResult Succeeded(
        ImportRun run, string contentDigest, CuratedImportProfile profile, SourceFile file, string? note) => new(
        run.Status.ToString(), run.Id, run.RevisionId!.Value, profile.TextVersionKey, run.DivisionCount!.Value,
        run.SegmentCount!.Value, contentDigest, file.Sha256, run.Message + note);

    /// <summary>
    /// Records a failed attempt from the stored state, never from the error alone, because the error may have arrived
    /// after the commit. Returns the stored run: <see cref="ImportRunStatus.Failed"/> when the publication's transaction
    /// rolled back, <see cref="ImportRunStatus.Succeeded"/> when it committed.
    /// </summary>
    private async Task<ImportRun> RecordFailureAsync(Guid runId, Exception exception)
    {
        db.ChangeTracker.Clear();
        var stored = await db.ImportRuns.SingleAsync(r => r.Id == runId, CancellationToken.None);
        if (stored.Status != ImportRunStatus.Running)
        {
            return stored;
        }

        stored.Fail(Describe(exception), clock.GetUtcNow());
        try
        {
            await db.SaveChangesAsync(CancellationToken.None);
            return stored;
        }
        catch (DbUpdateConcurrencyException)
        {
            // The status changed after it was read: the publication's commit was still finishing and stored the success.
            // The update waited for that transaction and then matched no row (the status is a concurrency token).
            db.ChangeTracker.Clear();
            return await db.ImportRuns.AsNoTracking().SingleAsync(r => r.Id == runId, CancellationToken.None);
        }
    }

    private async Task VerifyStoredFileAsync(SourceFile file, CancellationToken cancellationToken)
    {
        if (!files.Exists(file.StorageKey))
        {
            throw new DomainRuleException($"The stored source file {file.StorageKey} is missing. Nothing was imported.");
        }

        var (sha256, size) = await files.HashAsync(file.StorageKey, cancellationToken);
        if (sha256 != file.Sha256 || size != file.SizeBytes)
        {
            throw new DomainRuleException(
                $"The stored source file {file.StorageKey} does not match its recorded SHA-256 {file.Sha256} " +
                $"({size} bytes, SHA-256 {sha256}). Nothing was imported.");
        }
    }

    /// <summary>
    /// Settles the earlier runs of the profile from what is stored, never by assumption: runs still running, and runs
    /// whose revision is published but that are not recorded as succeeded.
    /// </summary>
    private async Task SettleEarlierRunsAsync(string profileKey, CancellationToken cancellationToken)
    {
        // This process holds the profile's lock, so no other process is still running these.
        var runs = await db.ImportRuns
            .Where(r => r.ConfigurationKey == profileKey
                && (r.Status == ImportRunStatus.Running
                    || (r.Status != ImportRunStatus.Succeeded
                        && db.Revisions.Any(v => v.ImportRunId == r.Id && v.Status == TextVersionRevisionStatus.Published))))
            .ToListAsync(cancellationToken);
        foreach (var run in runs)
        {
            var revision = await db.Revisions.AsNoTracking()
                .Where(v => v.ImportRunId == run.Id)
                .Select(v => new { v.Id, v.Status, v.PublishedAt })
                .SingleOrDefaultAsync(cancellationToken);
            if (revision is { Status: TextVersionRevisionStatus.Published })
            {
                var counts = await CountAsync(revision.Id, cancellationToken);
                run.ReconcilePublished(revision.Id, counts.Divisions, counts.Segments, revision.PublishedAt!.Value, clock.GetUtcNow());
            }
            else
            {
                run.Abandon(
                    revision is null
                        ? "Found unfinished by a later run (the process stopped). Checked: no revision of this run is " +
                          "stored, so nothing of it was published."
                        : $"Found unfinished by a later run (the process stopped). Checked: its revision {revision.Id} is " +
                          $"stored as {revision.Status} and was never published.",
                    clock.GetUtcNow());
            }
        }

        if (runs.Count > 0)
        {
            await db.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task<(TextVersionRevision Revision, ImportRun Run)?> FindPublishedAsync(string textVersionKey, CancellationToken cancellationToken)
    {
        var currentRevisionId = await db.TextVersions
            .Where(t => t.Key == textVersionKey)
            .Select(t => t.CurrentRevisionId)
            .SingleOrDefaultAsync(cancellationToken);
        if (currentRevisionId is null)
        {
            return null;
        }

        var revision = await db.Revisions.AsNoTracking().SingleAsync(r => r.Id == currentRevisionId, cancellationToken);
        var run = await db.ImportRuns.AsNoTracking().SingleAsync(r => r.Id == revision.ImportRunId, cancellationToken);
        return (revision, run);
    }

    private async Task<(int Divisions, int Segments)> CountAsync(Guid revisionId, CancellationToken cancellationToken) => (
        await db.Divisions.CountAsync(d => d.RevisionId == revisionId, cancellationToken),
        await db.Segments.CountAsync(s => s.RevisionId == revisionId, cancellationToken));

    /// <summary>
    /// The import rules for verse-structured books: the source title as curated, chapters and verses numbered
    /// 1, 2, 3, … without gaps, verse locators matching their chapter and verse, and no empty verse. Anything else is
    /// reported, never repaired or guessed (IMP-05).
    /// </summary>
    private static void Validate(ParsedBook book, CuratedImportProfile profile)
    {
        var findings = new List<string>();
        if (book.Title != profile.SourceBookTitle)
        {
            findings.Add($"The source book title is '{book.Title}', not the curated '{profile.SourceBookTitle}'.");
        }

        if (book.Chapters.Count == 0)
        {
            findings.Add($"Book {book.BookCode} has no chapters.");
        }

        for (var c = 0; c < book.Chapters.Count; c++)
        {
            var chapter = book.Chapters[c];
            if (chapter.Label != (c + 1).ToString(CultureInfo.InvariantCulture))
            {
                findings.Add($"Line {chapter.Line}: chapter '{chapter.Label}' is chapter {c + 1} in order; numbering gaps are not supported.");
            }

            if (chapter.Verses.Count == 0)
            {
                findings.Add($"Line {chapter.Line}: chapter '{chapter.Label}' has no verses.");
            }

            for (var v = 0; v < chapter.Verses.Count; v++)
            {
                var verse = chapter.Verses[v];
                if (verse.Label != (v + 1).ToString(CultureInfo.InvariantCulture))
                {
                    findings.Add($"Line {verse.Line}: verse '{verse.Label}' is verse {v + 1} of chapter '{chapter.Label}' in order; numbering gaps are not supported.");
                }

                if (verse.SourceLocator != $"{book.BookCode}.{chapter.Label}.{verse.Label}")
                {
                    findings.Add($"Line {verse.Line}: verse locator '{verse.SourceLocator}' does not match chapter '{chapter.Label}' verse '{verse.Label}'.");
                }

                if (string.IsNullOrWhiteSpace(verse.Text))
                {
                    findings.Add($"Line {verse.Line}: verse {verse.SourceLocator} has no text.");
                }

                if (verse.Text.Contains('\0'))
                {
                    findings.Add($"Line {verse.Line}: verse {verse.SourceLocator} contains U+0000, which PostgreSQL cannot store.");
                }
            }
        }

        if (findings.Count > 0)
        {
            throw new SourceFormatException(findings);
        }
    }

    private async Task<TextVersionRevision> WriteAndPublishAsync(
        Dataset dataset, DatasetVersion version, ImportRun run, CuratedImportProfile profile, ParsedBook book,
        CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var work = await db.Works.SingleOrDefaultAsync(w => w.Key == profile.WorkKey, cancellationToken);
        if (work is null)
        {
            work = Work.Create(profile.WorkKey, profile.WorkTitles.Select(t => new LocalizedText(LanguageTag.Parse(t.Language), t.Value, t.Origin)));
            db.Works.Add(work);
        }

        var publication = await db.Publications.SingleOrDefaultAsync(p => p.Key == profile.PublicationKey, cancellationToken);
        if (publication is null)
        {
            publication = Publication.CreateTranslationEdition(
                profile.PublicationKey, profile.PublicationTitle, TranslationBasis.Unknown(profile.TranslationBasisEvidence));
            db.Publications.Add(publication);
        }

        var language = LanguageTag.Parse(profile.Language);
        var textVersion = await db.TextVersions.SingleOrDefaultAsync(t => t.Key == profile.TextVersionKey, cancellationToken);
        if (textVersion is null)
        {
            textVersion = TextVersion.CreateTranslation(profile.TextVersionKey, work, publication, language);
            db.TextVersions.Add(textVersion);
        }
        else if (textVersion.WorkId != work.Id || textVersion.PublicationId != publication.Id
            || textVersion.Language != language || textVersion.Kind != TextVersionKind.Translation)
        {
            throw new DomainRuleException($"Text version '{textVersion.Key}' exists with another work, publication, language or kind.");
        }

        await db.SaveChangesAsync(cancellationToken);

        var revision = TextVersionRevision.Create(textVersion, version, run);
        db.Revisions.Add(revision);

        var divisions = new List<Division>(book.Chapters.Count);
        var segments = new List<Segment>();
        foreach (var chapter in book.Chapters)
        {
            var division = Division.Create(revision, divisions.Count + 1, chapter.Label);
            divisions.Add(division);
            foreach (var verse in chapter.Verses)
            {
                segments.Add(Segment.Create(
                    revision,
                    division,
                    segments.Count + 1,
                    $"{profile.SegmentKeyPrefix}.{chapter.Label}.{verse.Label}",
                    verse.Label,
                    verse.Text,
                    verse.SourceLocator));
            }
        }

        db.Divisions.AddRange(divisions);
        db.Segments.AddRange(segments);
        await db.SaveChangesAsync(cancellationToken);

        var stored = await db.Segments.CountAsync(s => s.RevisionId == revision.Id, cancellationToken);
        if (stored != segments.Count)
        {
            throw new DomainRuleException($"Stored {stored} segments instead of {segments.Count}; the import is rolled back.");
        }

        revision.MarkValidated(ContentDigest.Compute(divisions, segments));

        // Enforcement point "publication" (I-06): re-read the stored verdict inside the transaction, so an authorization
        // revoked while this import ran is honoured.
        var storageAllowed = await db.UsageVerdicts.AnyAsync(
            v => v.DatasetId == dataset.Id && v.Use == UsageType.LocalStorage && v.Outcome == UsageVerdictOutcome.Allowed,
            cancellationToken);
        if (!storageAllowed)
        {
            throw new DomainRuleException($"Local storage is no longer allowed for dataset '{dataset.Key}'; nothing was published.");
        }

        // The run's success is stored in the publication's transaction: a published revision always has a succeeded run,
        // and a publication that rolls back leaves the run running, to be marked failed.
        var publishedAt = clock.GetUtcNow();
        textVersion.Publish(revision, publishedAt);
        run.Succeed(revision.Id, divisions.Count, segments.Count, publishedAt);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return revision;
    }

    private static string Describe(Exception exception)
    {
        var message = exception switch
        {
            SourceFormatException format => $"Source validation failed: {string.Join(" | ", format.Findings)}",
            OperationCanceledException => "The import was cancelled. Nothing was published.",
            DbUpdateException { InnerException: { } inner } => $"{exception.GetType().Name}: {inner.Message}",
            _ => $"{exception.GetType().Name}: {exception.Message}",
        };

        return message.Length <= 4000 ? message : message[..4000];
    }
}
